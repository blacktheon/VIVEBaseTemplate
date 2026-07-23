using System.Collections.Generic;
using System.Linq;
using UnityEditor.PackageManager.UI;

namespace Immrsiv.VRBase.Editor
{
    public class SamplesImportedCheck : SetupCheck
    {
        // package id -> required sample displayNames (verified against each package.json)
        static readonly (string package, string[] samples)[] Required =
        {
            ("com.unity.xr.interaction.toolkit", new[] { "Starter Assets", "Hands Interaction Demo" }),
            ("com.unity.xr.hands",               new[] { "HandVisualizer" }),
            ("com.htc.upm.vive.openxr",          new[] { "VIVE OpenXR Samples", "VIVE OpenXR Toolkits" }),
        };

        public override string Label => "Required package samples imported";

        static IEnumerable<Sample> Missing()
        {
            foreach (var (package, names) in Required)
            {
                var samples = GetSamples(package);
                foreach (var name in names)
                {
                    var sample = samples.FirstOrDefault(s => s.displayName == name);
                    // Unknown sample (package missing) is reported by ViveDependencyCheck /
                    // package resolve, not here; skip nulls.
                    if (sample.displayName == name && !sample.isImported)
                        yield return sample;
                }
            }
        }

        static List<Sample> GetSamples(string package)
        {
            // Try null version first (matches any installed version); fall back to
            // the installed version string if the API rejects null.
            var found = Sample.FindByPackage(package, null).ToList();
            if (found.Count > 0) return found;

            try
            {
                var info = UnityEditor.PackageManager.PackageInfo.FindForPackageName(package);
                if (info != null)
                    found = Sample.FindByPackage(package, info.version).ToList();
            }
            catch { /* package not resolvable — caller skips missing samples */ }
            return found;
        }

        public override bool Evaluate(out string details)
        {
            var missing = Missing().Select(s => s.displayName).ToList();
            details = missing.Count == 0
                ? "All 5 samples imported."
                : "Missing: " + string.Join(", ", missing);
            return missing.Count == 0;
        }

        public override void Fix()
        {
            foreach (var sample in Missing().ToList())
            {
                UnityEngine.Debug.Log($"[VR Base Setup] importing sample '{sample.displayName}'");
                sample.Import();
            }
        }
    }
}
