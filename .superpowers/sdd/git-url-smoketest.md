# Git-URL Import Smoke Test Report

**Date:** 2026-07-23  
**Branch:** feature/vrbase-package  
**HEAD at test start:** b12e23f  
**HEAD at test end:** 7f71921 (bug fix committed during test — see Bug Found below)  
**Unity version:** 6000.3.19f1

---

## Step Outcomes

| Step | Result | Notes |
|------|--------|-------|
| 1 Bare clone | PASS | `git clone --bare` completed in ~1.5 s (local copy, no network) |
| 2 Create scratch project | PASS | Unity exit 0, "Batchmode quit successfully", manifest created |
| 3 Inject manifest entry | PASS | `com.immrsiv.vive-vrbase` inserted as first dependency with `file:///...?path=...#feature/vrbase-package` |
| 4a FixAll pass 1 (initial) | FAIL → fixed | BUG: ViveDependencyCheck.Fix took `file:` branch before `?path=` branch — see below |
| 4b FixAll pass 1 (retry) | PASS | 80.8 s; Vive entry derived and written; exit 0 |
| 4c FixAll pass 2 | PASS | 67.8 s; remaining checks fixed (samples, OpenXR features); exit 0 |
| 5 Manifest Vive entry | PASS | Entry correctly derived — see verbatim below |
| 6a RunChecks | PASS | Exit 0; 11 PASS, 1 advisory WARN (build target) |
| 6b ScanPrefabs | PASS | Exit 0; `[Scan] complete. 0 problem(s).` |
| 7 Cleanup | PASS | Scratch project, create log, and bare clone deleted |

---

## Bug Found and Fixed

**Root cause:** `ViveDependencyCheck.Fix` tested `source.StartsWith("file:")` before `source.Contains("?path=")`.  
The git-URL form `file:///C:/...repo.git?path=Packages/com.immrsiv.vive-vrbase#branch` starts with `file:`, so it entered the plain-sibling-folder branch. The regex `com.immrsiv.vive-vrbase/?$` couldn't match (because `?path=...` follows), `viveSource == source`, and it threw:

```
[SetupCheck] fix failed: VIVE OpenXR Plugin 2.5.1 (internal copy): System.InvalidOperationException:
Cannot derive the com.htc.upm.vive.openxr location from
'file:///C:/Work/Unity/DSTA/VRBaseTemplate-bare.git?path=Packages/com.immrsiv.vive-vrbase#feature/vrbase-package'.
Add it to manifest.json manually (sibling folder of this package).
  at Immrsiv.VRBase.Editor.ViveDependencyCheck.Fix () [0x00125] in
  .\Library\PackageCache\com.immrsiv.vive-vrbase@90a090d1d880\Editor\Setup\Checks\ViveDependencyCheck.cs:72
```

**Fix (commit 7f71921):** Reordered the conditions — `?path=` check first (catches all git-URL forms including `file:///repo.git?path=...`), then `file:` for plain local-disk siblings.

---

## Derived Vive Manifest Entry (verbatim)

```json
"com.htc.upm.vive.openxr": "file:///C:/Work/Unity/DSTA/VRBaseTemplate-bare.git?path=/Packages/com.htc.upm.vive.openxr#feature/vrbase-package",
```

Notes:
- The `?path=` swap correctly changed `Packages/com.immrsiv.vive-vrbase` → `/Packages/com.htc.upm.vive.openxr` (leading `/` added by the regex replacement `$1/Packages/...`).
- The `#feature/vrbase-package` revision was preserved.
- URL form `file:///` with `.git` suffix worked directly — no `git+file:///` prefix needed.

---

## URL Form That Worked

`file:///C:/Work/Unity/DSTA/VRBaseTemplate-bare.git?path=...#branch`

UPM 6000.3.19f1 recognizes `.git`-suffixed `file:///` URLs as git packages without a `git+` prefix.  
The `git+file:///` form was not tested (not needed).

---

## All [SetupCheck] Lines (RunChecks pass)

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
[SetupCheck] WARN | Active build target: Android (Vive Focus) | Current: StandaloneWindows64. Suggested: Android (deploys to the headset). Switching reimports assets and may take a while.
[SetupCheck] done, 0 failure(s).
```

## [Scan] Line

```
[Scan] complete. 0 problem(s).
```

---

## Timings

| Operation | Duration |
|-----------|----------|
| Bare clone (local) | ~1.5 s |
| Create scratch project | ~8.1 s |
| FixAll pass 1 (re-fetch + compile fixed package + Client.Resolve) | ~80.8 s |
| FixAll pass 2 | ~67.8 s |
| RunChecks | ~14.2 s |
| ScanPrefabs | ~11.1 s |

UPM git resolve for a ~1 GB local bare repo took ~80 s total (dominated by re-import, not clone transfer).

---

## Overall Result: PASS (after one in-session bug fix)

The git-URL `?path=` swap code path is verified end-to-end once the condition ordering was corrected. The fix was committed to `feature/vrbase-package` as `7f71921` before the smoke test was re-run.
