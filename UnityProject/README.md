# Placement Panic – Unity Source Project

This folder contains the clean Unity source project for **PLACEMENT PANIC – From Backlogs to Boardrooms**.

## Requirements
- **Unity Version**: `6000.7.0f1` (Unity 6.7 LTS)
- **Render Pipeline**: Universal Render Pipeline (URP 2D, `com.unity.render-pipelines.universal@17.7.0`)
- **Input**: Unity Input System (`com.unity.inputsystem@6.7.0`)
- **UI / Text**: Unity UI (`com.unity.ugui@2.7.0`) with TextMeshPro

## Included Directories
- `Assets/` – Scenes (`Assets/Scenes/SampleScene.unity`), C# gameplay & presentation scripts (`Assets/Survival/Scripts/`), prefabs (`Assets/Survival/Prefabs/`), artwork & sprites (`Assets/Survival/PlacementArt/`, `Assets/Survival/Sprites/`), URP/Input settings (`Assets/Settings/`), TextMeshPro resources (`Assets/TextMesh Pro/`), and headless WebGL build helper (`Assets/Editor/WebGLBuilder.cs`).
- `Packages/` – `manifest.json` and `packages-lock.json` pinning all package dependencies.
- `ProjectSettings/` – Project, build, input, physics, quality, and player configuration.

## How to Open & Run
1. Open **Unity Hub** and click **Add** -> **Add project from disk**.
2. Select this `UnityProject/` folder and open it with Unity **`6000.7.0f1`**.
3. Wait for Unity to regenerate the `Library/` cache and resolve packages from `Packages/manifest.json`.
4. Open `Assets/Scenes/SampleScene.unity` and press **Play** in the Editor.
