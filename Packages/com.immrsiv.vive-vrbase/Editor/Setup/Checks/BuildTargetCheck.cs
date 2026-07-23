using UnityEditor;

namespace Immrsiv.VRBase.Editor
{
    public class BuildTargetCheck : SetupCheck
    {
        public override string Label => "Active build target: Android (Vive Focus)";
        public override bool IsAdvisory => true;

        public override bool Evaluate(out string details)
        {
            var current = EditorUserBuildSettings.activeBuildTarget;
            details = $"Current: {current}. Suggested: Android (deploys to the headset). " +
                      "Switching reimports assets and may take a while.";
            return current == BuildTarget.Android;
        }

        public override void Fix()
        {
            if (!EditorUtility.DisplayDialog("Switch build target",
                    "Switch the active build target to Android now? This can take several minutes.",
                    "Switch", "Not now"))
                return;
            EditorUserBuildSettings.SwitchActiveBuildTargetAsync(
                BuildTargetGroup.Android, BuildTarget.Android);
        }
    }
}
