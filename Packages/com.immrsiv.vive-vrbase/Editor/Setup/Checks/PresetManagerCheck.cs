using System.Linq;
using UnityEditor;
using UnityEditor.Presets;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>Registers the XRI Starter Assets controller presets as defaults
    /// in Project Settings > Preset Manager with Left/Right filters, so
    /// ControllerInputActionManager components auto-configure by object name.
    /// Mirrors this template project's PresetManager.asset.</summary>
    public class PresetManagerCheck : SetupCheck
    {
        // Stable sample-asset GUIDs from XRI Starter Assets 3.3.2.
        const string RightPresetGuid = "55f7614a1d331d14bb631965514937d8"; // XRI Default Right Controller InputActionManager
        const string LeftPresetGuid = "c3d4ecc12d5e0f14c93fd734af32ab63";  // XRI Default Left Controller InputActionManager

        public override string Label =>
            "Preset Manager: XRI Left/Right controller presets registered as defaults";

        static Preset Load(string guid) =>
            AssetDatabase.LoadAssetAtPath<Preset>(AssetDatabase.GUIDToAssetPath(guid));

        public override bool Evaluate(out string details)
        {
            var right = Load(RightPresetGuid);
            var left = Load(LeftPresetGuid);
            if (right == null || left == null)
            {
                details = "XRI Starter Assets controller presets not found — import the Starter Assets sample first.";
                return false;
            }
            var defaults = Preset.GetDefaultPresetsForType(right.GetPresetType());
            bool hasRight = defaults.Any(d => d.preset == right && d.filter == "Right");
            bool hasLeft = defaults.Any(d => d.preset == left && d.filter == "Left");
            details = hasRight && hasLeft
                ? "Controller presets registered with Left/Right filters."
                : "Presets not registered in Project Settings > Preset Manager — controllers added " +
                  "to a scene would not pick up the XRI default input actions automatically.";
            return hasRight && hasLeft;
        }

        public override void Fix()
        {
            var right = Load(RightPresetGuid);
            var left = Load(LeftPresetGuid);
            if (right == null || left == null)
            {
                UnityEngine.Debug.LogError(
                    "[VR Base Setup] XRI Starter Assets presets missing — run the samples fix first.");
                return;
            }
            var type = right.GetPresetType();
            var defaults = Preset.GetDefaultPresetsForType(type)
                .Where(d => d.preset != right && d.preset != left)
                .ToList();
            defaults.Add(new DefaultPreset("Right", right));
            defaults.Add(new DefaultPreset("Left", left));
            Preset.SetDefaultPresetsForType(type, defaults.ToArray());
            AssetDatabase.SaveAssets();
        }
    }
}
