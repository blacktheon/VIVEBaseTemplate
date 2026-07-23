# Immrsiv Vive VR Base Package Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Turn this VR template project into a distributable UPM package (`com.immrsiv.vive-vrbase`) plus an embedded local copy of Vive OpenXR 2.5.1, with a setup window that configures a teammate's project.

**Architecture:** Two embedded packages under `Packages/`. The template package carries the three prefabs (with their non-sample asset dependencies moved in), declares Unity XR packages as UPM dependencies, ships URP settings as a `Samples~` sample, and provides an editor setup window whose checks mirror this project's settings. Asset moves preserve GUIDs, so this project keeps working and is the ground truth: **every check must pass in this project**.

**Tech Stack:** Unity 6000.3.19f1, URP 17.3.0, XR Management 4.5.4, XRI 3.3.2, XR Hands 1.7.3, OpenXR 1.16.1, Vive OpenXR 2.5.1.

## Global Constraints

- Package name `com.immrsiv.vive-vrbase`, display name "Immrsiv Vive VR Base", asmdefs `Immrsiv.VRBase` / `Immrsiv.VRBase.Editor`, menu **Immrsiv → VR Base Setup**.
- package.json dependencies exactly: `com.unity.xr.management` 4.5.4, `com.unity.xr.interaction.toolkit` 3.3.2, `com.unity.xr.hands` 1.7.3, `com.unity.xr.openxr` 1.16.1, `com.unity.inputsystem` 1.19.0, `com.unity.render-pipelines.universal` 17.3.0.
- Vive OpenXR is NEVER downloaded from Vive's GitHub; it is the frozen copy in `Packages/com.htc.upm.vive.openxr`. No repo URL is hardcoded anywhere — the installer derives it from the manifest entry of `com.immrsiv.vive-vrbase` itself.
- Required samples: XRI "Starter Assets" + "Hands Interaction Demo"; XR Hands "HandVisualizer"; Vive "VIVE OpenXR Samples" + "VIVE OpenXR Toolkits" (displayNames verified against each package.json).
- Assets are MOVED (file+meta together, or `AssetDatabase.MoveAsset`) so GUIDs are preserved; never copy an asset to a second imported location (duplicate GUIDs). `Samples~` folders are exempt (Unity ignores `~` folders).
- Expected settings (captured from this project and confirmed by the user as their full change list vs a default URP project): Linear color space; `activeInputHandler` = 1 (Input System); company name `Immrsiv` (product name stays per-project); default orientation Landscape Left (`defaultScreenOrientation: 3`); `overrideDefaultApplicationIdentifier` = 0 (unchecked); Android minSdk 29, ARM64 (`AndroidTargetArchitectures: 2`), IL2CPP, graphics API OpenGLES3 only (Vulkan removed, non-automatic), texture compression ASTC (`m_BuildTargetDefaultTextureCompressionFormat` Android = 3); OpenXR loader on Standalone + Android; OpenXR render mode Single Pass Instanced / Multi-view (`m_renderMode: 1`) on both platforms; enabled OpenXR features by class name — Android: `ViveHandTracking`, `HandInteractionProfile`, `VIVEFocus3Feature`, `VIVEFocus3Profile`; Standalone: `ViveHandTracking`, `HandInteractionProfile`, `VIVEFocus3Profile`, `VIVECosmosProfile`; XR Project Validation issues fixed (the user ran "Fix All" — its persistent effects, IL2CPP/ARM64 among them, are individually checked; a dedicated advisory check re-runs auto-fixes for teammates).
- Mobile_RPAsset ships with the user's tweaks baked in (MSAA 4x, HDR off — verified `m_MSAA: 4`, `m_SupportsHDR: 0`); PC_RPAsset is HDR on / MSAA off. No separate check needed — the sample delivers the assets verbatim.
- Unity editor binary: `C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe`. Batch commands require the Unity editor to be CLOSED for this project first (check: `Temp\UnityLockfile` absent). All commands below run from the project root `C:\Work\Unity\DSTA\VRBaseTemplate`.
- After every batch run, check `$LASTEXITCODE` and read the tail of the specified `-logFile`.
- No unit-test framework applies to Unity editor tooling here; each task's "test" is a scripted batch-mode verification with expected output. Do not skip them.

---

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

### Task 2: Scaffold com.immrsiv.vive-vrbase

