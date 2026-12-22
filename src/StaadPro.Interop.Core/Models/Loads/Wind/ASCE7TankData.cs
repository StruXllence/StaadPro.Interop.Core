using System;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Models.Loads.Wind
{
    /// <summary>Encapsulates chimney, tank, and silo structure parameters for ASCE 7 wind loading in OpenSTAAD.</summary>
    public class ASCE7TankData : IASCE7StructureData
    {
        /// <summary>Gets the native ASCE structure classification.</summary>
        public ASCE7StructureType StructureType => ASCE7StructureType.ChimneyOrTank;

        /// <summary>Gets or sets the horizontal cross-section type of the tank or chimney.</summary>
        public TankCrossSectionType CrossSectionType { get; set; } = TankCrossSectionType.RoundAxisymmetric;

        /// <summary>Gets or sets the total height of the tank or chimney (H).</summary>
        public double Height { get; set; }

        /// <summary>Gets or sets the least horizontal dimension or diameter of the tank/chimney (W).</summary>
        public double LeastHorizontalDimension { get; set; }

        /// <summary>Gets or sets the depth of protruding elements such as spoilers, ribs, and ladders (D').</summary>
        public double DepthOfProtrudingElements { get; set; }

        /// <summary>Gets or sets the fundamental natural frequency of the structure in Hz.</summary>
        public double NaturalFrequency { get; set; } = 1.0;

        /// <summary>Gets or sets the structural damping ratio as a fraction from zero to one.</summary>
        public double DampingRatio { get; set; } = 0.01;

        /// <summary>Checks the dimensions, dynamic properties and applicable classifications.</summary>
        /// <remarks>Rejects nonfinite numeric values and undefined classifications before native use. Does not certify engineering suitability.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">A scalar or classification is invalid.</exception>
        public void Validate()
        {
            WindInput.Defined(CrossSectionType, nameof(CrossSectionType));
            WindInput.Finite(Height, nameof(Height));
            WindInput.Finite(LeastHorizontalDimension, nameof(LeastHorizontalDimension));
            WindInput.Finite(DepthOfProtrudingElements, nameof(DepthOfProtrudingElements));
            WindInput.Finite(NaturalFrequency, nameof(NaturalFrequency));
            WindInput.Finite(DampingRatio, nameof(DampingRatio));
            if (Height <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(Height), "Tank height must be strictly positive.");
            }

            if (LeastHorizontalDimension <= 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(LeastHorizontalDimension), "Tank least horizontal dimension (W) must be strictly positive.");
            }

            if (DepthOfProtrudingElements < 0.0)
            {
                throw new ArgumentOutOfRangeException(nameof(DepthOfProtrudingElements), "Depth of protruding elements (D') cannot be negative.");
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
        /// <returns>A new array containing the cross-section code, height, least horizontal dimension, protrusion depth, frequency, damping and zero, in that order.</returns>
        public double[] ToDoubleArray(ASCE7Publication publication)
        {
            WindInput.Defined(publication, nameof(publication));
            Validate();

            double typeVal = publication == ASCE7Publication.ASCE7_16
                ? (int)CrossSectionType
                : CrossSectionType switch
                {
                    TankCrossSectionType.Square => 0,
                    TankCrossSectionType.SquareDiagonal => 1,
                    TankCrossSectionType.Hexagonal or TankCrossSectionType.OctagonalNonAxisymmetric
                        or TankCrossSectionType.OctagonalAxisymmetric => 2,
                    TankCrossSectionType.RoundNonAxisymmetric or TankCrossSectionType.RoundAxisymmetric => 3,
                    _ => throw new ArgumentOutOfRangeException(nameof(CrossSectionType))
                };

            return new double[7]
            {
                typeVal,
                Height,
                LeastHorizontalDimension,
                DepthOfProtrudingElements,
                NaturalFrequency,
                DampingRatio,
                0.0
            };
        }
    }
}
