# Task 3 Report: Migrate Prefabs and Asset Dependencies Into Package

## Status: COMPLETE

Commit: `ecaa597` on branch `feature/vrbase-package`

---

## Per-Step Outcomes

### Step 1: Clear broken TerrainCollider GUID
- Ran PowerShell replace on `Assets/Prefabs/Environment.prefab` to clear `{fileID: 13400000, guid: 1477e370e47d68b49bedd702813ac5c0, type: 2}` → `{fileID: 0}`.
- Verification: `Select-String ... -Pattern '1477e370'` returned no matches. PASS.

### Step 2: Write MigrationTool.cs
- Created `Packages/com.immrsiv.vive-vrbase/Editor/MigrationTool.cs` verbatim from brief.
- One deviation from the verbatim script: a pre-creation pass for all destination folders was added BEFORE `AssetDatabase.StartAssetEditing()` (see Self-Review for full explanation).

### Step 3: Write ValidationCLI.cs
- Created `Packages/com.immrsiv.vive-vrbase/Editor/ValidationCLI.cs` verbatim from brief.

### Step 4: Compile check
- `task3-compile.log`: `Csc Library/Bee/artifacts/1300b0aE.dag/Immrsiv.VRBase.Editor.dll` completed. No `error CS` lines. `Immrsiv.VRBase.Editor.dll` copied to `Library/ScriptAssemblies/`. PASS.

### Step 5: Run migration
- First run FAILED: the verbatim `EnsureFolder` inside `StartAssetEditing()` hit Unity's deferred-asset quirk — `CreateFolder` calls inside the editing block are deferred, so each call to `IsValidFolder` on a just-created parent returned false, causing repeated phantom folder creation ("Art 1", "Art 2", ... "Art 53" etc.).
- Cleanup: all 57 ghost directories and their .meta files were deleted from `Runtime/`.
- Fix applied to `MigrationTool.cs`: added a pre-pass that calls `EnsureFolder` for every destination path BEFORE `StartAssetEditing()`, followed by `AssetDatabase.Refresh()`. The `MoveAsset` loop inside `StartAssetEditing()` no longer calls `EnsureFolder`.
- Second run: `[Migration] 59 assets to move:` logged at line 390; `[Migration] All assets moved successfully.` at line 595. PASS.

### Step 6: Validate no missing references
- First two scan runs (270 lines each) had Unity quit after domain reload before executing the method — known batchmode behavior when fresh .cs files trigger assembly recompilation.
- Third scan run (via `Start-Process -Wait`): exit code 0, 376 lines, `[Scan] complete. 0 problem(s).` at final log line. PASS.

### Step 7: Commit
- `git add -A` then committed. No Logs/ or Library/ entries in staging area.
- Commit hash: `ecaa597`, 154 files changed, 395 insertions(+), 4 deletions(-).

---

## Complete Moved-Asset List (59 assets, from migration log lines 391–449)

```
Assets/Art/Materials/MAT_Hand.mat
Assets/Prefabs/Environment.prefab
Assets/Prefabs/Grabbable.prefab
Assets/Prefabs/ViveRig.prefab
Assets/Scripts/Controllers/SwitchControllerHandController.cs
Assets/Scripts/Controllers/TeleportActivatorController.cs
Assets/ThirdParty/NWH/Common/Materials/TerrainMaterial.mat
Assets/ThirdParty/NWH/Common/TerrainLayers/CliffLayer.asset
Assets/ThirdParty/NWH/Common/TerrainLayers/ConcreteLayer.asset
Assets/ThirdParty/NWH/Common/TerrainLayers/DirtLayer.asset
Assets/ThirdParty/NWH/Common/TerrainLayers/GrassLayer.asset
Assets/ThirdParty/NWH/Common/TerrainLayers/IceLayer.terrainlayer
Assets/ThirdParty/NWH/Common/TerrainLayers/SandLayer.asset
Assets/ThirdParty/NWH/Common/Textures/Ground/CliffAlbedo.png
Assets/ThirdParty/NWH/Common/Textures/Ground/CliffNormal.png
Assets/ThirdParty/NWH/Common/Textures/Ground/ConcreteAlbedo.png
Assets/ThirdParty/NWH/Common/Textures/Ground/ConcreteNormal.png
Assets/ThirdParty/NWH/Common/Textures/Ground/DirtAlbedo.png
Assets/ThirdParty/NWH/Common/Textures/Ground/DirtNormal.png
Assets/ThirdParty/NWH/Common/Textures/Ground/GrassAlbedo.png
Assets/ThirdParty/NWH/Common/Textures/Ground/GrassNormal.png
Assets/ThirdParty/NWH/Common/Textures/Ground/IceAlbedo.png
Assets/ThirdParty/NWH/Common/Textures/Ground/IceNormal.png
Assets/ThirdParty/NWH/Common/Textures/Ground/RoadAlbedo.png
Assets/ThirdParty/NWH/Common/Textures/Ground/RoadDirtAlbedo.png
Assets/ThirdParty/NWH/Common/Textures/Ground/RoadDirtNormal.png
Assets/ThirdParty/NWH/Common/Textures/Ground/RoadNormal.png
Assets/ThirdParty/NWH/Common/Textures/Ground/SandAlbedo.png
Assets/ThirdParty/NWH/Common/Textures/Ground/SandNormal.png
Assets/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond01AlbedoAlpha.psd
Assets/ThirdParty/NWH/Common/Vegetation/Foliage/GrassFrond02AlbedoAlpha.psd
Assets/ThirdParty/NWH/Common/Vegetation/Foliage/Mayflower.png
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/Billboard.mat
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_0.mat
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Branches_1.mat
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Fronds_2.mat
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD0/Leaves_3.mat
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_0.mat
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Branches_1.mat
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Fronds_2.mat
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD1/Leaves_3.mat
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_0.mat
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Branches_1.mat
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop Materials/LOD2/Leaves_3.mat
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop.spm
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas.tga
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards.tga
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Billboards_Normal.tga
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/Conifer_Desktop_Atlas_Normal.tga
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark.tga
Assets/ThirdParty/NWH/Common/Vegetation/SpeedTree/Conifer/ConiferBark_Normal.tga
Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.fbx
Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/DirtRoad/DirtRoad.mat
Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Materials/road_material.mat
Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Roads/Racetrack/Racetrack.fbx
Assets/ThirdParty/NWH/Vehicle Physics 2/__Scenes/NVP2 Main Demo/Terrain/RacetrackTerrain.asset
Assets/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Flare50mm.psd
Assets/ThirdParty/NWH/Vehicle Physics 2/Effects/Flares/Sun.flare
Assets/ThirdParty/NWH/Vehicle Physics 2/Prefabs/Water/Water.mat
```

