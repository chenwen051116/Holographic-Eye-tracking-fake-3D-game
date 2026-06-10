# Jetson Head Pose

This folder contains the Jetson-side prototype for face and head-pose estimation.

## Files

- `headpose_websocket.py`
  Reads a camera feed, estimates head pose, and streams pose packets over WebSocket.
- `requirements.txt`
  Python package list for the prototype.
- `models/shape_predictor_68_face_landmarks.dat`
  Expected local location of the dlib landmark model. This file is intentionally not tracked in Git.

## Packet Format

The script emits pose packets in this form:

```text
k,x,y,z,
```

with a trailing newline.

That is the same packet shape expected by the Raspberry Pi bridge and the Unity WebSocket client.

## Setup

1. Create or activate a Python environment.
2. Install `requirements.txt`.
3. Download dlib's 68-point landmark model into:
   `jetson-headpose/models/shape_predictor_68_face_landmarks.dat`
4. Run:

```bash
python headpose_websocket.py
```

Optional flags:

```bash
python headpose_websocket.py --host 0.0.0.0 --port 6789 --camera-index 0
```

## Notes

- On Jetson hardware, `dlib` and OpenCV installation may require platform-specific setup rather than a plain `pip install`.
- The original snapshot describes Jetson-to-Pi UART transport, but the checked-in prototype here publishes WebSocket output for local debugging. The packet format is compatible with the Pi-side bridge.
