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

