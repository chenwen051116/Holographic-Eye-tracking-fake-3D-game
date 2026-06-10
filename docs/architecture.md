# Architecture

## Goal

The prototype renders a Unity scene that visually tracks the viewer's head pose so the virtual object appears more stable in the real world when seen through a beam-splitter-style display.

## Hardware Roles

- Jetson Nano: captures the user's face and estimates head pose
- Raspberry Pi: runs Unity and bridges incoming pose packets into a local interface the Unity client can consume
- Display stack: screen + vertical beam splitter / glass combiner for a Pepper's-Ghost-like floating image effect

## Data Flow

```text
camera
  -> Jetson Nano head-pose estimation
  -> pose packet: k,x,y,z,\n
  -> UART
  -> Raspberry Pi bridge
  -> local WebSocket (ws://localhost:12322)
  -> Unity camera controller
  -> rendered scene
  -> reflected through beam splitter into vertical glass
```

## Unity Integration

The sample Unity scene uses a local WebSocket client script to receive pose packets and apply them as camera rotation targets. The main tracked scene is:

- `unity-client/Assets/Scenes/SampleScene.unity`

Key scripts already present in the scene include:

- `camcam.cs`: receives pose packets from `ws://localhost:12322`
- `SphereCameraController.cs`: keeps the camera positioned around a focus point
- `GlobalCameraMirrorController.cs` and `MirrorCameraOutput.cs`: mirror toggle support for display alignment

There are also disabled experimental scripts in the scene for alternate WebSocket-based prototypes.

## Optics

The display concept uses a vertical light splitter and glass surface so the rendered image is reflected into the viewer's line of sight. That creates the impression that the object exists inside the physical space rather than only on a flat monitor.

## Repository Notes

This repository was cleaned for publication:

- Unity generated folders were removed from the public tree
- WebGL build exports were moved out of the public tree
- local archives were moved out of the public tree
- private experimental scripts with embedded credentials were moved out of the public tree

## Known Gaps

- The original snapshot contains a Jetson pose prototype that streams over WebSocket, not a complete UART sender.
- The Pi-side UART bridge is now documented and exposed as the intended runtime entry point for Unity.
- The exact calibration pipeline for mapping physical viewer position to the final holographic camera transform is not fully documented in the original files.
