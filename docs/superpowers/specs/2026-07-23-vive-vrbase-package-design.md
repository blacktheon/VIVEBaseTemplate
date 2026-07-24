# Immrsiv Vive VR Base Package — Design

**Date:** 2026-07-23
**Package:** `com.immrsiv.vive-vrbase` (display name "Immrsiv Vive VR Base")
**Project:** VRBaseTemplate, Unity 6000.3.19f1, URP 17.3.0

## Purpose

Let teammates start VR development two ways from this single repo:

1. **Fork workflow** — fork/clone VRBaseTemplate and open it: a complete, pre-configured VR project.
2. **Import workflow** — add `<repo git URL>?path=Packages/com.immrsiv.vive-vrbase` to any existing Unity 6 URP project and follow the setup window: same packages, prefabs, and settings with minimum manual work.

Internal use only; third-party assets (NWH, Vive samples) may be copied into the package freely.

## Repository layout

Everything lives in this repo. Two embedded UPM packages are added under `Packages/`:

```
Packages/
├─ com.immrsiv.vive-vrbase/
│  ├─ package.json
│  ├─ Runtime/
│  │  ├─ Immrsiv.VRBase.asmdef
│  │  ├─ Prefabs/        Environment, Grabbable, ViveRig   (moved from Assets/Prefabs)
│  │  ├─ Scripts/        SwitchControllerHandController, TeleportActivatorController
│  │  │                  (moved from Assets/Scripts/Controllers)
│  │  └─ Art/            MAT_Hand.mat + NWH dependency closure of Environment.prefab
│  ├─ Editor/
│  │  ├─ Immrsiv.VRBase.Editor.asmdef
│  │  ├─ VRBaseSetupWindow.cs
│  │  ├─ Checks/         one class per setup check (see Setup window)
│  │  ├─ ViveDependencyInstaller.cs
│  │  └─ SampleImporter.cs
│  └─ Samples~/VR Project Settings/
│                        copies of Assets/Settings URP assets (PC_RPAsset, PC_Renderer,
│                        Mobile_RPAsset, Mobile_Renderer, volume profiles) keeping
│                        their original GUIDs
└─ com.htc.upm.vive.openxr/
                         full copy of Vive OpenXR Plugin 2.5.1 from
                         Library/PackageCache (Runtime, Editor, Samples~,
                         UnityPackages~, MockRuntime~) — the frozen internal copy;
                         never downloaded from Vive's GitHub again
```

The manifest entry `"com.htc.upm.vive.openxr": "https://github.com/ViveSoftware/VIVE-OpenXR.git?..."` is **removed** from this project; the embedded folder takes over (same version 2.5.1, same GUIDs — no reference breaks).

No file in either package exceeds GitHub's 100 MB limit (verified), so no Git LFS needed. Repo working tree grows by roughly 650 MB (Vive copy 525 MB + moved/copied assets).

## package.json (com.immrsiv.vive-vrbase)

- `name`: `com.immrsiv.vive-vrbase`, `version`: `1.0.0`, `unity`: `6000.3`
- `dependencies` (installed automatically by Package Manager):
  - `com.unity.xr.management`: `4.5.4`
  - `com.unity.xr.interaction.toolkit`: `3.3.2`
  - `com.unity.xr.hands`: `1.7.3`
  - `com.unity.xr.openxr`: `1.16.1`
  - `com.unity.inputsystem`: `1.19.0`
  - `com.unity.render-pipelines.universal`: `17.3.0`
- `samples`: "VR Project Settings" entry.
- The Vive package cannot be a package.json dependency (git/local deps are not
  supported there); it is installed by `ViveDependencyInstaller` writing a
  manifest entry for `com.htc.upm.vive.openxr`. **No repo URL is hardcoded:**
  the installer reads the manifest entry for `com.immrsiv.vive-vrbase` itself
  (a git URL in the import workflow), and reuses the same base URL with
  `?path=Packages/com.htc.upm.vive.openxr`. In the fork workflow the embedded
  folder is already present, so the installer detects it and does nothing.

## Prefab asset resolution

Verified by GUID analysis of the three prefabs:

| Reference type | Examples | How it resolves |
|---|---|---|
| Vive package Runtime | VIVEXRHandGrabber prefabs, PhysicsInteractable.cs, ControllerRaycastPointer.cs | Embedded Vive package (same GUIDs) |
| Sample assets | XRI Default Input Actions, Teleport Interactor.prefab, Vive RealisticHandInteraction demo models/materials | Sample import (Unity samples keep stable GUIDs) |
| Unity package Runtime | XRI scripts, XR Origin, TrackedPoseDriver, UGUI, URP | package.json dependencies |
| Project assets | SwitchControllerHandController.cs, TeleportActivatorController.cs, MAT_Hand.mat | Moved into package Runtime/ |
| NWH assets (Environment only) | Racetrack.fbx, RacetrackTerrain.asset, road/dirt/water materials, Sun.flare | Transitive closure via `AssetDatabase.GetDependencies` moved into Runtime/Art/ |

Assets are **moved**, not copied, so this project has no duplicate GUIDs and keeps
working as the live test bed.

