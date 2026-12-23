using System;
using System.Collections.Generic;

namespace StaadPro.Interop.Core.Models.Loads.Seismic
{
    /// <summary>Holds the inputs for an existing IS 1893-2016 seismic definition.</summary>
    /// <remarks>Review the defaults and supply values for the acquired model and its current units before applying the definition.</remarks>
    public class IS1893_2016SeismicParameters
    {
        /// <summary>Gets or sets the seismic zone coefficient sent as <c>ZONE</c>.</summary>
        public double Zone { get; set; } = 0.16;

        /// <summary>Gets or sets the response reduction factor sent as <c>RF</c>.</summary>
        public double ResponseReductionFactor { get; set; } = 5.0;

        /// <summary>Gets or sets the importance factor sent as <c>I</c>.</summary>
        public double ImportanceFactor { get; set; } = 1.0;

        /// <summary>Gets or sets the site classification code sent as <c>SS</c>. The documented values are 1 for hard soil, 2 for medium soil and 3 for soft soil.</summary>
        public int SoilType { get; set; } = 2;

        /// <summary>Gets or sets the <c>ST</c> code for the structure type used for period calculation. Use the code table for the selected edition and part.</summary>
        public int StructureType { get; set; } = 1;

        /// <summary>Gets or sets the damping ratio <c>DM</c> as a fraction. The default 0.05 represents five percent.</summary>
        public double Damping { get; set; } = 0.05;

        /// <summary>Gets or sets the fundamental period <c>PX</c> in seconds along X. The default zero uses the native calculation.</summary>
        public double PeriodX { get; set; } = 0.0;

        /// <summary>Gets or sets the fundamental period <c>PZ</c> in seconds along Z. The default zero uses the native calculation.</summary>
        public double PeriodZ { get; set; } = 0.0;

        /// <summary>Gets or sets the depth <c>DT</c> below ground level in current model length units. STAAD gives a supplied <c>GL</c> priority when both are present.</summary>
        public double FoundationDepth { get; set; } = 0.0;

        /// <summary>Gets or sets the ground elevation <c>GL</c> in current model length units along the vertical axis. This coordinate may be signed.</summary>
        public double GroundLevel { get; set; } = 0.0;

        /// <summary>Gets or sets an optional site-specific spectral acceleration coefficient <c>SA</c>. STAAD uses it in place of <c>SS</c> when both are supplied.</summary>
        public double? SpectralAcceleration { get; set; }

        /// <summary>Gets or sets the optional spectral acceleration multiplier <c>DF</c>. STAAD uses it in place of <c>DM</c> when both are supplied.</summary>
        public double? DuctilityFactor { get; set; }

        /// <summary>Gets or sets an optional building height <c>HT</c> in current model length units.</summary>
        public double? Height { get; set; }

        /// <summary>Gets or sets an optional base dimension <c>DX</c> along X at the plinth in current model length units.</summary>
        public double? BaseDimensionX { get; set; }

        /// <summary>Gets or sets an optional base dimension <c>DZ</c> along Z at the plinth in current model length units.</summary>
        public double? BaseDimensionZ { get; set; }

        /// <summary>Creates a dictionary of native keywords for a seismic parameter update.</summary>
        /// <returns>A new case-insensitive dictionary containing the values in dispatch order.</returns>
        /// <remarks>
        /// The common keys are ZONE, RF, I, SS, ST, DM, PX, PZ, DT and GL. Only configured nullable values are added after the common values. Each value retains its supplied units.
        /// STAAD.Pro gives GL priority over DT when both are supplied. The returned dictionary can be inspected or edited independently.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">A supplied number is nonfinite.</exception>
        public Dictionary<string, double> ToParameterDictionary()
        {
            var values = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            SeismicParameterValues.Add(values, "ZONE", Zone, nameof(Zone));
            SeismicParameterValues.Add(values, "RF", ResponseReductionFactor, nameof(ResponseReductionFactor));
            SeismicParameterValues.Add(values, "I", ImportanceFactor, nameof(ImportanceFactor));
            SeismicParameterValues.Add(values, "SS", SoilType, nameof(SoilType));
            SeismicParameterValues.Add(values, "ST", StructureType, nameof(StructureType));
            SeismicParameterValues.Add(values, "DM", Damping, nameof(Damping));
            SeismicParameterValues.Add(values, "PX", PeriodX, nameof(PeriodX));
            SeismicParameterValues.Add(values, "PZ", PeriodZ, nameof(PeriodZ));
            SeismicParameterValues.Add(values, "DT", FoundationDepth, nameof(FoundationDepth));
            SeismicParameterValues.Add(values, "GL", GroundLevel, nameof(GroundLevel));
            SeismicParameterValues.Add(values, "SA", SpectralAcceleration, nameof(SpectralAcceleration));
            SeismicParameterValues.Add(values, "DF", DuctilityFactor, nameof(DuctilityFactor));
            SeismicParameterValues.Add(values, "HT", Height, nameof(Height));
            SeismicParameterValues.Add(values, "DX", BaseDimensionX, nameof(BaseDimensionX));
            SeismicParameterValues.Add(values, "DZ", BaseDimensionZ, nameof(BaseDimensionZ));
            return values;
        }
    }
}
