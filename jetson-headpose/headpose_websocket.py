from __future__ import annotations

import argparse
import asyncio
from pathlib import Path

import cv2
import dlib
import numpy as np
import websockets
from imutils import face_utils

BASE_DIR = Path(__file__).resolve().parent
DEFAULT_MODEL_PATH = BASE_DIR / "models" / "shape_predictor_68_face_landmarks.dat"

K = [
    6.5308391993466671e+002,
    0.0,
    3.1950000000000000e+002,
    0.0,
    6.5308391993466671e+002,
    2.3950000000000000e+002,
    0.0,
    0.0,
    1.0,
]
D = [
    7.0834633684407095e-002,
    6.9140193737175351e-002,
    0.0,
    0.0,
    -1.3073460323689292e+000,
]

CAM_MATRIX = np.array(K, dtype=np.float32).reshape(3, 3)
DIST_COEFFS = np.array(D, dtype=np.float32).reshape(5, 1)
OBJECT_POINTS = np.float32(
    [
        [6.825897, 6.760612, 4.402142],
        [1.330353, 7.122144, 6.903745],
        [-1.330353, 7.122144, 6.903745],
        [-6.825897, 6.760612, 4.402142],
        [5.311432, 5.485328, 3.987654],
        [1.789930, 5.393625, 4.413414],
        [-1.789930, 5.393625, 4.413414],
        [-5.311432, 5.485328, 3.987654],
        [2.005628, 1.409845, 6.165652],
        [-2.005628, 1.409845, 6.165652],
        [2.774015, -2.080775, 5.048531],
        [-2.774015, -2.080775, 5.048531],
        [0.0, -3.116408, 6.097667],
        [0.0, -7.415691, 4.070434],
    ]
)


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description="Stream estimated head pose over WebSocket.")
    parser.add_argument("--host", default="127.0.0.1", help="WebSocket bind host.")
    parser.add_argument("--port", type=int, default=6789, help="WebSocket bind port.")
    parser.add_argument("--camera-index", type=int, default=0, help="OpenCV camera index.")
    parser.add_argument(
        "--model-path",
        type=Path,
        default=DEFAULT_MODEL_PATH,
        help="Path to shape_predictor_68_face_landmarks.dat.",
    )
    parser.add_argument(
        "--frame-delay",
        type=float,
        default=0.01,
        help="Delay between sent frames in seconds.",
    )
    return parser.parse_args()


def estimate_head_pose(shape: np.ndarray) -> np.ndarray:
    image_points = np.float32(
        [
            shape[17],
            shape[21],
            shape[22],
            shape[26],
            shape[36],
            shape[39],
            shape[42],
            shape[45],
            shape[31],
            shape[35],
            shape[48],
            shape[54],
            shape[57],
            shape[8],
        ]
    )

    _, rotation_vector, translation_vector = cv2.solvePnP(
        OBJECT_POINTS,
        image_points,
        CAM_MATRIX,
        DIST_COEFFS,
        flags=cv2.SOLVEPNP_ITERATIVE,
    )
    rotation_matrix, _ = cv2.Rodrigues(rotation_vector)
    pose_matrix = np.hstack((rotation_matrix, translation_vector))
    _, _, _, _, _, _, euler_angles = cv2.decomposeProjectionMatrix(pose_matrix)
    return euler_angles


def format_pose_packet(euler_angles: np.ndarray) -> str:
    x = f"{euler_angles[0, 0]:.2f}"
    y = f"{euler_angles[1, 0]:.2f}"
    z = f"{euler_angles[2, 0]:.2f}"
    return f"k,{x},{y},{z},\n"


async def serve_pose_stream(
    capture: cv2.VideoCapture,
    detector: dlib.fhog_object_detector,
    predictor: dlib.shape_predictor,
    host: str,
    port: int,
    frame_delay: float,
) -> None:
    async def handler(websocket, path=None) -> None:
        while True:
            ok, frame = capture.read()
            if not ok:
                await asyncio.sleep(frame_delay)
                continue

            faces = detector(frame, 0)
            if not faces:
                await asyncio.sleep(frame_delay)
                continue

            shape = predictor(frame, faces[0])
            shape = face_utils.shape_to_np(shape)
            euler_angles = estimate_head_pose(shape)
            await websocket.send(format_pose_packet(euler_angles))
            await asyncio.sleep(frame_delay)

    async with websockets.serve(handler, host, port):
        print(f"WebSocket server started on ws://{host}:{port}")
        await asyncio.Future()


def main() -> None:
    args = parse_args()
    model_path = args.model_path.resolve()
    if not model_path.exists():
        raise SystemExit(f"Landmark model not found: {model_path}")

    capture = cv2.VideoCapture(args.camera_index)
    if not capture.isOpened():
        raise SystemExit("Unable to connect to camera.")

    detector = dlib.get_frontal_face_detector()
    predictor = dlib.shape_predictor(str(model_path))

    try:
        asyncio.run(
            serve_pose_stream(
                capture=capture,
                detector=detector,
                predictor=predictor,
                host=args.host,
                port=args.port,
                frame_delay=args.frame_delay,
            )
        )
    finally:
        capture.release()


if __name__ == "__main__":
    main()