Known issue: Environment.prefab contains one unresolvable GUID
(`1477e370e47d68b49bedd702813ac5c0`) — an already-missing reference. Identify
during implementation; fix or accept explicitly.

Runtime asmdef references (at minimum): XRI runtime, XR Hands, Input System,
Unity.XR.CoreUtils, and the Vive OpenXR / Vive Toolkits asmdefs (exact list
determined from the two scripts' usings during implementation).

## Setup window (goal 3)

Menu: **Immrsiv → VR Base Setup**. Auto-opens once after package install
(`InitializeOnLoad` + a SessionState/EditorPrefs flag). Each check row shows
name, current vs expected state, and a **Fix** button; a **Fix All** runs them
in order. Nothing changes without a click. Checks re-evaluate on window focus.

| # | Check | Expected (captured from this project) | Fix action |
|---|---|---|---|
| 1 | Vive OpenXR package | `com.htc.upm.vive.openxr` 2.5.1 present | Add manifest entry (base URL derived from this package's own manifest entry, `?path=Packages/com.htc.upm.vive.openxr`) |
| 2 | Samples imported | XRI: Starter Assets, Hands Interaction Demo · XR Hands: HandVisualizer · Vive: VIVE OpenXR Samples, VIVE OpenXR Toolkits | `UnityEditor.PackageManager.UI.Sample.Import()` |
| 2b | Sample materials URP | No imported sample material uses built-in Standard/Standard Specular (the frozen Vive `Samples~` ships URP-converted materials; XRI Starter Assets ships Standard materials from an immutable source) | Convert offending materials in place via URP `MaterialUpgrader`/`StandardUpgrader` |
| 2c | Preset Manager | XRI Starter Assets "XRI Default Left/Right Controller InputActionManager" presets registered as type defaults with filters Left/Right (mirrors this project's `PresetManager.asset`) | `Preset.SetDefaultPresetsForType` |
| 3 | Color space | Linear | `PlayerSettings.colorSpace` |
| 4 | Input handling | Input System (new) only | `activeInputHandler = 1` via SerializedObject |
| 5 | Company name | `Immrsiv` (product name stays per-project) | `PlayerSettings.companyName` |
| 6 | Android player | minSdk 29, ARM64, IL2CPP, graphics API GLES3 only (Vulkan removed), texture compression ASTC (both `PlayerSettings.Android.textureCompressionFormats` and the per-machine `EditorUserBuildSettings.androidBuildSubtarget`), default orientation Landscape Left, "Override default package name" unchecked | PlayerSettings API + SerializedObject for the override flag |
| 7 | XR Plug-in Management | OpenXR loader enabled for Standalone and Android, init-on-start | `XRPackageMetadataStore.AssignLoader` / XRGeneralSettingsPerBuildTarget API |
| 8 | OpenXR | "VIVE XR Support" feature set (`com.htc.vive.openxr.featureset.vivexr`) enabled for Standalone + Android; render mode Single Pass Instanced / Multi-view on both platforms; enabled features (from this project): Android — ViveHandTracking, HandInteractionProfile, VIVEFocus3Feature, VIVEFocus3Profile; Standalone — ViveHandTracking, HandInteractionProfile, VIVEFocus3Profile, VIVECosmosProfile | `OpenXRFeatureSetManager` + `OpenXRSettings` / `FeatureHelpers` API |
| 9 | XR Project Validation (advisory) | No outstanding validation issues (mirrors the "Fix All" the user ran) | XR Core Utils `BuildValidator`: run automatic fixes, open the validation page for the rest |
| 10 | URP settings | Mobile_RPAsset (MSAA 4x, HDR off) / PC_RPAsset assigned to quality levels by name heuristic; default render pipeline = PC | Import "VR Project Settings" sample into Assets, then assign via `QualitySettings`/`GraphicsSettings` API |
| 11 | Build target (advisory) | Android suggested | Prompt only — button triggers switch after confirm |

Ordering constraint: check 1 triggers a domain reload (package resolve) before
checks 2–9 make sense; the window state machine simply re-evaluates after
reload, so Fix All is effectively "fix what's currently fixable, re-open, continue".
The window persists a "setup complete" flag when all checks pass.

## Error handling

- Installer/importer failures (offline, bad URL) surface in the window row as a
  red status with the raw error; no silent retries.
- Checks are individually independent; one failing Fix never blocks others.
- Window works on a project where everything is already configured (all green,
  no-op) — this is the fork-workflow case.

## Testing

- **Fork workflow:** this project itself — after asset moves, verify the three
  prefabs have no missing references, scenes still work, and the setup window
  shows all green.
- **Import workflow:** create a scratch Unity 6 URP project, add the package via
  local git URL (or `file:` path), run Fix All, verify: packages resolve,
  samples import, prefabs drag into a scene without missing references, XR
  settings match this project.

## Out of scope

- No copyright/licensing handling (internal use only).
- No support for render pipelines other than URP or Unity versions other than 6000.3.x.
- The NWH vehicle physics *code* is not part of the package — only the art
  assets Environment.prefab references.
