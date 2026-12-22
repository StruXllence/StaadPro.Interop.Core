using System.ComponentModel;

namespace StaadPro.Interop.Core.Enums
{
    /// <summary>Specifies the cross-sectional shape of a trussed tower for ASCE 7 wind load definitions in STAAD.Pro.</summary>
    public enum TrussedTowerCrossSectionType
    {
        /// <summary>Triangular cross-section trussed tower.</summary>
        [Description("Triangular Cross-Section")]
        Triangle = 0,

        /// <summary>Square / rectangular cross-section trussed tower.</summary>
        [Description("Square Cross-Section")]
        Square = 1
    }
}