**Files:**
- Create: `Packages/com.immrsiv.vive-vrbase/package.json`
- Create: `Packages/com.immrsiv.vive-vrbase/Runtime/Immrsiv.VRBase.asmdef`
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Immrsiv.VRBase.Editor.asmdef`

**Interfaces:**
- Consumes: nothing.
- Produces: assemblies `Immrsiv.VRBase` (runtime) and `Immrsiv.VRBase.Editor` (editor-only) that later tasks put code into; the package.json `samples` entry "VR Project Settings" that Task 4 fills and Task 9 imports.

- [ ] **Step 1: Write package.json**

`Packages/com.immrsiv.vive-vrbase/package.json`:
```json
{
  "name": "com.immrsiv.vive-vrbase",
  "version": "1.0.0",
  "displayName": "Immrsiv Vive VR Base",
  "description": "Internal VR base template: XR package prerequisites, ready-made VR prefabs (Environment, Grabbable, ViveRig) and a project setup window for Vive OpenXR development.",
  "unity": "6000.3",
  "dependencies": {
    "com.unity.xr.management": "4.5.4",
    "com.unity.xr.interaction.toolkit": "3.3.2",
    "com.unity.xr.hands": "1.7.3",
    "com.unity.xr.openxr": "1.16.1",
    "com.unity.inputsystem": "1.19.0",
    "com.unity.render-pipelines.universal": "17.3.0"
  },
  "samples": [
    {
      "displayName": "VR Project Settings",
      "description": "URP pipeline assets, renderers and volume profile preconfigured for VR (PC + Mobile).",
      "path": "Samples~/VR Project Settings"
    }
  ]
}
```

- [ ] **Step 2: Write the runtime asmdef**

`Packages/com.immrsiv.vive-vrbase/Runtime/Immrsiv.VRBase.asmdef`:
```json
{
  "name": "Immrsiv.VRBase",
  "rootNamespace": "Immrsiv.VRBase",
  "references": [
    "Unity.XR.Interaction.Toolkit",
    "Unity.InputSystem"
  ],
  "autoReferenced": true
}
```
(References cover the two migrated scripts: `TeleportActivatorController` uses `UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor`; both use `UnityEngine.InputSystem`.)

- [ ] **Step 3: Write the editor asmdef**

`Packages/com.immrsiv.vive-vrbase/Editor/Immrsiv.VRBase.Editor.asmdef`:
```json
{
  "name": "Immrsiv.VRBase.Editor",
  "rootNamespace": "Immrsiv.VRBase.Editor",
  "references": [
    "Unity.XR.Management",
    "Unity.XR.Management.Editor",
    "Unity.XR.OpenXR",
    "Unity.XR.OpenXR.Editor",
    "Unity.XR.CoreUtils",
    "Unity.XR.CoreUtils.Editor",
    "Unity.RenderPipelines.Core.Runtime",
    "Unity.RenderPipelines.Universal.Runtime"
  ],
  "includePlatforms": ["Editor"],
  "autoReferenced": true
}
```

- [ ] **Step 4: Verify Unity imports the package and compiles**

Run: `& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -projectPath . -logFile Logs\task2.log; $LASTEXITCODE`
Expected: exit 0, and `Select-String Logs\task2.log -Pattern 'error CS|Compilation failed'` finds nothing. `packages-lock.json` now lists `com.immrsiv.vive-vrbase` with `"source": "embedded"`.

- [ ] **Step 5: Commit**

```powershell
git add Packages/com.immrsiv.vive-vrbase Packages/packages-lock.json
git commit -m "Scaffold com.immrsiv.vive-vrbase package with XR dependencies"
```

---

### Task 3: Migrate prefabs and their asset dependencies into the package

**Files:**
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/MigrationTool.cs`
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/ValidationCLI.cs`
- Modify: `Assets/Prefabs/Environment.prefab` (clear one broken reference, then move)
- Move (via tool): `Assets/Prefabs/*.prefab` → `Runtime/Prefabs/`; dependency `.cs` files → `Runtime/Scripts/`; all other Assets-side dependencies (NWH art, MAT_Hand.mat, textures, shaders…) → `Runtime/Art/<original path under Assets>`

**Interfaces:**
- Consumes: the embedded packages from Tasks 1–2.
- Produces: prefabs at `Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/{Environment,Grabbable,ViveRig}.prefab` (same GUIDs as before); `Immrsiv.VRBase.Editor.ValidationCLI.ScanPrefabs` batch entry point reused by Tasks 10–11.

- [ ] **Step 1: Clear the known-broken TerrainCollider material reference**

Environment.prefab has a `TerrainCollider.m_Material` pointing at deleted GUID `1477e370e47d68b49bedd702813ac5c0` (an NWH physic material that no longer exists). Clear it:
```powershell
(Get-Content Assets\Prefabs\Environment.prefab -Raw) -replace '\{fileID: 13400000, guid: 1477e370e47d68b49bedd702813ac5c0, type: 2\}', '{fileID: 0}' | Set-Content Assets\Prefabs\Environment.prefab -NoNewline
```
Verify: `Select-String Assets\Prefabs\Environment.prefab -Pattern '1477e370'` finds nothing.

- [ ] **Step 2: Write the migration tool**

`Packages/com.immrsiv.vive-vrbase/Editor/MigrationTool.cs`:
```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>One-shot tool that moves the template prefabs and every
    /// Assets-side dependency into this package, preserving GUIDs.</summary>
    public static class MigrationTool
    {
        const string PackageRoot = "Packages/com.immrsiv.vive-vrbase";
        static readonly string[] RootPrefabs =
        {
            "Assets/Prefabs/Environment.prefab",
            "Assets/Prefabs/Grabbable.prefab",
            "Assets/Prefabs/ViveRig.prefab",
        };

        [MenuItem("Immrsiv/Dev/Migrate Template Assets Into Package")]
        public static void Run()
        {
            var deps = AssetDatabase.GetDependencies(RootPrefabs, true)
                .Where(p => p.StartsWith("Assets/", StringComparison.Ordinal))
                .Where(p => !p.StartsWith("Assets/Samples/", StringComparison.Ordinal))
                .Distinct()
                .OrderBy(p => p)
                .ToList();

            Debug.Log($"[Migration] {deps.Count} assets to move:\n" + string.Join("\n", deps));

            var errors = new List<string>();
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var src in deps)
                {
                    var dest = DestinationFor(src);
                    EnsureFolder(Path.GetDirectoryName(dest).Replace('\\', '/'));
                    var error = AssetDatabase.MoveAsset(src, dest);
                    if (!string.IsNullOrEmpty(error))
                        errors.Add($"{src} -> {dest}: {error}");
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            if (errors.Count > 0)
            {
                Debug.LogError("[Migration] FAILED moves:\n" + string.Join("\n", errors));
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
            else
            {
                Debug.Log("[Migration] All assets moved successfully.");
                if (Application.isBatchMode) EditorApplication.Exit(0);
            }
        }

        static string DestinationFor(string assetPath)
        {
            var fileName = Path.GetFileName(assetPath);
            if (RootPrefabs.Contains(assetPath))
                return $"{PackageRoot}/Runtime/Prefabs/{fileName}";
            if (assetPath.EndsWith(".cs", StringComparison.Ordinal))
                return $"{PackageRoot}/Runtime/Scripts/{fileName}";
            var rel = assetPath.Substring("Assets/".Length);
            return $"{PackageRoot}/Runtime/Art/{rel}";
        }

        static void EnsureFolder(string folder)
        {
            // AssetDatabase.CreateFolder works inside embedded packages; walk down the path.
            if (AssetDatabase.IsValidFolder(folder)) return;
            var parent = Path.GetDirectoryName(folder).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }
    }
}
```

- [ ] **Step 3: Write the prefab validation CLI**

`Packages/com.immrsiv.vive-vrbase/Editor/ValidationCLI.cs`:
```csharp
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>Batch-mode validation: fails (exit 1) if any template prefab
    /// has a missing script or a dangling object reference.</summary>
    public static class ValidationCLI
    {
        static readonly string[] Prefabs =
        {
            "Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Environment.prefab",
            "Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/Grabbable.prefab",
            "Packages/com.immrsiv.vive-vrbase/Runtime/Prefabs/ViveRig.prefab",
        };

        [MenuItem("Immrsiv/Dev/Scan Template Prefabs For Missing References")]
        public static void ScanPrefabs()
        {
            int problems = 0;
            foreach (var path in Prefabs)
            {
                var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (root == null) { Debug.LogError($"[Scan] prefab not found: {path}"); problems++; continue; }

                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                {
                    var go = t.gameObject;
                    foreach (var c in go.GetComponents<Component>())
                    {
                        if (c == null)
                        {
                            Debug.LogError($"[Scan] missing script on '{GetPath(t)}' in {path}");
                            problems++;
                            continue;
                        }
                        var so = new SerializedObject(c);
                        var prop = so.GetIterator();
                        while (prop.NextVisible(true))
                        {
                            if (prop.propertyType != SerializedPropertyType.ObjectReference) continue;
                            if (prop.objectReferenceValue == null &&
                                prop.objectReferenceInstanceIDValue != 0)
                            {
                                Debug.LogError($"[Scan] missing ref '{prop.propertyPath}' on {c.GetType().Name} at '{GetPath(t)}' in {path}");
                                problems++;
                            }
                        }
                    }
                }
            }
            Debug.Log($"[Scan] complete. {problems} problem(s).");
            if (Application.isBatchMode) EditorApplication.Exit(problems == 0 ? 0 : 1);
        }

        static string GetPath(Transform t) =>
            t.parent == null ? t.name : GetPath(t.parent) + "/" + t.name;
    }
}
```

- [ ] **Step 4: Compile-check the two new scripts**

Run: `& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -projectPath . -logFile Logs\task3-compile.log; $LASTEXITCODE`
Expected: exit 0, no `error CS` in log.

- [ ] **Step 5: Run the migration**

Run: `& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -projectPath . -executeMethod Immrsiv.VRBase.Editor.MigrationTool.Run -logFile Logs\task3-migrate.log; $LASTEXITCODE`
Expected: exit 0. Read the `[Migration]` lines in the log; the moved set should include the 3 prefabs, 2 controller scripts, `MAT_Hand.mat`, and the NWH files (Racetrack.fbx, RacetrackTerrain.asset, DirtRoad, Water.mat, TerrainMaterial.mat, Sun.flare, plus their textures/shaders pulled in by the closure). Spot-check GUID preservation: `Select-String "Packages\com.immrsiv.vive-vrbase\Runtime\Prefabs\ViveRig.prefab.meta" -Pattern 'guid'` must show the same GUID as git shows for the old path (`git show HEAD:Assets/Prefabs/ViveRig.prefab.meta`).

- [ ] **Step 6: Validate no missing references**

Run: `& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -projectPath . -executeMethod Immrsiv.VRBase.Editor.ValidationCLI.ScanPrefabs -logFile Logs\task3-scan.log; $LASTEXITCODE`
Expected: exit 0, log contains `[Scan] complete. 0 problem(s).` If problems are reported, investigate each (typical cause: a dependency that lives under `Assets/Samples/` on a path the closure filter excluded correctly — those must be resolved by sample import, not by moving; a genuinely missing asset means the filter excluded too much).

- [ ] **Step 7: Commit**

```powershell
git add -A
git commit -m "Move template prefabs and asset dependencies into com.immrsiv.vive-vrbase"
```

---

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

### Task 5: Setup window framework

**Files:**
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCheck.cs`
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/VRBaseSetupWindow.cs`
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCLI.cs`

**Interfaces:**
- Consumes: nothing yet (check list is filled by Tasks 6–9).
- Produces: `abstract class SetupCheck { string Label; virtual bool IsAdvisory => false; abstract bool Evaluate(out string details); abstract void Fix(); }`; static `SetupCheckRegistry.CreateAll()` returning `List<SetupCheck>` that later tasks append constructors to; batch entries `Immrsiv.VRBase.Editor.SetupCLI.RunChecks` and `SetupCLI.FixAll`.

- [ ] **Step 1: Write the check base + registry**

`Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCheck.cs`:
```csharp
using System.Collections.Generic;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>A single project-configuration requirement with a one-click fix.</summary>
    public abstract class SetupCheck
    {
        public abstract string Label { get; }
        /// <summary>Advisory checks (e.g. active build target) report but never fail CI/Fix All.</summary>
        public virtual bool IsAdvisory => false;
        /// <summary>Returns true when the project already satisfies the requirement.
        /// details always describes current vs expected state.</summary>
        public abstract bool Evaluate(out string details);
        public abstract void Fix();
    }

    public static class SetupCheckRegistry
    {
        public static List<SetupCheck> CreateAll() => new List<SetupCheck>
        {
            // Populated by Tasks 6-9, in fix order:
            // new ViveDependencyCheck(),
            // new SamplesImportedCheck(),
            // new ColorSpaceCheck(),
            // new InputHandlerCheck(),
            // new AndroidPlayerCheck(),
            // new XRLoaderCheck(),
            // new OpenXRFeaturesCheck(),
            // new URPSettingsCheck(),
            // new BuildTargetCheck(),
        };
    }
}
```

- [ ] **Step 2: Write the window**

`Packages/com.immrsiv.vive-vrbase/Editor/Setup/VRBaseSetupWindow.cs`:
```csharp
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Immrsiv.VRBase.Editor
{
    public class VRBaseSetupWindow : EditorWindow
    {
        List<SetupCheck> _checks;
        Vector2 _scroll;

        [MenuItem("Immrsiv/VR Base Setup")]
        public static void Open() => GetWindow<VRBaseSetupWindow>("VR Base Setup");

        void OnEnable() => _checks = SetupCheckRegistry.CreateAll();
        void OnFocus() => Repaint();

        void OnGUI()
        {
            EditorGUILayout.HelpBox(
                "Immrsiv Vive VR Base — project requirements. Nothing changes without a click.",
                MessageType.Info);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            int failing = 0;
            foreach (var check in _checks)
            {
                bool ok;
                string details;
                try { ok = check.Evaluate(out details); }
                catch (System.Exception e) { ok = false; details = e.Message; }
                if (!ok && !check.IsAdvisory) failing++;

                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                var icon = ok ? "TestPassed" : check.IsAdvisory ? "console.warnicon" : "TestFailed";
                GUILayout.Label(EditorGUIUtility.IconContent(icon), GUILayout.Width(20));
                EditorGUILayout.BeginVertical();
                GUILayout.Label(check.Label, EditorStyles.boldLabel);
                GUILayout.Label(details, EditorStyles.wordWrappedMiniLabel);
                EditorGUILayout.EndVertical();
                using (new EditorGUI.DisabledScope(ok))
                {
                    if (GUILayout.Button("Fix", GUILayout.Width(60)))
                        RunFix(check);
                }
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.EndScrollView();

            using (new EditorGUI.DisabledScope(failing == 0))
            {
                if (GUILayout.Button("Fix All", GUILayout.Height(28)))
                {
                    foreach (var check in _checks)
                        if (!check.IsAdvisory && !SafeEvaluate(check))
                            RunFix(check);
                }
            }
            if (failing == 0)
                EditorGUILayout.HelpBox("All required checks pass. You are ready to build VR.", MessageType.Info);
        }

        static bool SafeEvaluate(SetupCheck c)
        {
            try { return c.Evaluate(out _); } catch { return false; }
        }

        static void RunFix(SetupCheck check)
        {
            try { check.Fix(); }
            catch (System.Exception e)
            {
                Debug.LogError($"[VR Base Setup] Fix failed for '{check.Label}': {e}");
            }
        }
    }

    /// <summary>Opens the setup window once per project after the package lands.</summary>
    [InitializeOnLoad]
    static class SetupWindowAutoOpen
    {
        const string Key = "Immrsiv.VRBase.SetupShown";
        static SetupWindowAutoOpen()
        {
            if (Application.isBatchMode) return;
            EditorApplication.delayCall += () =>
            {
                var projectKey = Key + "." + Application.dataPath.GetHashCode();
                if (EditorPrefs.GetBool(projectKey, false)) return;
                EditorPrefs.SetBool(projectKey, true);
                VRBaseSetupWindow.Open();
            };
        }
    }
}
```

- [ ] **Step 3: Write the batch CLI**

`Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCLI.cs`:
```csharp
using UnityEditor;
using UnityEngine;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>Batch entries: RunChecks exits 1 if any non-advisory check fails;
    /// FixAll fixes every failing non-advisory check then exits 0.</summary>
    public static class SetupCLI
    {
        public static void RunChecks()
        {
            int failures = 0;
            foreach (var check in SetupCheckRegistry.CreateAll())
            {
                bool ok;
                string details;
                try { ok = check.Evaluate(out details); }
                catch (System.Exception e) { ok = false; details = e.Message; }
                var tag = ok ? "PASS" : check.IsAdvisory ? "WARN" : "FAIL";
                Debug.Log($"[SetupCheck] {tag} | {check.Label} | {details}");
                if (!ok && !check.IsAdvisory) failures++;
            }
            Debug.Log($"[SetupCheck] done, {failures} failure(s).");
            EditorApplication.Exit(failures == 0 ? 0 : 1);
        }

        public static void FixAll()
        {
            foreach (var check in SetupCheckRegistry.CreateAll())
            {
                bool ok;
                try { ok = check.Evaluate(out _); } catch { ok = false; }
                if (ok || check.IsAdvisory) continue;
                Debug.Log($"[SetupCheck] fixing: {check.Label}");
                try { check.Fix(); }
                catch (System.Exception e) { Debug.LogError($"[SetupCheck] fix failed: {check.Label}: {e}"); }
            }
            AssetDatabase.SaveAssets();
            EditorApplication.Exit(0);
        }
    }
}
```

- [ ] **Step 4: Compile-check**

Run: `& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -projectPath . -logFile Logs\task5.log; $LASTEXITCODE`
Expected: exit 0, no `error CS`.

- [ ] **Step 5: Commit**

```powershell
git add Packages/com.immrsiv.vive-vrbase/Editor
git commit -m "Add VR Base setup window framework with batch CLI"
```

---

### Task 6: Player-settings checks (color space, input handler, Android)

**Files:**
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ColorSpaceCheck.cs`
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/InputHandlerCheck.cs`
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/AndroidPlayerCheck.cs`
- Modify: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/SetupCheck.cs` (uncomment registry entries)

**Interfaces:**
- Consumes: `SetupCheck` base from Task 5.
- Produces: `ColorSpaceCheck`, `InputHandlerCheck`, `AndroidPlayerCheck` classes registered in `SetupCheckRegistry.CreateAll()`.

- [ ] **Step 1: Write ColorSpaceCheck**

`.../Checks/ColorSpaceCheck.cs`:
```csharp
using UnityEditor;
using UnityEngine;

namespace Immrsiv.VRBase.Editor
{
    public class ColorSpaceCheck : SetupCheck
    {
        public override string Label => "Color space: Linear";

        public override bool Evaluate(out string details)
        {
            details = $"Current: {PlayerSettings.colorSpace}, expected: Linear";
            return PlayerSettings.colorSpace == ColorSpace.Linear;
        }

        public override void Fix() => PlayerSettings.colorSpace = ColorSpace.Linear;
    }
}
```

- [ ] **Step 2: Write InputHandlerCheck**

`.../Checks/InputHandlerCheck.cs`:
```csharp
using System.Linq;
using UnityEditor;

namespace Immrsiv.VRBase.Editor
{
    public class InputHandlerCheck : SetupCheck
    {
        public override string Label => "Active input handling: Input System Package (new)";

        // 0 = Input Manager (old), 1 = Input System (new), 2 = Both
        static SerializedProperty GetProp(out SerializedObject so)
        {
            var asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").First();
            so = new SerializedObject(asset);
            return so.FindProperty("activeInputHandler");
        }

        public override bool Evaluate(out string details)
        {
            var prop = GetProp(out _);
            details = $"Current: {prop.intValue} (0=old, 1=new, 2=both), expected: 1. Changing this requires an editor restart.";
            return prop.intValue == 1;
        }

        public override void Fix()
        {
            var prop = GetProp(out var so);
            prop.intValue = 1;
            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }
    }
}
```

- [ ] **Step 3: Write AndroidPlayerCheck**

`.../Checks/AndroidPlayerCheck.cs`:
```csharp
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;

namespace Immrsiv.VRBase.Editor
{
    public class AndroidPlayerCheck : SetupCheck
    {
        public override string Label =>
            "Android player: minSdk 29, ARM64, IL2CPP, GLES3 (no Vulkan), ASTC, Landscape Left";

        static SerializedProperty OverrideAppIdProp(out SerializedObject so)
        {
            var asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").First();
            so = new SerializedObject(asset);
            return so.FindProperty("overrideDefaultApplicationIdentifier");
        }

        public override bool Evaluate(out string details)
        {
            var issues = new List<string>();
            if ((int)PlayerSettings.Android.minSdkVersion < 29)
                issues.Add($"minSdk {(int)PlayerSettings.Android.minSdkVersion} (want 29)");
            if (PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
                issues.Add($"architectures {PlayerSettings.Android.targetArchitectures} (want ARM64)");
            if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP)
                issues.Add("scripting backend not IL2CPP");
            var apis = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android);
            if (PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.Android) ||
                apis.Length != 1 || apis[0] != GraphicsDeviceType.OpenGLES3)
                issues.Add("graphics APIs not exactly [OpenGLES3] (remove Vulkan)");
            if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.LandscapeLeft)
                issues.Add($"orientation {PlayerSettings.defaultInterfaceOrientation} (want LandscapeLeft)");
            if (OverrideAppIdProp(out _).boolValue)
                issues.Add("'Override default package name' is checked (want unchecked)");
            var formats = PlayerSettings.Android.textureCompressionFormats;
            if (formats.Length != 1 || formats[0] != TextureCompressionFormat.ASTC)
                issues.Add("texture compression not exactly [ASTC]");

            details = issues.Count == 0 ? "All Android player settings match."
                                        : "Wrong: " + string.Join("; ", issues);
            return issues.Count == 0;
        }

        public override void Fix()
        {
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)29;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,
                new[] { GraphicsDeviceType.OpenGLES3 });
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            var prop = OverrideAppIdProp(out var so);
            prop.boolValue = false;
            so.ApplyModifiedProperties();
            PlayerSettings.Android.textureCompressionFormats =
                new[] { TextureCompressionFormat.ASTC };
            AssetDatabase.SaveAssets();
        }
    }
}
```
(`TextureCompressionFormat` is `UnityEditor.TextureCompressionFormat`; `PlayerSettings.Android.textureCompressionFormats` writes the versioned `m_BuildTargetDefaultTextureCompressionFormat` field — value 3 = ASTC, matching this project. If that property doesn't exist in 6000.3, fall back to a SerializedObject edit of the same field.)

- [ ] **Step 3b: Write CompanyNameCheck**

`.../Checks/CompanyNameCheck.cs`:
```csharp
using UnityEditor;

namespace Immrsiv.VRBase.Editor
{
    public class CompanyNameCheck : SetupCheck
    {
        public override string Label => "Company name: Immrsiv";

        public override bool Evaluate(out string details)
        {
            details = $"Current: '{PlayerSettings.companyName}', expected: 'Immrsiv'. " +
                      "(Product name is per-project and not enforced.)";
            return PlayerSettings.companyName == "Immrsiv";
        }

        public override void Fix() => PlayerSettings.companyName = "Immrsiv";
    }
}
```

- [ ] **Step 4: Register the four checks**

In `SetupCheck.cs` registry, replace the commented list with:
```csharp
        public static List<SetupCheck> CreateAll() => new List<SetupCheck>
        {
            new ColorSpaceCheck(),
            new InputHandlerCheck(),
            new CompanyNameCheck(),
            new AndroidPlayerCheck(),
        };
```
(Later tasks extend this list; final order is the one in Task 9 Step 4.)

- [ ] **Step 5: Verify all four PASS in this project**

Run: `& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -projectPath . -executeMethod Immrsiv.VRBase.Editor.SetupCLI.RunChecks -logFile Logs\task6.log; $LASTEXITCODE`
Expected: exit 0; log contains four `[SetupCheck] PASS` lines and `0 failure(s)`. This project is the ground truth — a FAIL here means the check reads the wrong thing (fix the check, not the project).

- [ ] **Step 6: Commit**

```powershell
git add Packages/com.immrsiv.vive-vrbase/Editor
git commit -m "Add color space, input handler, company name and Android player setup checks"
```

---

### Task 7: Vive package installer check + samples importer check

**Files:**
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/ViveDependencyCheck.cs`
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/SamplesImportedCheck.cs`
- Modify: `SetupCheck.cs` registry (add both at the FRONT of the list — they must fix first)

**Interfaces:**
- Consumes: embedded Vive package path convention from Task 1.
- Produces: `ViveDependencyCheck`, `SamplesImportedCheck` registered first.

- [ ] **Step 1: Write ViveDependencyCheck**

`.../Checks/ViveDependencyCheck.cs`:
```csharp
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.PackageManager;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>Ensures the internal Vive OpenXR 2.5.1 copy is installed.
    /// The install URL is derived from how com.immrsiv.vive-vrbase itself was
    /// added to the manifest, so no repo URL is hardcoded.</summary>
    public class ViveDependencyCheck : SetupCheck
    {
        const string VivePackage = "com.htc.upm.vive.openxr";
        const string SelfPackage = "com.immrsiv.vive-vrbase";
        const string ManifestPath = "Packages/manifest.json";

        public override string Label => "VIVE OpenXR Plugin 2.5.1 (internal copy)";

        public override bool Evaluate(out string details)
        {
            bool installed = Directory.Exists($"Packages/{VivePackage}") ||
                             AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(
                                 $"Packages/{VivePackage}/package.json") != null;
            details = installed
                ? "Installed."
                : "Not installed. Fix adds it from the same repository this package came from.";
            return installed;
        }

        public override void Fix()
        {
            var manifest = File.ReadAllText(ManifestPath);
            var selfEntry = Regex.Match(manifest,
                $"\"{Regex.Escape(SelfPackage)}\"\\s*:\\s*\"([^\"]+)\"");
            if (!selfEntry.Success)
                throw new System.InvalidOperationException(
                    $"{SelfPackage} not found in manifest.json — is it embedded? Then copy " +
                    $"the sibling {VivePackage} folder into Packages/ manually.");

            var source = selfEntry.Groups[1].Value;
            string viveSource;
            if (source.StartsWith("file:"))
            {
                // file:<path>/com.immrsiv.vive-vrbase -> sibling folder
                viveSource = Regex.Replace(source, $"{Regex.Escape(SelfPackage)}/?$", VivePackage);
            }
            else if (source.Contains("?path="))
            {
                // git URL: swap the path query, keep any #revision suffix
                viveSource = Regex.Replace(source,
                    @"(\?path=)[^#]+", $"$1/Packages/{VivePackage}");
            }
            else
                throw new System.InvalidOperationException(
                    $"Cannot derive Vive package location from '{source}'. Add " +
                    $"{VivePackage} to manifest.json manually (same repo, ?path=/Packages/{VivePackage}).");

            var insertion = $"\"{VivePackage}\": \"{viveSource}\",\n    \"{SelfPackage}\"";
            manifest = manifest.Replace($"\"{SelfPackage}\"", insertion);
            File.WriteAllText(ManifestPath, manifest);
            Client.Resolve();
        }
    }
}
```

- [ ] **Step 2: Write SamplesImportedCheck**

`.../Checks/SamplesImportedCheck.cs`:
```csharp
using System.Collections.Generic;
using System.Linq;
using UnityEditor.PackageManager.UI;

namespace Immrsiv.VRBase.Editor
{
    public class SamplesImportedCheck : SetupCheck
    {
        // package id -> required sample displayNames (verified against each package.json)
        static readonly (string package, string[] samples)[] Required =
        {
            ("com.unity.xr.interaction.toolkit", new[] { "Starter Assets", "Hands Interaction Demo" }),
            ("com.unity.xr.hands",               new[] { "HandVisualizer" }),
            ("com.htc.upm.vive.openxr",          new[] { "VIVE OpenXR Samples", "VIVE OpenXR Toolkits" }),
        };

        public override string Label => "Required package samples imported";

        static IEnumerable<Sample> Missing()
        {
            foreach (var (package, names) in Required)
            {
                var samples = Sample.FindByPackage(package, null).ToList();
                foreach (var name in names)
                {
                    var sample = samples.FirstOrDefault(s => s.displayName == name);
                    // Unknown sample (package missing) is reported by ViveDependencyCheck /
                    // package resolve, not here; skip nulls.
                    if (sample.displayName == name && !sample.isImported)
                        yield return sample;
                }
            }
        }

        public override bool Evaluate(out string details)
        {
            var missing = Missing().Select(s => s.displayName).ToList();
            details = missing.Count == 0
                ? "All 5 samples imported."
                : "Missing: " + string.Join(", ", missing);
            return missing.Count == 0;
        }

        public override void Fix()
        {
            foreach (var sample in Missing().ToList())
            {
                UnityEngine.Debug.Log($"[VR Base Setup] importing sample '{sample.displayName}'");
                sample.Import();
            }
        }
    }
}
```

- [ ] **Step 3: Register both checks first**

Registry order now:
```csharp
            new ViveDependencyCheck(),
            new SamplesImportedCheck(),
            new ColorSpaceCheck(),
            new InputHandlerCheck(),
            new AndroidPlayerCheck(),
```

- [ ] **Step 4: Verify both PASS in this project**

Run: `& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -projectPath . -executeMethod Immrsiv.VRBase.Editor.SetupCLI.RunChecks -logFile Logs\task7.log; $LASTEXITCODE`
Expected: exit 0, five PASS lines (`VIVE OpenXR Plugin` installed = embedded folder; the 5 samples are already imported under `Assets/Samples/`).

- [ ] **Step 5: Commit**

```powershell
git add Packages/com.immrsiv.vive-vrbase/Editor
git commit -m "Add Vive dependency installer and sample importer checks"
```

---

### Task 8: XR loader + OpenXR features checks

**Files:**
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/XRLoaderCheck.cs`
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/OpenXRFeaturesCheck.cs`
- Modify: `SetupCheck.cs` registry

**Interfaces:**
- Consumes: `SetupCheck` base.
- Produces: `XRLoaderCheck`, `OpenXRFeaturesCheck` registered after `AndroidPlayerCheck`.

- [ ] **Step 1: Write XRLoaderCheck**

`.../Checks/XRLoaderCheck.cs`:
```csharp
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.XR.Management;

namespace Immrsiv.VRBase.Editor
{
    public class XRLoaderCheck : SetupCheck
    {
        const string OpenXRLoaderType = "UnityEngine.XR.OpenXR.OpenXRLoader";
        static readonly BuildTargetGroup[] Groups =
            { BuildTargetGroup.Standalone, BuildTargetGroup.Android };

        public override string Label => "XR Plug-in Management: OpenXR enabled (Standalone + Android)";

        public override bool Evaluate(out string details)
        {
            var missing = new List<string>();
            foreach (var group in Groups)
            {
                var settings = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(group);
                bool ok = settings != null && settings.Manager != null &&
                          settings.Manager.activeLoaders.Any(l =>
                              l != null && l.GetType().FullName == OpenXRLoaderType);
                if (!ok) missing.Add(group.ToString());
            }
            details = missing.Count == 0
                ? "OpenXR loader active for Standalone and Android."
                : "OpenXR loader missing for: " + string.Join(", ", missing);
            return missing.Count == 0;
        }

        public override void Fix()
        {
            var perBuildTarget = GetOrCreatePerBuildTargetSettings();
            foreach (var group in Groups)
            {
                var settings = perBuildTarget.SettingsForBuildTarget(group);
                if (settings == null)
                {
                    settings = ScriptableObject.CreateInstance<XRGeneralSettings>();
                    settings.name = $"{group} Settings";
                    AssetDatabase.AddObjectToAsset(settings,
                        AssetDatabase.GetAssetPath(perBuildTarget));
                    perBuildTarget.SetSettingsForBuildTarget(group, settings);
                }
                if (settings.Manager == null)
                {
                    var manager = ScriptableObject.CreateInstance<XRManagerSettings>();
                    manager.name = $"{group} Providers";
                    AssetDatabase.AddObjectToAsset(manager,
                        AssetDatabase.GetAssetPath(perBuildTarget));
                    settings.AssignedSettings = manager;
                }
                XRPackageMetadataStore.AssignLoader(settings.Manager, OpenXRLoaderType, group);
                EditorUtility.SetDirty(settings);
            }
            AssetDatabase.SaveAssets();
        }

        static XRGeneralSettingsPerBuildTarget GetOrCreatePerBuildTargetSettings()
        {
            EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey,
                out XRGeneralSettingsPerBuildTarget perBuildTarget);
            if (perBuildTarget != null) return perBuildTarget;

            perBuildTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            if (!AssetDatabase.IsValidFolder("Assets/XR"))
                AssetDatabase.CreateFolder("Assets", "XR");
            AssetDatabase.CreateAsset(perBuildTarget, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey,
                perBuildTarget, true);
            return perBuildTarget;
        }
    }
}
```

- [ ] **Step 2: Write OpenXRFeaturesCheck**

`.../Checks/OpenXRFeaturesCheck.cs`:
```csharp
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;

namespace Immrsiv.VRBase.Editor
{
    public class OpenXRFeaturesCheck : SetupCheck
    {
        // Feature class names captured from this template project's OpenXR settings.
        static readonly Dictionary<BuildTargetGroup, string[]> Expected = new()
        {
            [BuildTargetGroup.Android] = new[]
            {
                "ViveHandTracking", "HandInteractionProfile",
                "VIVEFocus3Feature", "VIVEFocus3Profile",
            },
            [BuildTargetGroup.Standalone] = new[]
            {
                "ViveHandTracking", "HandInteractionProfile",
                "VIVEFocus3Profile", "VIVECosmosProfile",
            },
        };

        public override string Label =>
            "OpenXR: Single Pass Instanced + Vive hand tracking / Focus 3 / Cosmos features";

        static IEnumerable<(BuildTargetGroup group, OpenXRFeature feature)> MissingFeatures()
        {
            foreach (var (group, names) in Expected.Select(kv => (kv.Key, kv.Value)))
            {
                FeatureHelpers.RefreshFeatures(group);
                var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(group);
                if (settings == null) continue;
                var features = settings.GetFeatures();
                foreach (var name in names)
                {
                    var feature = features.FirstOrDefault(f => f != null && f.GetType().Name == name);
                    if (feature != null && !feature.enabled)
                        yield return (group, feature);
                }
            }
        }

        static IEnumerable<BuildTargetGroup> WrongRenderMode()
        {
            foreach (var group in Expected.Keys)
            {
                var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(group);
                // Single Pass Instanced on PC, shown as Multi-view on Android — same enum value.
                if (settings != null &&
                    settings.renderMode != OpenXRSettings.RenderMode.SinglePassInstanced)
                    yield return group;
            }
        }

        public override bool Evaluate(out string details)
        {
            var problems = MissingFeatures()
                .Select(m => $"{m.group}:{m.feature.GetType().Name} disabled")
                .Concat(WrongRenderMode().Select(g => $"{g}: render mode not Single Pass Instanced"))
                .ToList();
            details = problems.Count == 0
                ? "Render mode Single Pass Instanced; all expected OpenXR features enabled."
                : string.Join(", ", problems);
            return problems.Count == 0;
        }

        public override void Fix()
        {
            foreach (var (group, feature) in MissingFeatures().ToList())
            {
                feature.enabled = true;
                EditorUtility.SetDirty(feature);
            }
            foreach (var group in WrongRenderMode().ToList())
            {
                var settings = OpenXRSettings.GetSettingsForBuildTargetGroup(group);
                settings.renderMode = OpenXRSettings.RenderMode.SinglePassInstanced;
                EditorUtility.SetDirty(settings);
            }
            AssetDatabase.SaveAssets();
        }
    }
}
```

- [ ] **Step 3: Register after AndroidPlayerCheck**

Registry order now: `ViveDependencyCheck, SamplesImportedCheck, ColorSpaceCheck, InputHandlerCheck, CompanyNameCheck, AndroidPlayerCheck, XRLoaderCheck, OpenXRFeaturesCheck`.

- [ ] **Step 4: Verify all PASS in this project**

Run: `& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -projectPath . -executeMethod Immrsiv.VRBase.Editor.SetupCLI.RunChecks -logFile Logs\task8.log; $LASTEXITCODE`
Expected: exit 0, eight PASS lines. If `OpenXRSettings.GetSettingsForBuildTargetGroup` does not compile (API surface differs), the fallback is `UnityEditor.XR.OpenXR.OpenXRSettings` build-target accessors — resolve against the OpenXR 1.16.1 source in `Library/PackageCache/com.unity.xr.openxr@*`.

- [ ] **Step 5: Commit**

```powershell
git add Packages/com.immrsiv.vive-vrbase/Editor
git commit -m "Add XR loader and OpenXR feature setup checks"
```

---

### Task 9: URP settings check + build target suggestion

**Files:**
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/URPSettingsCheck.cs`
- Create: `Packages/com.immrsiv.vive-vrbase/Editor/Setup/Checks/BuildTargetCheck.cs`
- Modify: `SetupCheck.cs` registry (final order)

**Interfaces:**
- Consumes: sample "VR Project Settings" from Task 4 (assets with GUIDs `4b83569d67af61e458304325a23e5dfd` PC / `5e6cbd92db86f4b18aec3ed561671858` Mobile).
- Produces: complete registry; final check order used by the window and CLI.

- [ ] **Step 1: Read this project's current default render pipeline**

Run: `Select-String ProjectSettings\GraphicsSettings.asset -Pattern 'm_CustomRenderPipeline' -Context 0,1`
If it references GUID `4b83569d67af61e458304325a23e5dfd` (PC_RPAsset) the check below is already ground-truth-correct. If it is empty (`{fileID: 0}`), the URP fix in this project will assign it when the check first runs — that is an intended, reviewed change; note it in the commit message.

- [ ] **Step 2: Write URPSettingsCheck**

`.../Checks/URPSettingsCheck.cs`:
```csharp
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using UnityEngine.Rendering;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>Ensures the VR-tuned URP assets are the project's pipelines:
    /// default = PC_RPAsset; each quality level gets Mobile_RPAsset if its name
    /// suggests a low tier (mobile/performant), else PC_RPAsset.</summary>
    public class URPSettingsCheck : SetupCheck
    {
        const string PCGuid = "4b83569d67af61e458304325a23e5dfd";
        const string MobileGuid = "5e6cbd92db86f4b18aec3ed561671858";

        public override string Label => "URP: VR pipeline assets assigned (PC + Mobile)";

        static RenderPipelineAsset Load(string guid) =>
            AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>(
                AssetDatabase.GUIDToAssetPath(guid));

        static bool IsMobileLevel(string levelName)
        {
            var n = levelName.ToLowerInvariant();
            return n.Contains("mobile") || n.Contains("performant") || n.Contains("low");
        }

        public override bool Evaluate(out string details)
        {
            var pc = Load(PCGuid);
            var mobile = Load(MobileGuid);
            if (pc == null || mobile == null)
            {
                details = "VR Project Settings sample not imported (pipeline assets not found in project).";
                return false;
            }
            var issues = new List<string>();
            if (GraphicsSettings.defaultRenderPipeline != pc)
                issues.Add("default render pipeline is not PC_RPAsset");
            var names = QualitySettings.names;
            int saved = QualitySettings.GetQualityLevel();
            for (int i = 0; i < names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                var expected = IsMobileLevel(names[i]) ? mobile : pc;
                if (QualitySettings.renderPipeline != expected)
                    issues.Add($"quality '{names[i]}' pipeline mismatch");
            }
            QualitySettings.SetQualityLevel(saved, false);
            details = issues.Count == 0 ? "URP assets assigned on all quality levels."
                                        : string.Join("; ", issues);
            return issues.Count == 0;
        }

        public override void Fix()
        {
            if (Load(PCGuid) == null)
            {
                var sample = Sample.FindByPackage("com.immrsiv.vive-vrbase", null)
                    .FirstOrDefault(s => s.displayName == "VR Project Settings");
                if (sample.displayName == "VR Project Settings" && !sample.isImported)
                {
                    sample.Import();
                    AssetDatabase.Refresh();
                }
            }
            var pc = Load(PCGuid);
            var mobile = Load(MobileGuid);
            if (pc == null || mobile == null)
            {
                Debug.LogError("[VR Base Setup] Could not import VR Project Settings sample.");
                return;
            }
            GraphicsSettings.defaultRenderPipeline = pc;
            var names = QualitySettings.names;
            int saved = QualitySettings.GetQualityLevel();
            for (int i = 0; i < names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = IsMobileLevel(names[i]) ? mobile : pc;
            }
            QualitySettings.SetQualityLevel(saved, false);
            AssetDatabase.SaveAssets();
        }
    }
}
```
Note the deliberate deviation from the spec's "quality levels named Mobile/PC": scripting cannot create/rename quality levels through a public API, so the check maps the VR pipeline assets onto whatever levels exist by a name heuristic (this project: "Mobile"→Mobile, "PC"→PC; fresh URP project: "Performant"→Mobile, others→PC). Renaming levels is left to the teammate and mentioned in the row details.

- [ ] **Step 3: Write BuildTargetCheck (advisory)**

`.../Checks/BuildTargetCheck.cs`:
```csharp
using UnityEditor;

namespace Immrsiv.VRBase.Editor
{
    public class BuildTargetCheck : SetupCheck
    {
        public override string Label => "Active build target: Android (Vive Focus)";
        public override bool IsAdvisory => true;

        public override bool Evaluate(out string details)
        {
            var current = EditorUserBuildSettings.activeBuildTarget;
            details = $"Current: {current}. Suggested: Android (deploys to the headset). " +
                      "Switching reimports assets and may take a while.";
            return current == BuildTarget.Android;
        }

        public override void Fix()
        {
            if (!EditorUtility.DisplayDialog("Switch build target",
                    "Switch the active build target to Android now? This can take several minutes.",
                    "Switch", "Not now"))
                return;
            EditorUserBuildSettings.SwitchActiveBuildTargetAsync(
                BuildTargetGroup.Android, BuildTarget.Android);
        }
    }
}
```

- [ ] **Step 3b: Write XRValidationCheck (advisory — replicates "Project Validation → Fix All")**

`.../Checks/XRValidationCheck.cs`:
```csharp
using System.Collections.Generic;
using System.Linq;
using Unity.XR.CoreUtils.Editor;
using UnityEditor;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>Mirrors the user's "XR Project Validation - Fix All" step. Advisory:
    /// some rules depend on transient editor state, so it warns rather than fails.
    /// Fix runs every automatic fix, then opens the Project Validation page if
    /// anything non-automatic remains.</summary>
    public class XRValidationCheck : SetupCheck
    {
        static readonly BuildTargetGroup[] Groups =
            { BuildTargetGroup.Standalone, BuildTargetGroup.Android };

        public override string Label => "XR Project Validation: no outstanding issues";
        public override bool IsAdvisory => true;

        static List<(BuildTargetGroup group, BuildValidationRule rule)> Failures()
        {
            var result = new List<(BuildTargetGroup, BuildValidationRule)>();
            foreach (var group in Groups)
            {
                var failures = new HashSet<BuildValidationRule>();
                BuildValidator.GetCurrentValidationIssues(failures, group);
                result.AddRange(failures.Select(f => (group, f)));
            }
            return result;
        }

        public override bool Evaluate(out string details)
        {
            var failures = Failures();
            details = failures.Count == 0
                ? "No outstanding XR validation issues."
                : $"{failures.Count} issue(s): " +
                  string.Join("; ", failures.Take(3).Select(f => f.rule.Message)) +
                  (failures.Count > 3 ? "; …" : "");
            return failures.Count == 0;
        }

        public override void Fix()
        {
            int remaining = 0;
            foreach (var (_, rule) in Failures())
            {
                if (rule.FixIt != null && rule.FixItAutomatic) rule.FixIt();
                else remaining++;
            }
            AssetDatabase.SaveAssets();
            if (remaining > 0 && !UnityEngine.Application.isBatchMode)
                SettingsService.OpenProjectSettings("Project/XR Plug-in Management/Project Validation");
        }
    }
}
```
(`BuildValidator`/`BuildValidationRule` live in XR Core Utils (`Unity.XR.CoreUtils.Editor`), pulled in transitively by XRI. If `GetCurrentValidationIssues`'s signature differs in the installed version, adapt against the source in `Library/PackageCache/com.unity.xr.core-utils@*/Editor/BuildValidation/`.)

- [ ] **Step 4: Final registry order**

```csharp
        public static List<SetupCheck> CreateAll() => new List<SetupCheck>
        {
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
        };
