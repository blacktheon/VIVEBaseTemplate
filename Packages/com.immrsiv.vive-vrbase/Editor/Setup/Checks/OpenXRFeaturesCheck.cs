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
