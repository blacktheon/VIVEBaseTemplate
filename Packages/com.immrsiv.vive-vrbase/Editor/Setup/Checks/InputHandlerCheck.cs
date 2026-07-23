using System.Linq;
using UnityEditor;

namespace Immrsiv.VRBase.Editor
{
    public class InputHandlerCheck : SetupCheck
    {
        public override string Label => "Active input handling: Input System Package (new)";

        // 0 = Input Manager (old), 1 = Input System (new), 2 = Both
        static SerializedProperty GetProp(out SerializedObject so)
        {
            var asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").First();
            so = new SerializedObject(asset);
            return so.FindProperty("activeInputHandler");
        }

        public override bool Evaluate(out string details)
        {
            var prop = GetProp(out _);
            details = $"Current: {prop.intValue} (0=old, 1=new, 2=both), expected: 1. Changing this requires an editor restart.";
            return prop.intValue == 1;
        }

        public override void Fix()
        {
            var prop = GetProp(out var so);
            prop.intValue = 1;
            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }
    }
}