```
Note `SetupCLI.FixAll` skips advisory checks; extend it so advisory checks with automatic fixes still run their non-interactive part in batch mode:
in `SetupCLI.FixAll`, replace `if (ok || check.IsAdvisory) continue;` with
```csharp
                if (ok) continue;
                if (check is BuildTargetCheck) continue; // interactive only
```
so `XRValidationCheck.Fix()` (safe in batch — it only opens a window outside batch mode) runs during FixAll.

- [ ] **Step 5: Verify — full RunChecks in this project**

Run: `& "C:\Program Files\Unity\Hub\Editor\6000.3.19f1\Editor\Unity.exe" -batchmode -quit -projectPath . -executeMethod Immrsiv.VRBase.Editor.SetupCLI.RunChecks -logFile Logs\task9.log; $LASTEXITCODE`
Expected: exit 0. Nine PASS lines + XRValidationCheck PASS or WARN (WARN acceptable — advisory; if it warns, read which rules fail and confirm they are transient/editor-state rules, not real gaps) + BuildTargetCheck PASS or WARN (machine-dependent, advisory). If URPSettingsCheck FAILs because this project's GraphicsSettings default pipeline was empty, run FixAll once (`-executeMethod Immrsiv.VRBase.Editor.SetupCLI.FixAll`), rerun RunChecks, and include the GraphicsSettings change in the commit.

- [ ] **Step 6: Commit**

```powershell
git add -A
git commit -m "Add URP, XR validation and build target checks; complete setup registry"
```

---

### Task 10: Package README + repo docs

**Files:**
- Create: `Packages/com.immrsiv.vive-vrbase/README.md`
- Create or modify: `README.md` (repo root)

**Interfaces:**
- Consumes: everything above (documents it).
- Produces: user-facing docs; no code.

- [ ] **Step 1: Write the package README**

`Packages/com.immrsiv.vive-vrbase/README.md`:
```markdown
# Immrsiv Vive VR Base

