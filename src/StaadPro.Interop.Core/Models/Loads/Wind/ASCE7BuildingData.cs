using System;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Models.Loads.Wind
{
    /// <summary>Encapsulates building structure parameters for ASCE 7 wind loading in OpenSTAAD.</summary>
    public class ASCE7BuildingData : IASCE7StructureData
    {
        /// <summary>Gets the native ASCE structure classification.</summary>
        public ASCE7StructureType StructureType => ASCE7StructureType.Building;

        /// <summary>Gets or sets the enclosure classification of the building.</summary>
        public BuildingEnclosureClassification EnclosureClassification { get; set; } = BuildingEnclosureClassification.EnclosedBuilding;

        /// <summary>Gets or sets the total height of the building.</summary>
        public double Height { get; set; }

        /// <summary>Gets or sets the building length parallel to the wind direction (L).</summary>
        public double LengthAlongWindDirection { get; set; }

        /// <summary>Gets or sets the building width / length normal to the wind direction (B).</summary>
        public double WidthNormalToWindDirection { get; set; }

        /// <summary>Gets or sets the fundamental natural frequency of the building in Hz.</summary>
        public double NaturalFrequency { get; set; } = 1.0;

        /// <summary>Gets or sets the structural damping ratio as a fraction from zero to one.</summary>
        public double DampingRatio { get; set; } = 0.01;

        /// <summary>Checks the dimensions, dynamic properties and applicable classifications.</summary>
        /// <remarks>Rejects nonfinite numeric values and undefined classifications before native use. Does not certify engineering suitability.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">A scalar or classification is invalid.</exception>
        public void Validate()
        {
            WindInput.Defined(EnclosureClassification, nameof(EnclosureClassification));
            WindInput.Finite(Height, nameof(Height));
            WindInput.Finite(LengthAlongWindDirection, nameof(LengthAlongWindDirection));
            WindInput.Finite(WidthNormalToWindDirection, nameof(WidthNormalToWindDirection));
            WindInput.Finite(NaturalFrequency, nameof(NaturalFrequency));
            WindInput.Finite(DampingRatio, nameof(DampingRatio));
            if (Height <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(Height), "Building height must be strictly positive.");
            }

            if (LengthAlongWindDirection <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(LengthAlongWindDirection), "Building length along wind direction (L) must be strictly positive.");
            }

            if (WidthNormalToWindDirection <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(WidthNormalToWindDirection), "Building width normal to wind direction (B) must be strictly positive.");
            }

            if (NaturalFrequency <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(NaturalFrequency), "Natural frequency must be strictly positive.");
            }

            if (DampingRatio < 0.0 || DampingRatio > 1.0)
            {
                throw new ArgumentOutOfRangeException(nameof(DampingRatio), "Damping ratio must be between 0.0 and 1.0.");
            }
        }

        /// <summary>Builds the seven structure values for an ASCE 7 wind definition.</summary>
        /// <remarks>Dimensions use the selected wind units. Frequency is in Hz and damping is a fraction.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">A value or publication is invalid.</exception>
        /// <param name="publication">Defined ASCE publication controlling edition-specific classification mapping.</param>
        /// <returns>A new array containing the enclosure code, height, length, width, frequency, damping and zero, in that order.</returns>
        /// <exception cref="NotSupportedException">The selected edition predates the partially open classification introduced in 2016.</exception>
        public double[] ToDoubleArray(ASCE7Publication publication)
        {
            WindInput.Defined(publication, nameof(publication));
            Validate();

            double enclosureVal = publication == ASCE7Publication.ASCE7_16
                ? (int)EnclosureClassification
                : EnclosureClassification switch
                {
                    BuildingEnclosureClassification.OpenBuilding => 0,
                    BuildingEnclosureClassification.PartiallyEnclosed => 1,
                    BuildingEnclosureClassification.EnclosedBuilding => 2,
                    _ => throw new NotSupportedException("PartiallyOpen requires ASCE 7-2016.")
                };

            return new double[7]
            {
                enclosureVal,
                Height,
                LengthAlongWindDirection,
                WidthNormalToWindDirection,
                NaturalFrequency,
                DampingRatio,
                0.0
            };
        }
    }
}
