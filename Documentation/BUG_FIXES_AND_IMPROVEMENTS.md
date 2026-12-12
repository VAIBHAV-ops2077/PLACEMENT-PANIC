# Placement Panic – Engineering & DevOps Improvements

## Summary
Gameplay scripts (`Assets/Survival/Scripts/*.cs`), scenes, prefabs, and art assets were **preserved without altering gameplay mechanics**. Improvements focused on repository organization, build reproducibility, and WebGL build diagnostics.

---

## 1. Repository Standardization & `.gitignore`
- Structured the repository with `UnityProject/`, `Documentation/`, root `README.md`, `UnityProject/README.md`, and `.gitignore`.
- Configured `.gitignore` to exclude `Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`, `Logs/`, `UserSettings/`, `GeneratedAssets/`, `WebBuild/`, `.vs/`, `.vscode/`, `*.csproj`, `*.sln`, `*.slnx`, and archive/binary outputs (`*.exe`, `*.zip`, `*.apk`, etc.) while preserving `Assets/`, `Packages/`, `ProjectSettings/`, and `.meta` files.

---

## 2. Reproducible Headless WebGL Build Script (`WebGLBuilder.cs`)
Added `UnityProject/Assets/Editor/WebGLBuilder.cs` to configure lightweight browser-compatible settings programmatically for CI/CLI builds:
- `EditorUserBuildSettings.development = false` (`BuildOptions.None`)
- `PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled` (avoids static-host `Content-Encoding` issues on GitHub Pages)
- `PlayerSettings.WebGL.threadsSupport = false` (avoids `SharedArrayBuffer` / COOP+COEP header requirements)
- `PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Low)`
- `PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, Il2CppCodeGeneration.OptimizeSize)` and `UserBuildSettings.codeOptimization = WasmCodeOptimization.DiskSize`
- `PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { GraphicsDeviceType.OpenGLES3 })` (WebGL 2.0)

---

## 3. Build Diagnostics & Disk Space Mitigation
- **Issue 1 – C: Drive Space & Slow Initial Build**: Drive `C:` had only ~10 GB free during the initial clean WebGL IL2CPP/Emscripten build. Moved the active Unity build workspace, `TEMP`/`TMP`, and WebGL output to `D:\PlacementPanic\`.
- **Issue 2 – PackageCache Filter Regression (Resolved)**: An intermediate cache move using a `Player*` file exclusion unintentionally skipped `PlayerConnectionMessageIds.cs` / `PlayerTestAssemblyProvider.cs` inside `Library/PackageCache`, causing `UnityEngine.TestRunner` compilation errors. Restoring `Library/PackageCache` cleanly resolved all compile errors.
- **Issue 3 – `EM_CACHE` Override with `FROZEN_CACHE` (Resolved)**: Setting `EM_CACHE` to an empty directory caused Emscripten to fail with `FROZEN_CACHE is set, but cache file is missing: "sysroot_install.stamp"`. Removing the `EM_CACHE` override allowed Unity's bundled frozen Emscripten cache to be used normally.
