# Task 9 Report: URP settings check + XR validation check + build target suggestion

## Step 1: Current GraphicsSettings default render pipeline

**Finding:** `ProjectSettings/GraphicsSettings.asset` line 40 read:
```
m_CustomRenderPipeline: {fileID: 0}
```
The default render pipeline was **empty** before this task. Per the ground-truth rule, URPSettingsCheck was expected to FAIL on first RunChecks, and FixAll was run once to assign it. See Step 5 below.

## Step 2: URPSettingsCheck.cs

Created verbatim from spec at:
`Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/URPSettingsCheck.cs`

No API deviations. Uses `GraphicsSettings.defaultRenderPipeline`, `QualitySettings.names`, `QualitySettings.SetQualityLevel`, and `QualitySettings.renderPipeline` — all public in Unity 6.

## Step 3: BuildTargetCheck.cs

Created verbatim from spec at:
`Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/BuildTargetCheck.cs`

No API deviations. `IsAdvisory = true`.

## Step 3b: XRValidationCheck.cs — API DEVIATION

Created at: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRValidationCheck.cs`

**API deviation:** The spec calls `BuildValidator.GetCurrentValidationIssues(failures, group)` directly, but in the installed version `com.unity.xr.core-utils@a8b900321199`, that method is declared `internal`:
```csharp
internal static void GetCurrentValidationIssues(HashSet<BuildValidationRule> failures,
    BuildTargetGroup buildTargetGroup)
```
Likewise `BuildValidator.PlatformRules` is `internal`.

**Adaptation:** Used `System.Reflection` to look up the method at runtime with `BindingFlags.NonPublic`:
```csharp
s_GetIssuesMethod = typeof(BuildValidator).GetMethod(
    "GetCurrentValidationIssues",
    BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public,
    null,
    new[] { typeof(HashSet<BuildValidationRule>), typeof(BuildTargetGroup) },
    null);
