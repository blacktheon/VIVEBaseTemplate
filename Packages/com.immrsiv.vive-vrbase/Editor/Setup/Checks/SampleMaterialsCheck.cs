using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.UI;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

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

        /// <summary>True when the INSTALLED Vive package's own Samples~ still contains
        /// Standard-shader materials — re-importing from it would be futile. Happens
        /// when the Vive git entry is lock-pinned to a commit older than the
        /// URP-converted samples while com.immrsiv.vive-vrbase was updated.</summary>
        static bool ViveSourceIsStale()
        {
            var info = PackageInfo.FindForAssetPath("Packages/com.htc.upm.vive.openxr/package.json");
            if (info == null) return false;
            var samplesRoot = Path.Combine(info.resolvedPath, "Samples~");
            if (!Directory.Exists(samplesRoot)) return false;
            foreach (var file in Directory.EnumerateFiles(samplesRoot, "*.mat", SearchOption.AllDirectories))
                if (BuiltInStandard.IsMatch(File.ReadAllText(file)))
                    return true;
            return false;
        }

        public override bool Evaluate(out string details)
        {
            var offending = OffendingMaterials();
            if (offending.Count == 0)
            {
                details = "No imported sample material uses a built-in Standard shader.";
                return true;
            }
            details = $"{offending.Count} material(s) use the built-in Standard shader (renders pink in URP), e.g. " +
                      string.Join(", ", offending.Take(3).Select(Path.GetFileName)) + ". " +
                      (ViveSourceIsStale()
                          ? "The installed VIVE OpenXR package itself is outdated — Fix updates it first; run Fix All again after the reload."
                          : "Fix re-imports the affected samples with URP-converted materials.");
            return false;
        }

        public override void Fix()
        {
            if (ViveSourceIsStale())
            {
                // Re-importing from a stale package would copy the same Standard
                // materials back. Re-add the Vive entry to re-resolve it to the
                // latest commit of the internal copy, then let the next Fix All
                // pass do the re-import.
                var manifest = File.ReadAllText("Packages/manifest.json");
                var entry = Regex.Match(manifest,
                    "\"com\\.htc\\.upm\\.vive\\.openxr\"\\s*:\\s*\"([^\"]+)\"");
                if (entry.Success)
                {
                    UnityEngine.Debug.Log(
                        "[VR Base Setup] The installed VIVE OpenXR copy predates the URP-converted " +
                        "samples — updating it now. Run Fix All again after the reload.");
                    Client.Add(entry.Groups[1].Value);
                }
                else
                {
                    UnityEngine.Debug.LogError(
                        "[VR Base Setup] The installed VIVE OpenXR package contains outdated sample " +
                        "materials but has no manifest entry to refresh (embedded copy?). Update the " +
                        "com.htc.upm.vive.openxr folder from the template repository, then run Fix again.");
                }
                return;
            }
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
