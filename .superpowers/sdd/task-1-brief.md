### Task 1: Embed Vive OpenXR 2.5.1 as a local package

**Files:**
- Create: `Packages/com.htc.upm.vive.openxr/**` (copy of `Library/PackageCache/com.htc.upm.vive.openxr@df2fc918e700`)
- Modify: `Packages/manifest.json` (remove git entry), `Packages/packages-lock.json` (remove entry)
- Delete: `Assets/VIVEOpenXRInstaller.cs` + `.meta` (obsolete — it installs from Vive's GitHub, which the design forbids)

**Interfaces:**
- Consumes: nothing.
- Produces: virtual asset path `Packages/com.htc.upm.vive.openxr/package.json` resolvable in later tasks; packages-lock source `"embedded"` for `com.htc.upm.vive.openxr`.

- [ ] **Step 1: Confirm Unity is closed and Packages/ is not gitignored**

Run: `Test-Path Temp\UnityLockfile; Select-String -Path .gitignore -Pattern 'Packages' -SimpleMatch`
Expected: `False` (or ask the user to close Unity), and no `.gitignore` line ignoring `Packages/` (lines like `Packages/com.*` would be a problem — if found, stop and resolve before continuing).

- [ ] **Step 2: Copy the package out of the cache**

```powershell
robocopy "Library\PackageCache\com.htc.upm.vive.openxr@df2fc918e700" "Packages\com.htc.upm.vive.openxr" /E /NFL /NDL /NJH /NJP
attrib -R "Packages\com.htc.upm.vive.openxr\*" /S
```
Expected: robocopy exit code ≤ 3 (1 = files copied). Verify: `(Get-Content Packages\com.htc.upm.vive.openxr\package.json -Raw | ConvertFrom-Json).version` prints `2.5.1`.

- [ ] **Step 3: Remove the git dependency from manifest and lock**

In `Packages/manifest.json` delete the line:
```json
    "com.htc.upm.vive.openxr": "https://github.com/ViveSoftware/VIVE-OpenXR.git?path=com.htc.upm.vive.openxr",
```
In `Packages/packages-lock.json` delete the whole `"com.htc.upm.vive.openxr": { ... }` object (keep JSON valid — watch trailing commas).

- [ ] **Step 4: Delete the obsolete installer**

```powershell
Remove-Item Assets\VIVEOpenXRInstaller.cs, Assets\VIVEOpenXRInstaller.cs.meta
```

- [ ] **Step 5: Verify Unity resolves the embedded package**

Run: `& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -projectPath . -logFile Logs\task1.log; $LASTEXITCODE`
Expected: exit code 0. Then `Select-String Packages\packages-lock.json -Pattern '"com.htc.upm.vive.openxr"' -Context 0,3` shows `"source": "embedded"`.

- [ ] **Step 6: Commit**

```powershell
git add Packages/com.htc.upm.vive.openxr Packages/manifest.json Packages/packages-lock.json
git rm --cached Assets/VIVEOpenXRInstaller.cs Assets/VIVEOpenXRInstaller.cs.meta 2>$null; git add -A Assets
git commit -m "Embed Vive OpenXR 2.5.1 as local package; drop Vive GitHub dependency"
```

---

