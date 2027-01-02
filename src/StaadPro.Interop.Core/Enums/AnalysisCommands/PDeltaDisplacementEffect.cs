using System.ComponentModel;

namespace StaadPro.Interop.Core.Enums.AnalysisCommands;

/// <summary>Selects the displacement effect code used by OpenSTAAD's extended P-Delta command.</summary>
public enum PDeltaDisplacementEffect
{
    /// <summary>Native code 0 for the P-large-Delta option.</summary>
    [Description("P-Large-Delta effect")]
    LargeDelta = 0,

    /// <summary>Native code 1 for the P-small-delta option.</summary>
    [Description("P-Small-Delta effect")]
    SmallDelta = 1
}
