using UnityEditor;

namespace Immrsiv.VRBase.Editor
{
    public class CompanyNameCheck : SetupCheck
    {
        public override string Label => "Company name: Immrsiv";

        public override bool Evaluate(out string details)
        {
            details = $"Current: '{PlayerSettings.companyName}', expected: 'Immrsiv'. " +
                      "(Product name is per-project and not enforced.)";
            return PlayerSettings.companyName == "Immrsiv";
        }

        public override void Fix() => PlayerSettings.companyName = "Immrsiv";
    }
}
