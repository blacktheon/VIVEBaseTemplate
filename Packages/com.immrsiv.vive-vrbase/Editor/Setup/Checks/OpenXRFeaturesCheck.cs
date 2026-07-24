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

        // The "VIVE XR Support" feature-group checkbox in XR Plug-in Management.
        const string ViveFeatureSetId = "com.htc.vive.openxr.featureset.vivexr";

        public override string Label =>
            "OpenXR: VIVE XR Support group + Single Pass Instanced + hand tracking / Focus 3 / Cosmos features";

        static IEnumerable<BuildTargetGroup> FeatureSetDisabled()
        {
            foreach (var group in Expected.Keys)
            {
                var featureSet = OpenXRFeatureSetManager.FeatureSetsForBuildTarget(group)
                    .FirstOrDefault(s => s.featureSetId == ViveFeatureSetId);
                if (featureSet != null && !featureSet.isEnabled)
                    yield return group;
            }
        }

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
            var problems = FeatureSetDisabled()
                .Select(g => $"{g}: VIVE XR Support feature group unchecked")
                .Concat(MissingFeatures()
                    .Select(m => $"{m.group}:{m.feature.GetType().Name} disabled"))
                .Concat(WrongRenderMode().Select(g => $"{g}: render mode not Single Pass Instanced"))
                .ToList();
            details = problems.Count == 0
                ? "VIVE XR Support group on; render mode Single Pass Instanced; all expected features enabled."
                : string.Join(", ", problems);
            return problems.Count == 0;
        }

        public override void Fix()
        {
            // Enable the feature set first: SetFeaturesFromEnabledFeatureSets syncs
            // member features, then the individual-feature pass below tops up the
            // ones outside the set (e.g. Hand Interaction Profile).
            foreach (var group in FeatureSetDisabled().ToList())
            {
                var featureSet = OpenXRFeatureSetManager.FeatureSetsForBuildTarget(group)
                    .First(s => s.featureSetId == ViveFeatureSetId);
                featureSet.isEnabled = true;
                OpenXRFeatureSetManager.SetFeaturesFromEnabledFeatureSets(group);
            }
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