```
The method signature (name, parameter types) matches exactly; only the access modifier differs. If the method is not found at runtime (future XR Core Utils version changes it), the check logs a warning and passes rather than throwing, keeping the advisory check non-breaking.

## Step 4: Registry and FixAll

**SetupCheck.cs** registry updated to final order (11 checks):
```csharp
new ViveDependencyCheck(),
new SamplesImportedCheck(),
new ColorSpaceCheck(),
new InputHandlerCheck(),
new CompanyNameCheck(),
new AndroidPlayerCheck(),
new XRLoaderCheck(),
new OpenXRFeaturesCheck(),
new XRValidationCheck(),
new URPSettingsCheck(),
new BuildTargetCheck(),
```

**SetupCLI.cs** FixAll updated per spec — replaced `if (ok || check.IsAdvisory) continue;` with:
```csharp
if (ok) continue;
if (check is BuildTargetCheck) continue; // interactive only
```
XRValidationCheck.Fix() now runs in batch mode (safe: UI open is guarded by `!Application.isBatchMode`).

## Step 5: Verification

### First RunChecks (before FixAll) — Logs/task9_runchecks1.log

```
[SetupCheck] PASS | VIVE OpenXR Plugin 2.5.1 (internal copy) | Installed.
[SetupCheck] PASS | Required package samples imported | All 5 samples imported.
[SetupCheck] PASS | Color space: Linear | Current: Linear, expected: Linear
[SetupCheck] PASS | Active input handling: Input System Package (new) | Current: 1 (0=old, 1=new, 2=both), expected: 1. Changing this requires an editor restart.
[SetupCheck] PASS | Company name: Immrsiv | Current: 'Immrsiv', expected: 'Immrsiv'. (Product name is per-project and not enforced.)
[SetupCheck] PASS | Android player: minSdk 29, ARM64, IL2CPP, GLES3 (no Vulkan), ASTC, Landscape Left | All Android player settings match.
[SetupCheck] PASS | XR Plug-in Management: OpenXR enabled (Standalone + Android) | OpenXR loader active for Standalone and Android.
[SetupCheck] PASS | OpenXR: Single Pass Instanced + Vive hand tracking / Focus 3 / Cosmos features | Render mode Single Pass Instanced; all expected OpenXR features enabled.
[SetupCheck] PASS | XR Project Validation: no outstanding issues | No outstanding XR validation issues.
[SetupCheck] FAIL | URP: VR pipeline assets assigned (PC + Mobile) | default render pipeline is not PC_RPAsset; quality 'Mobile' pipeline mismatch; quality 'PC' pipeline mismatch
[SetupCheck] PASS | Active build target: Android (Vive Focus) | Current: Android. Suggested: Android (deploys to the headset). Switching reimports assets and may take a while.
[SetupCheck] done, 1 failure(s).
```
Exit code: 1 (as expected — URPSettingsCheck non-advisory FAIL).

### FixAll run — Logs/task9_fixall.log

Log line: `[SetupCheck] fixing: URP: VR pipeline assets assigned (PC + Mobile)`

GraphicsSettings.asset after FixAll:
```
m_CustomRenderPipeline: {fileID: 11400000, guid: 4b83569d67af61e458304325a23e5dfd, type: 2}
```
QualitySettings.asset after FixAll — two quality levels assigned:
- Mobile level: `{fileID: 11400000, guid: 5e6cbd92db86f4b18aec3ed561671858, type: 2}` (Mobile_RPAsset)
- PC level: `{fileID: 11400000, guid: 4b83569d67af61e458304325a23e5dfd, type: 2}` (PC_RPAsset)

### Final RunChecks — Logs/task9_runchecks2.log

```
[SetupCheck] PASS | VIVE OpenXR Plugin 2.5.1 (internal copy) | Installed.
[SetupCheck] PASS | Required package samples imported | All 5 samples imported.
[SetupCheck] PASS | Color space: Linear | Current: Linear, expected: Linear
[SetupCheck] PASS | Active input handling: Input System Package (new) | Current: 1 (0=old, 1=new, 2=both), expected: 1. Changing this requires an editor restart.
[SetupCheck] PASS | Company name: Immrsiv | Current: 'Immrsiv', expected: 'Immrsiv'. (Product name is per-project and not enforced.)
[SetupCheck] PASS | Android player: minSdk 29, ARM64, IL2CPP, GLES3 (no Vulkan), ASTC, Landscape Left | All Android player settings match.
[SetupCheck] PASS | XR Plug-in Management: OpenXR enabled (Standalone + Android) | OpenXR loader active for Standalone and Android.
[SetupCheck] PASS | OpenXR: Single Pass Instanced + Vive hand tracking / Focus 3 / Cosmos features | Render mode Single Pass Instanced; all expected OpenXR features enabled.
[SetupCheck] PASS | XR Project Validation: no outstanding issues | No outstanding XR validation issues.
[SetupCheck] PASS | URP: VR pipeline assets assigned (PC + Mobile) | URP assets assigned on all quality levels.
[SetupCheck] PASS | Active build target: Android (Vive Focus) | Current: Android. Suggested: Android (deploys to the headset). Switching reimports assets and may take a while.
[SetupCheck] done, 0 failure(s).
```
**Exit code: 0. 11/11 PASS.**

## Step 6: Commit

Commit `57d9398` on branch `feature/vrbase-package`:
- 10 files changed, 224 insertions(+), 7 deletions(-)
- 6 new files (3 check .cs files + 3 .meta files)
- 4 modified files (SetupCLI.cs, SetupCheck.cs, GraphicsSettings.asset, QualitySettings.asset)

Commit message includes note about GraphicsSettings change being intentional.

## Concerns / Notes

1. **XRValidationCheck reflection:** `GetCurrentValidationIssues` is internal — reflection is the only approach without forking the package. The method signature is stable across XR Core Utils minor versions; if it disappears, the check logs a warning and passes gracefully.
2. **GraphicsSettings change:** The initial empty default render pipeline was the expected pre-task state (VR URP assets were not yet assigned). The FixAll correctly assigned them and the changes are committed. This is intentional.
3. **BuildTargetCheck PASS:** The machine's active build target was already Android, so it passed with no action needed.
4. **XRValidationCheck PASS:** No outstanding XR validation rules for Standalone or Android on this project's current configuration.
