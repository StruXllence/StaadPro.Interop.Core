using System.ComponentModel;

namespace StaadPro.Interop.Core.Enums;

/// <summary>Specifies the output to print when STAAD.Pro runs the configured analysis.</summary>
public enum PrintOption
{
    /// <summary>Code 0. Suppress additional print output.</summary>
    [Description("No print output")]
    NoPrint = 0,

    /// <summary>Code 1. Print load data.</summary>
    [Description("Print load data")]
    PrintLoadData = 1,

    /// <summary>Code 2. Print the statics check.</summary>
    [Description("Print statics check")]
    PrintStaticsCheck = 2,

    /// <summary>Code 3. Print statics load data.</summary>
    [Description("Print statics load")]
    PrintStaticsLoad = 3,

    /// <summary>Code 4. Print mode shapes.</summary>
    [Description("Print mode shapes")]
    PrintModeShapes = 4,

    /// <summary>Code 5. Print load data and the statics check.</summary>
    [Description("Print load data and statics check")]
    PrintBoth = 5,

    /// <summary>Code 6. Print all supported analysis output.</summary>
    [Description("Print all available analysis output")]
    PrintAll = 6
}
