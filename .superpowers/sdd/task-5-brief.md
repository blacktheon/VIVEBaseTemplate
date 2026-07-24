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

