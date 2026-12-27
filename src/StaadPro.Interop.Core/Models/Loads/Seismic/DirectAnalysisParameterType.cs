namespace StaadPro.Interop.Core.Models.Loads.Seismic;

/// <summary>Selects the native parameter to add to a STAAD.Pro Direct Analysis definition.</summary>
public enum DirectAnalysisParameterType
{
    /// <summary>Supplies a FLEX flexural stiffness reduction factor for the selected analytical members.</summary>
    Flex = 0,

    /// <summary>Applies AXIAL stiffness reduction to the selected members. The native scalar is zero.</summary>
    Axial = 2
}
