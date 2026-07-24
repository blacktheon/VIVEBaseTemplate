using System.Collections.Generic;

namespace Immrsiv.VRBase.Editor
{
    /// <summary>A single project-configuration requirement with a one-click fix.</summary>
    public abstract class SetupCheck
    {
        public abstract string Label { get; }
        /// <summary>Advisory checks (e.g. active build target) report but never fail CI/Fix All.</summary>
        public virtual bool IsAdvisory => false;
        /// <summary>Returns true when the project already satisfies the requirement.
        /// details always describes current vs expected state.</summary>
        public abstract bool Evaluate(out string details);
        public abstract void Fix();
    }

    public static class SetupCheckRegistry
    {
        public static List<SetupCheck> CreateAll() => new List<SetupCheck>
        {
            new ViveDependencyCheck(),
            new SamplesImportedCheck(),
            new SampleMaterialsCheck(),
            new PresetManagerCheck(),
            new ColorSpaceCheck(),
            new InputHandlerCheck(),
            new CompanyNameCheck(),
            new AndroidPlayerCheck(),
            new XRLoaderCheck(),
            new OpenXRFeaturesCheck(),
            new XRValidationCheck(),
            new URPSettingsCheck(),
            new BuildTargetCheck(),
        };
    }
}
