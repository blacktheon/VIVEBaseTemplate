### Task 8 Report: XR loader + OpenXR features checks

---

**Step 1 – XRLoaderCheck created**
File: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRLoaderCheck.cs`
Verbatim from brief. Uses `XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget` to verify OpenXR loader is active for both `BuildTargetGroup.Standalone` and `BuildTargetGroup.Android`. Fix path creates missing assets and calls `XRPackageMetadataStore.AssignLoader`.

**Step 2 – OpenXRFeaturesCheck created**
File: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/OpenXRFeaturesCheck.cs`
Verbatim from brief. Checks `renderMode == SinglePassInstanced` and that expected feature class names (ViveHandTracking, HandInteractionProfile, VIVEFocus3Feature/Profile, VIVECosmosProfile) are enabled per build target group. Uses `FeatureHelpers.RefreshFeatures` then `OpenXRSettings.GetSettingsForBuildTargetGroup`.

**Step 3 – Registry updated**
`SetupCheck.cs` registry now: ViveDependencyCheck, SamplesImportedCheck, ColorSpaceCheck, InputHandlerCheck, CompanyNameCheck, AndroidPlayerCheck, XRLoaderCheck, OpenXRFeaturesCheck.

**Step 4 – RunChecks verification (Logs/task8.log)**
Compiled clean: `Tundra build success`. Eight [SetupCheck] PASS lines:
```
[SetupCheck] PASS | VIVE OpenXR Plugin 2.5.1 (internal copy) | Installed.
[SetupCheck] PASS | Required package samples imported | All 5 samples imported.
[SetupCheck] PASS | Color space: Linear | Current: Linear, expected: Linear
[SetupCheck] PASS | Active input handling: Input System Package (new) | Current: 1 (0=old, 1=new, 2=both), expected: 1. Changing this requires an editor restart.
[SetupCheck] PASS | Company name: Immrsiv | Current: 'Immrsiv', expected: 'Immrsiv'. (Product name is per-project and not enforced.)
[SetupCheck] PASS | Android player: minSdk 29, ARM64, IL2CPP, GLES3 (no Vulkan), ASTC, Landscape Left | All Android player settings match.
[SetupCheck] PASS | XR Plug-in Management: OpenXR enabled (Standalone + Android) | OpenXR loader active for Standalone and Android.
[SetupCheck] PASS | OpenXR: Single Pass Instanced + Vive hand tracking / Focus 3 / Cosmos features | Render mode Single Pass Instanced; all expected OpenXR features enabled.
[SetupCheck] done, 0 failure(s).
```
Exit code: 0.

**Step 5 – Commit**
Commit `5a04fa7`: "Add XR loader and OpenXR feature setup checks"
Files: XRLoaderCheck.cs, XRLoaderCheck.cs.meta, OpenXRFeaturesCheck.cs, OpenXRFeaturesCheck.cs.meta, SetupCheck.cs (5 files, 173 insertions).

---

**API Deviations**
None. `OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup)` is present in
`Library/PackageCache/com.unity.xr.openxr@ef0033a586bf/Runtime/Settings/OpenXRSettings.cs` line 68 and compiles without issue against this package version. No fallback was needed.
