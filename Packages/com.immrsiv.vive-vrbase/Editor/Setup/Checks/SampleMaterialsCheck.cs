using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEditor.Rendering.Universal;
using UnityEngine;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>Detects imported sample materials that still use the built-in
    /// Standard shader (pink/purple under URP) and converts them to URP in
    /// place with Unity's own material upgrader. In-place conversion (rather
    /// than sample re-import) is required because some sources are immutable
    /// and ship Standard materials forever — e.g. XRI Starter Assets.</summary>
    public class SampleMaterialsCheck : SetupCheck
    {
        // Built-in Standard (fileID 46) / Standard Specular (47).
        static readonly Regex BuiltInStandard = new Regex(
            @"m_Shader: \{fileID: 4[67], guid: 0000000000000000f000000000000000",
            RegexOptions.Compiled);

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
                  ". Fix converts them to URP/Lit in place.";
            return offending.Count == 0;
        }

        public override void Fix()
        {
            int converted = 0;
            foreach (var path in OffendingMaterials())
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material == null || material.shader == null) continue;
                MaterialUpgrader.Upgrade(material,
                    new StandardUpgrader(material.shader.name),
                    MaterialUpgrader.UpgradeFlags.None);
                EditorUtility.SetDirty(material);
                converted++;
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[VR Base Setup] Converted {converted} sample material(s) to URP.");
        }
    }
}
