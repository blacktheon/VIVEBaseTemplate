# Task 7 Report: Vive Installer + Samples Importer Checks

## Step 1: ViveDependencyCheck

Created `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ViveDependencyCheck.cs` verbatim from the brief. Detects the Vive package via `Directory.Exists("Packages/com.htc.upm.vive.openxr")` (embedded folder). Fix derives the install URL from how `com.immrsiv.vive-vrbase` appears in manifest.json — file: sibling path-swap or git `?path=` query-swap. No hardcoded repo URL.

## Step 2: SamplesImportedCheck

Created `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/SamplesImportedCheck.cs`. One API deviation from brief: added a `GetSamples()` helper that tries `Sample.FindByPackage(package, null)` first, and if it returns empty, falls back to `PackageInfo.FindForPackageName(package).version` to resolve the installed version string before calling `FindByPackage` again. This guards against Unity versions where null is rejected as a version argument. The core guard `if (sample.displayName == name && !sample.isImported)` is unchanged from the brief (struct default has null displayName).

## Step 3: Registry Order

Updated `SetupCheck.cs` registry: `ViveDependencyCheck` and `SamplesImportedCheck` now appear first, followed by the four Task-6 checks (ColorSpaceCheck, InputHandlerCheck, CompanyNameCheck, AndroidPlayerCheck).

## Step 4: RunChecks Results

Command: `Unity.exe -batchmode -quit -projectPath . -executeMethod Immrsiv.VRBase.Editor.SetupCLI.RunChecks -logFile Logs/task7.log`

Exit code: 0 (success)

Six [SetupCheck] lines verbatim from Logs/task7.log:
```
[SetupCheck] PASS | VIVE OpenXR Plugin 2.5.1 (internal copy) | Installed.
[SetupCheck] PASS | Required package samples imported | All 5 samples imported.
[SetupCheck] PASS | Color space: Linear | Current: Linear, expected: Linear
[SetupCheck] PASS | Active input handling: Input System Package (new) | Current: 1 (0=old, 1=new, 2=both), expected: 1. Changing this requires an editor restart.
[SetupCheck] PASS | Company name: Immrsiv | Current: 'Immrsiv', expected: 'Immrsiv'. (Product name is per-project and not enforced.)
[SetupCheck] PASS | Android player: minSdk 29, ARM64, IL2CPP, GLES3 (no Vulkan), ASTC, Landscape Left | All Android player settings match.
[SetupCheck] done, 0 failure(s).
```

ViveDependencyCheck passes because `Packages/com.htc.upm.vive.openxr` is the embedded folder (Task 1).
SamplesImportedCheck passes because all 5 samples are already under `Assets/Samples/` (pre-existing).

## Step 5: Commit

Commit `0dd57ab` on branch `feature/vrbase-package`:
- Message: "Add Vive dependency installer and sample importer checks"
- Files: 5 changed (2 new .cs + 2 new .meta + 1 modified SetupCheck.cs)

## API Deviations

- `GetSamples()` fallback added: if `Sample.FindByPackage(pkg, null)` returns empty, resolves version via `PackageInfo.FindForPackageName` before retrying. This is the documented fallback from the brief's GROUND-TRUTH RULE and does not alter check semantics.
- Meta files created manually (Unity not open to auto-generate): used `MonoImporter` format matching existing checks' meta files.
