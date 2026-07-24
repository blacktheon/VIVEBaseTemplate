### Task 4: Ship URP settings as the "VR Project Settings" sample

**Files:**
- Create: `Packages/com.immrsiv.vive-vrbase/Samples~/VR Project Settings/Settings/` containing copies (with `.meta`) of `Assets/Settings/`: `PC_RPAsset.asset`, `PC_Renderer.asset`, `Mobile_RPAsset.asset`, `Mobile_Renderer.asset`, `DefaultVolumeProfile.asset`

**Interfaces:**
- Consumes: package.json `samples` entry from Task 2.
- Produces: importable sample "VR Project Settings"; imported asset GUIDs `4b83569d67af61e458304325a23e5dfd` (PC_RPAsset) and `5e6cbd92db86f4b18aec3ed561671858` (Mobile_RPAsset) that Task 9's URP check resolves.

- [ ] **Step 1: Copy the settings assets into Samples~**

```powershell
$dest = "Packages\com.immrsiv.vive-vrbase\Samples~\VR Project Settings\Settings"
New-Item -ItemType Directory -Force $dest | Out-Null
foreach ($f in 'PC_RPAsset','PC_Renderer','Mobile_RPAsset','Mobile_Renderer','DefaultVolumeProfile') {
  Copy-Item "Assets\Settings\$f.asset" $dest
  Copy-Item "Assets\Settings\$f.asset.meta" $dest
}
```
This is a copy, not a move — the originals stay for this project; the copies live in a `~` folder Unity never imports, so there is no duplicate-GUID conflict.
(Do NOT copy `UniversalRenderPipelineGlobalSettings.asset` — Unity auto-creates that per project — nor `SampleSceneProfile.asset`, which belongs to this project's scene.)

- [ ] **Step 2: Verify Unity ignores the hidden folder and the sample is listed**

Run: `& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -projectPath . -logFile Logs\task4.log; $LASTEXITCODE`
Expected: exit 0 and no new `.meta` files created inside `Samples~` parents (`git status` shows only the 10 files you added).

- [ ] **Step 3: Commit**

```powershell
git add "Packages/com.immrsiv.vive-vrbase/Samples~"
git commit -m "Ship URP VR settings as importable package sample"
```

---

