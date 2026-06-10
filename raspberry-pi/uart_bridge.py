from __future__ import annotations

import argparse
import asyncio
import contextlib

import serial
import websockets


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(
        description="Bridge UART head-pose packets into a local WebSocket for Unity."
    )
    parser.add_argument("--serial-port", default="/dev/ttyAMA4", help="UART device path.")
    parser.add_argument("--baudrate", type=int, default=115200, help="UART baudrate.")
    parser.add_argument("--host", default="127.0.0.1", help="WebSocket bind host.")
    parser.add_argument("--port", type=int, default=12322, help="WebSocket bind port.")
    parser.add_argument(
        "--serial-timeout",
        type=float,
        default=0.1,
        help="Serial read timeout in seconds.",
    )
    return parser.parse_args()


class UartPoseBridge:
    def __init__(self, serial_port: str, baudrate: int, serial_timeout: float) -> None:
        self.serial_conn = serial.Serial(
            port=serial_port,
            baudrate=baudrate,
            timeout=serial_timeout,
        )
        self.clients: set = set()
        self.buffer = ""
        self.collecting = False
        self.last_packet: str | None = None

    def close(self) -> None:
        if self.serial_conn.is_open:
            self.serial_conn.close()

    def try_parse_packet(self, packet: str) -> str | None:
        parts = packet.strip().split(",")
        if len(parts) < 4 or parts[0] != "k":
            return None

        try:
            x = float(parts[1])
            y = float(parts[2])
            z = float(parts[3])
        except ValueError:
            return None

        print(f"x: {x}, y: {y}, z: {z}")
        return f"k,{x:.2f},{y:.2f},{z:.2f},\n"

    async def broadcast(self, packet: str) -> None:
        disconnected = []
        for client in list(self.clients):
            try:
                await client.send(packet)
            except websockets.exceptions.ConnectionClosed:
                disconnected.append(client)

        for client in disconnected:
            self.clients.discard(client)

    async def serial_loop(self) -> None:
        while True:
            if self.serial_conn.in_waiting <= 0:
                await asyncio.sleep(0.005)
                continue

            char = self.serial_conn.read().decode("utf-8", errors="ignore")
            if char == "k":
                self.buffer = "k"
                self.collecting = True
                continue

            if not self.collecting:
                await asyncio.sleep(0)
                continue

            self.buffer += char
            if char != "\n":
                await asyncio.sleep(0)
                continue

            packet = self.try_parse_packet(self.buffer)
            self.buffer = ""
            self.collecting = False

            if packet is None:
                continue

            self.last_packet = packet
            await self.broadcast(packet)

    async def handler(self, websocket, path=None) -> None:
        self.clients.add(websocket)
        if self.last_packet is not None:
            await websocket.send(self.last_packet)

        try:
            await websocket.wait_closed()
        finally:
            self.clients.discard(websocket)


async def run_server(args: argparse.Namespace) -> None:
    bridge = UartPoseBridge(
        serial_port=args.serial_port,
        baudrate=args.baudrate,
        serial_timeout=args.serial_timeout,
    )
    serial_task = asyncio.create_task(bridge.serial_loop())

    try:
        async with websockets.serve(bridge.handler, args.host, args.port):
            print(f"UART bridge started on ws://{args.host}:{args.port}")
            await asyncio.Future()
    finally:
        serial_task.cancel()
        with contextlib.suppress(asyncio.CancelledError):
            await serial_task
        bridge.close()


def main() -> None:
    asyncio.run(run_server(parse_args()))


if __name__ == "__main__":
    main()
