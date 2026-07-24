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

