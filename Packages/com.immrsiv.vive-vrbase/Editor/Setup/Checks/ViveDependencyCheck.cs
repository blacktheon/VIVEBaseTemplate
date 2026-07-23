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
            if (Regex.IsMatch(manifest, $"\"{Regex.Escape(VivePackage)}\"\\s*:"))
            {
                // Entry already present (e.g. a previous attempt); just retry the resolve.
                Client.Resolve();
                return;
            }
            var selfEntry = Regex.Match(manifest,
                $"\"{Regex.Escape(SelfPackage)}\"\\s*:\\s*\"([^\"]+)\"");
            if (!selfEntry.Success)
                throw new System.InvalidOperationException(
                    $"{SelfPackage} not found in manifest.json — is it embedded? Then copy " +
                    $"the sibling {VivePackage} folder into Packages/ manually.");

            var source = selfEntry.Groups[1].Value;
            string viveSource;
            if (source.Contains("?path="))
            {
                // git URL (file:/// or https://): swap the ?path= value, keep any #revision suffix
                viveSource = Regex.Replace(source,
                    @"(\?path=)[^#]+", $"$1/Packages/{VivePackage}");
            }
            else if (source.StartsWith("file:"))
            {
                // Plain local path: file:<path>/com.immrsiv.vive-vrbase -> sibling folder
                viveSource = Regex.Replace(source, $"{Regex.Escape(SelfPackage)}/?$", VivePackage);
                if (viveSource == source)
                    throw new System.InvalidOperationException(
                        $"Cannot derive the {VivePackage} location from '{source}'. Add it to " +
                        $"manifest.json manually (sibling folder of this package).");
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