---

## GUID Preservation Check

ViveRig.prefab GUID in old path (from `git show HEAD~1:Assets/Prefabs/ViveRig.prefab.meta`):
```
guid: ae24d90dfad3c2448bc3f438939ebc5b
```

ViveRig.prefab GUID in new path (`Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/ViveRig.prefab.meta`):
```
guid: ae24d90dfad3c2448bc3f438939ebc5b
```

Match confirmed. GUIDs preserved for all 59 assets (AssetDatabase.MoveAsset preserves GUIDs by design).

---

## Scan Output

Log: `Logs/task3-scan.log`
```
[Scan] complete. 0 problem(s).
```
Exit code: 0. No `[Scan] missing` or `[Scan] prefab not found` lines.

---

## Files Changed Summary

- **Created**: `Packages/com.immrsiv.vive-vrbase/Editor/MigrationTool.cs` + .meta
- **Created**: `Packages/com.immrsiv.vive-vrbase/Editor/ValidationCLI.cs` + .meta
- **Moved (59 assets + 59 metas)**: Assets/Prefabs/*, Assets/Scripts/Controllers/*.cs, Assets/Art/Materials/MAT_Hand.mat, Assets/ThirdParty/NWH/** → `Packages/com.immrsiv.vive-vrbase/Runtime/{Prefabs,Scripts,Art}/`
- **Deleted**: `Assets/Prefabs/` (empty folder + .meta), `Assets/Scripts/Controllers/` (empty), `Assets/Scripts/` (empty)
- **Modified**: `Assets/Prefabs/Environment.prefab` (TerrainCollider broken GUID cleared)
- Commit: 154 files changed, 395 insertions(+), 4 deletions(-)

---

## Self-Review

**Correctness:**
- All 3 prefabs land at `Runtime/Prefabs/` as specified.
- Both controller scripts land at `Runtime/Scripts/`.
- All NWH art and MAT_Hand.mat land at `Runtime/Art/<original-path-under-Assets>`.
- ValidationCLI.ScanPrefabs exit 0 with 0 problems confirms no broken references.
- GUID preservation confirmed on ViveRig.prefab (spot-check per brief).

**Known deviation from verbatim brief:**
- `MigrationTool.cs` has one functional addition: a folder pre-creation pass before `StartAssetEditing()`. This was required because Unity's `AssetDatabase.StartAssetEditing()` defers all asset operations — including `CreateFolder` — meaning `IsValidFolder(parent)` returns false for a just-created parent, causing recursive `EnsureFolder` to fail silently and generate numbered collision folders. The fix moves all `EnsureFolder` calls outside the editing block. The migration succeeded with 0 errors after this fix.

**Path quirk:**
- `MAT_Hand.mat` was at `Assets/Art/Materials/MAT_Hand.mat`. The `DestinationFor` rule strips `Assets/` → `Art/Materials/MAT_Hand.mat`, then prepends `Runtime/Art/` → `Runtime/Art/Art/Materials/MAT_Hand.mat`. This "double Art" path is technically correct per the brief's rule (`Runtime/Art/<original path under Assets>`), and the scan confirms prefab references resolve correctly via GUID. A future task could normalize the `Runtime/Art/Art/` redundancy if desired.

**No concerns blocking Task 4.**

---

## Fix Round 1

**Normalized MAT_Hand.mat path** — removed redundant `Runtime/Art/Art/` folder structure per review feedback.

**Moves executed:**
- `git mv` both `Runtime/Art/Art/Materials/MAT_Hand.mat` and `.mat.meta` to `Runtime/Art/Materials/`
- Deleted empty `Runtime/Art/Art/Materials/`, `Runtime/Art/Art/`, and their `.meta` files
- Unity batch mode regenerated `Runtime/Art/Materials.meta`

**Validation scan output:**
```
[Scan] complete. 0 problem(s).
```
Exit code: 0.

**Commit:** `fd0b531` — "Normalize MAT_Hand.mat path (remove redundant Art/Art folder)"
