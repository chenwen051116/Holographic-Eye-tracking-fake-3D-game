# Unity Client

## Unity Version

- `2022.3.61f1c1`

## Open The Project

Open this folder directly in Unity Hub:

- `unity-client/`

The current build settings point to:

- `Assets/Scenes/SampleScene.unity`

## Relevant Runtime Scripts

- `Assets/camcam.cs`
  Connects to `ws://localhost:12322` and applies incoming pose values to the camera rotation target.
- `Assets/SphereCameraController.cs`
  Keeps the camera positioned relative to a fixed focus point.
- `Assets/GlobalCameraMirrorController.cs`
  Toggles mirror behavior for all cameras.
- `Assets/MirrorCameraOutput.cs`
  Implements the actual render flip.

Other scripts in `Assets/` are mostly experiments or scene-specific helpers.

## Notes

- Generated Unity folders such as `Library/`, `Logs/`, and `UserSettings/` were intentionally removed from the publishable source tree.
- Previous WebGL export folders were moved to `local-only/` and are not part of the public repository.
