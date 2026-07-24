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
        const string PCGuid = "29611221bc054a1f8d5fd4d7a003f736";
        const string MobileGuid = "d0319c1d78784457b8f212e7901aaa72";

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
                if (sample.displayName == "VR Project Settings")
                {
                    // Import with override even if marked imported: an earlier package
                    // version shipped these assets with GUIDs colliding with Unity's
                    // URP template, so a previous import may exist with mangled GUIDs.
                    sample.Import(Sample.ImportOptions.OverridePreviousImports |
                                  Sample.ImportOptions.HideImportWindow);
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
