using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.PackageManager.UI;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>Detects imported sample materials that still use the built-in
    /// Standard shader (pink/purple under URP). The frozen Vive package ships
    /// URP-converted sample materials; Fix re-imports the affected samples so
    /// the converted versions overwrite the stale copies.</summary>
    public class SampleMaterialsCheck : SetupCheck
    {
        // Built-in Standard (fileID 46) / Standard Specular (47).
        static readonly Regex BuiltInStandard = new Regex(
            @"m_Shader: \{fileID: 4[67], guid: 0000000000000000f000000000000000",
            RegexOptions.Compiled);

        static readonly string[] SamplePackages =
        {
            "com.htc.upm.vive.openxr",
            "com.unity.xr.interaction.toolkit",
            "com.unity.xr.hands",
        };

        public override string Label => "Imported sample materials use URP shaders";

        static List<string> OffendingMaterials()
        {
            var result = new List<string>();
            if (!Directory.Exists("Assets/Samples")) return result;
            foreach (var file in Directory.EnumerateFiles(
                         "Assets/Samples", "*.mat", SearchOption.AllDirectories))
            {
                if (BuiltInStandard.IsMatch(File.ReadAllText(file)))
                    result.Add(file.Replace('\\', '/'));
            }
            return result;
        }

        public override bool Evaluate(out string details)
        {
            var offending = OffendingMaterials();
            details = offending.Count == 0
                ? "No imported sample material uses a built-in Standard shader."
                : $"{offending.Count} material(s) use the built-in Standard shader (renders pink in URP), e.g. " +
                  string.Join(", ", offending.Take(3).Select(Path.GetFileName)) +
                  ". Fix re-imports the affected samples with URP-converted materials.";
            return offending.Count == 0;
        }

        public override void Fix()
        {
            // Path form: Assets/Samples/<package display name>/<version>/<sample display name>/...
            var affectedSamples = new HashSet<string>();
            foreach (var path in OffendingMaterials())
            {
                var parts = path.Split('/');
                if (parts.Length > 4) affectedSamples.Add(parts[4]);
            }
            foreach (var package in SamplePackages)
            {
                foreach (var sample in Sample.FindByPackage(package, null))
                {
                    if (!affectedSamples.Contains(sample.displayName)) continue;
                    UnityEngine.Debug.Log(
                        $"[VR Base Setup] re-importing sample '{sample.displayName}' with URP-converted assets");
                    sample.Import(Sample.ImportOptions.OverridePreviousImports |
                                  Sample.ImportOptions.HideImportWindow);
                }
            }
            AssetDatabase.Refresh();
        }
    }
}