Internal base package for Vive OpenXR development (Unity 6000.3 + URP).

## Start a new project from the template (recommended)
1. Fork/clone the VRBaseTemplate repository.
2. Open it with Unity 6000.3.19f1. Done — everything below is already configured.

## Add to an existing Unity 6 URP project
1. Package Manager → **+** → *Install package from git URL…*
   `<repo git URL>?path=Packages/com.immrsiv.vive-vrbase`
2. The **VR Base Setup** window opens (or use menu **Immrsiv → VR Base Setup**).
3. Click **Fix All** and follow the prompts (installing the Vive package and
   changing the input handler each trigger a reload/restart — reopen the window
   and continue until everything is green).

## What you get
- UPM dependencies: XR Plugin Management 4.5.4, XR Interaction Toolkit 3.3.2,
  XR Hands 1.7.3, OpenXR 1.16.1, Input System, URP.
- VIVE OpenXR Plugin 2.5.1 installed from this repository's internal copy
  (never from Vive's GitHub).
- Samples auto-imported: XRI Starter Assets + Hands Interaction Demo,
  XR Hands HandVisualizer, VIVE OpenXR Samples + Toolkits.
- Prefabs (drag into any scene): `Runtime/Prefabs/`
  - **ViveRig** — XR Origin with controllers, hand tracking, grabbing,
    teleport + continuous locomotion, controller/hand auto-switching.
  - **Grabbable** — physics hand-interaction demo objects.
  - **Environment** — ready test environment (racetrack terrain).
- Project configuration via the setup window: Linear color space, Input System,
  Android (minSdk 29 / ARM64 / IL2CPP / GLES3), OpenXR loader + Vive features,
  VR-tuned URP assets ("VR Project Settings" sample).
```
Replace `<repo git URL>` with the actual origin URL: run `git remote get-url origin` and substitute; if no remote exists yet, leave the placeholder and note it to the user.

- [ ] **Step 2: Add a short section to the repo root README**

If `README.md` exists append, otherwise create, a "Using the VR Base package" section containing the same two workflows (three lines each) and a pointer to `Packages/com.immrsiv.vive-vrbase/README.md`.

- [ ] **Step 3: Commit**

```powershell
git add Packages/com.immrsiv.vive-vrbase/README.md README.md
git commit -m "Document fork and import workflows"
```

---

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
