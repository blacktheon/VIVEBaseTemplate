# VRBaseTemplate — project conventions

Unity 6000.3.19f1 · URP 17.3.0 · Vive OpenXR (Android/Focus 3 + PC streaming).
This repo is BOTH a forkable VR template project AND the host of two embedded
UPM packages under `Packages/`:

- `com.immrsiv.vive-vrbase` — the distributable template package (prefabs,
  XR dependencies, "VR Project Settings" sample, setup window). Import URL:
  `https://github.com/LDRSG/VRBaseTemplate.git?path=Packages/com.immrsiv.vive-vrbase`
- `com.htc.upm.vive.openxr` — frozen internal copy of Vive OpenXR 2.5.1.
  Never reinstall it from Vive's GitHub; the setup window installs this copy.

Design spec and implementation plan: `docs/superpowers/specs/`, `docs/superpowers/plans/`.
Execution audit trail (task briefs/reports/review verdicts): `.superpowers/sdd/`.

## Ground-truth rule

This project IS the reference configuration. Every non-advisory setup check
must PASS here. If a check fails in this project, the check reads the wrong
thing — fix the check, never the project settings.

## Batch verification (Unity editor MUST be closed — check `Temp/UnityLockfile`)

```powershell
$u = "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe"
# All 13 setup checks (exit 0 = no non-advisory failures):
& $u -batchmode -quit -projectPath . -executeMethod Immrsiv.VRBase.Editor.SetupCLI.RunChecks -logFile Logs\checks.log
# Fix everything fixable non-interactively:
& $u -batchmode -quit -projectPath . -executeMethod Immrsiv.VRBase.Editor.SetupCLI.FixAll -logFile Logs\fix.log
# Missing-reference scan of the three template prefabs (exit 0 = clean):
& $u -batchmode -quit -projectPath . -executeMethod Immrsiv.VRBase.Editor.ValidationCLI.ScanPrefabs -logFile Logs\scan.log
```

Quirks:
- Plain `-batchmode -quit` runs (no `-executeMethod`) may exit 1 on SUCCESS on
  this machine — judge by the log ("Batchmode quit successfully", no `error CS`).
  Runs with `-executeMethod` set their exit code explicitly and are reliable.
- Use generous timeouts (up to 10 min); first imports are slow but log steadily.
- In a fresh consumer project, `FixAll` needs TWO passes: pass 1 installs the
  Vive package (domain reload), pass 2 imports Vive samples + features.

## Code layout

- Setup checks: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/*.cs`,
  registered in `SetupCheck.cs` (`SetupCheckRegistry.CreateAll`, fix order matters:
  Vive install → samples → settings). Contract: `Label` / `Evaluate(out details)` /
  `Fix()` / `IsAdvisory` (advisory = WARN, never fails CI; only `BuildTargetCheck`
  is skipped by Fix All — it's interactive).
- `ViveDependencyCheck.Fix` derives the Vive install URL from this package's own
  manifest entry (`?path=` swap for git URLs — test `?path=` BEFORE `file:`;
  sibling-path swap for plain `file:`). No hardcoded repo URLs anywhere.
- Expected setting values are captured from this project — see the spec's check
  table before changing any expected value.

## Gotchas

- `.gitignore` ignores `*.unitypackage` but negates
  `Packages/com.htc.upm.vive.openxr/**/*.unitypackage` (Vive's `UnityPackages~`
  payload must stay tracked).
- Sample-imported assets under `Assets/Samples/` are intentionally NOT in the
  package: Unity samples keep stable GUIDs, so prefab references resolve after
  sample import on consumer machines.
- The embedded Vive package.json declares sample path `Samples~/ToolKits` while
  the folder is `Toolkits` — upstream quirk, harmless on Windows/macOS; do not
  "fix" one side only.
- The frozen Vive `Samples~` materials were URP-converted IN PLACE (synced from
  this template's converted `Assets/Samples` copies, same GUIDs). If a Vive
  sample material ever renders pink, sync the converted copy over the `Samples~`
  original again — never ship built-in Standard-shader materials in the frozen copy.
- Per-machine settings (Build Settings texture compression =
  `EditorUserBuildSettings.androidBuildSubtarget`) can't ship via the repo —
  they are enforced by `AndroidPlayerCheck` on each machine instead.
- UPM lock-pins EACH git package to its own commit hash: updating
  com.immrsiv.vive-vrbase does NOT update com.htc.upm.vive.openxr even though
  they share the repo — remind consumers to update both when Vive-copy content
  changes.
- `SampleMaterialsCheck.Fix` converts Standard-shader sample materials to URP
  IN PLACE (URP `StandardUpgrader`), never by sample re-import: some sources
  are immutable and ship Standard materials forever (XRI Starter Assets), so
  re-importing loops red. Never "fix" this check back to re-importing.
- Never ship sample-settings assets with GUIDs inherited from Unity's URP
  project template — they collide with every consumer project created from
  that template (this bit us once; the five VR Project Settings assets now
  have unique regenerated GUIDs).
- Commit messages end with: `Co-Authored-By: Claude Fable 5 <noreply@anthropic.com>`.
