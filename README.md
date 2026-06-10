# Holographic Eye-Tracked Display

This repository contains the publishable source snapshot for a holographic-style display prototype built around:

- a Raspberry Pi running a Unity scene on the display device
- a Jetson Nano running face and head-pose estimation
- a pose packet format shared across the system: `k,x,y,z,\n`
- a vertical beam splitter / glass combiner that makes the rendered object appear to float in space

The goal is to update the Unity camera from the viewer's estimated head pose so the scene shifts with the observer's position and feels more spatially anchored.

## Repository Layout

```text
.
|-- docs/
|   `-- architecture.md
|-- jetson-headpose/
|   |-- README.md
|   |-- headpose_websocket.py
|   `-- requirements.txt
|-- raspberry-pi/
|   |-- README.md
|   |-- requirements.txt
|   `-- uart_bridge.py
|-- unity-client/
|   |-- README.md
|   |-- Assets/
|   |-- Packages/
|   `-- ProjectSettings/
`-- .gitignore
```

`local-only/` is intentionally excluded from Git. It holds local archives, generated Unity data, WebGL exports, and private experimental scripts that should not be published.

## System Overview

1. The Jetson captures a camera feed and estimates head pose.
2. Pose values are encoded as `k,x,y,z,\n`.
3. The Raspberry Pi receives that stream over UART and republishes it locally over WebSocket.
4. The Unity project connects to that local WebSocket and updates the camera transform.
5. The display optics reflect the rendered image into the vertical glass so the object appears suspended in air.

More detail is in [docs/architecture.md](docs/architecture.md).

## Current State

This is still a partial research/prototype codebase, not a polished product. The public tree now contains only the source and project files needed to understand and continue development.

Important caveat:

- The checked-in Jetson script is a local webcam/WebSocket prototype. It uses the same pose packet format as the UART bridge, but a direct Jetson-to-Pi UART sender is not fully represented in the original snapshot.

## Quick Start

### Unity

- Open `unity-client/` with Unity `2022.3.61f1c1`.
- Load `Assets/Scenes/SampleScene.unity`.
- See [unity-client/README.md](unity-client/README.md).

### Raspberry Pi

- Install the Python dependencies in `raspberry-pi/requirements.txt`.
- Run `uart_bridge.py` on the Pi to read UART data and expose `ws://localhost:12322` for Unity.
- See [raspberry-pi/README.md](raspberry-pi/README.md).

### Jetson Nano

- Install the Python dependencies in `jetson-headpose/requirements.txt`.
- Download `shape_predictor_68_face_landmarks.dat` into `jetson-headpose/models/`.
- Run `headpose_websocket.py` for local pose streaming or debugging.
- See [jetson-headpose/README.md](jetson-headpose/README.md).
