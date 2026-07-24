### Task 11: End-to-end import-workflow test in a scratch project

**Files:**
- Create (outside repo, throwaway): `C:\Work\Unity\DSTA\VRBaseScratch\`
- No repo files change unless bugs are found (fix + commit under the relevant earlier task's message style).

**Interfaces:**
- Consumes: everything.
- Produces: verified import workflow; this is the acceptance test for the whole plan.

- [ ] **Step 1: Create a scratch project**

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -createProject "C:\Work\Unity\DSTA\VRBaseScratch" -logFile "C:\Work\Unity\DSTA\VRBaseScratch-create.log"
```
Expected: exit 0, folder created with `Packages/manifest.json`.

- [ ] **Step 2: Add the template package via file: reference**

In `C:\Work\Unity\DSTA\VRBaseScratch\Packages\manifest.json` add as the first dependency:
```json
    "com.immrsiv.vive-vrbase": "file:C:/Work/Unity/DSTA/VRBaseTemplate/Packages/com.immrsiv.vive-vrbase",
```

- [ ] **Step 3: Resolve + first FixAll (installs Vive package, imports samples, applies settings)**

```powershell
$u = "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe"
$p = "C:\Work\Unity\DSTA\VRBaseScratch"
& $u -batchmode -quit -projectPath $p -executeMethod Immrsiv.VRBase.Editor.SetupCLI.FixAll -logFile "$p\fix1.log"; $LASTEXITCODE
& $u -batchmode -quit -projectPath $p -executeMethod Immrsiv.VRBase.Editor.SetupCLI.FixAll -logFile "$p\fix2.log"; $LASTEXITCODE
```
Two passes: the first adds the Vive manifest entry (`file:` sibling derivation) and resolves packages; the second run — with the Vive package now present — imports samples and applies the remaining settings. Expected: both exit 0. Verify `$p\Packages\manifest.json` now contains `"com.htc.upm.vive.openxr": "file:C:/Work/Unity/DSTA/VRBaseTemplate/Packages/com.htc.upm.vive.openxr"`.

- [ ] **Step 4: Final RunChecks — everything green**

```powershell
& $u -batchmode -quit -projectPath $p -executeMethod Immrsiv.VRBase.Editor.SetupCLI.RunChecks -logFile "$p\checks.log"; $LASTEXITCODE
```
Expected: exit 0 — every non-advisory check PASS (BuildTarget may WARN). If anything FAILs, debug the corresponding check/fix (systematic-debugging), patch it in the template repo, commit, and repeat from Step 3.

- [ ] **Step 5: Prefab integrity in the scratch project**

```powershell
& $u -batchmode -quit -projectPath $p -executeMethod Immrsiv.VRBase.Editor.ValidationCLI.ScanPrefabs -logFile "$p\scan.log"; $LASTEXITCODE
```
Expected: exit 0, `[Scan] complete. 0 problem(s).` — proves the three prefabs fully resolve from package + samples + Vive copy in a virgin project.

- [ ] **Step 6: Sanity-check this template project one last time**

Run RunChecks and ScanPrefabs against `C:\Work\Unity\DSTA\VRBaseTemplate` (same commands, project path swapped). Expected: both exit 0.

- [ ] **Step 7: Clean up and commit**

```powershell
Remove-Item -Recurse -Force "C:\Work\Unity\DSTA\VRBaseScratch", "C:\Work\Unity\DSTA\VRBaseScratch-create.log"
git status   # should be clean, or contain only deliberate fixes already committed
git commit --allow-empty -m "Verify import workflow end-to-end in scratch project"
```

---

## Post-plan notes for the executor

- **Unity must be closed** for every batch command. If `Temp\UnityLockfile` exists, ask the user to close the editor.
- If a batch run hangs > 10 minutes, read the log tail — Android target switches and first imports are slow but log continuously.
- The `Sample` struct's `FindByPackage(name, version)` second parameter accepts `null` for "installed version" — if the 1.19/6000.3 API rejects null, pass the installed version string obtained from `UnityEditor.PackageManager.PackageInfo.FindForPackageName(name).version`.
- When the user next opens Unity interactively, the setup window auto-opens once (fork workflow shows all green) — expected behavior, mention it in the final report.
