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

