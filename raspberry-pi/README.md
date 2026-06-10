# Raspberry Pi Bridge

This folder contains the Raspberry Pi-side bridge script that reads pose data from UART and republishes it locally over WebSocket for the Unity client.

## Files

- `uart_bridge.py`
  Reads `k,x,y,z,\n` packets from serial and serves them at `ws://localhost:12322`.
- `requirements.txt`
  Python package list for the bridge.

## Why This Exists

The Unity sample scene uses `Assets/camcam.cs`, which expects a local WebSocket source on port `12322`. This bridge is the missing layer between UART input and the Unity runtime.

## Run

```bash
python uart_bridge.py
```

Useful flags:

```bash
python uart_bridge.py --serial-port /dev/ttyAMA4 --baudrate 115200 --host 127.0.0.1 --port 12322
```

## Packet Format

Incoming serial packets are expected in the form:

```text
k,x,y,z,
```

with a trailing newline.
