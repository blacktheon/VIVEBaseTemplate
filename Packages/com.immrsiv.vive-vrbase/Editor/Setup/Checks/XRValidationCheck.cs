using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.XR.CoreUtils.Editor;
using UnityEditor;
using UnityEngine;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>Mirrors the user's "XR Project Validation - Fix All" step. Advisory:
    /// some rules depend on transient editor state, so it warns rather than fails.
    /// Fix runs every automatic fix, then opens the Project Validation page if
    /// anything non-automatic remains.
    ///
    /// API note: BuildValidator.GetCurrentValidationIssues is internal in the installed
    /// com.unity.xr.core-utils version (a8b900321199). We access it via reflection as an
    /// adaptation documented in task-9-report.md.</summary>
    public class XRValidationCheck : SetupCheck
    {
        static readonly BuildTargetGroup[] Groups =
            { BuildTargetGroup.Standalone, BuildTargetGroup.Android };

        public override string Label => "XR Project Validation: no outstanding issues";
        public override bool IsAdvisory => true;

        // Cached reflection lookup for BuildValidator.GetCurrentValidationIssues(HashSet<BuildValidationRule>, BuildTargetGroup)
        static MethodInfo s_GetIssuesMethod;

        static MethodInfo GetIssuesMethod()
        {
            if (s_GetIssuesMethod != null) return s_GetIssuesMethod;
            s_GetIssuesMethod = typeof(BuildValidator).GetMethod(
                "GetCurrentValidationIssues",
                BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public,
                null,
                new[] { typeof(HashSet<BuildValidationRule>), typeof(BuildTargetGroup) },
                null);
            return s_GetIssuesMethod;
        }

        static void GetCurrentValidationIssues(HashSet<BuildValidationRule> failures, BuildTargetGroup group)
        {
            var method = GetIssuesMethod();
            if (method == null)
            {
                Debug.LogWarning("[VR Base Setup] BuildValidator.GetCurrentValidationIssues not found via reflection; XR validation skipped.");
                return;
            }
            method.Invoke(null, new object[] { failures, group });
        }

        static List<(BuildTargetGroup group, BuildValidationRule rule)> Failures()
        {
            var result = new List<(BuildTargetGroup, BuildValidationRule)>();
            var failures = new HashSet<BuildValidationRule>();
            foreach (var group in Groups)
            {
                failures.Clear();
                GetCurrentValidationIssues(failures, group);
                result.AddRange(failures.Select(f => (group, f)));
            }
            return result;
        }

        public override bool Evaluate(out string details)
        {
            var failures = Failures();
            details = failures.Count == 0
                ? "No outstanding XR validation issues."
                : $"{failures.Count} issue(s): " +
                  string.Join("; ", failures.Take(3).Select(f => f.rule.Message)) +
                  (failures.Count > 3 ? "; …" : "");
            return failures.Count == 0;
        }

        public override void Fix()
        {
            int remaining = 0;
            foreach (var (_, rule) in Failures())
            {
                if (rule.FixIt != null && rule.FixItAutomatic) rule.FixIt();
                else remaining++;
            }
            AssetDatabase.SaveAssets();
            if (remaining > 0 && !UnityEngine.Application.isBatchMode)
                SettingsService.OpenProjectSettings("Project/XR Plug-in Management/Project Validation");
        }
    }
}
