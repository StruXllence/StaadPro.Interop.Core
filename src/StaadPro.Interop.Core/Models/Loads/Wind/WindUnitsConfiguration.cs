using System;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Models.Loads.Wind
{
    /// <summary>Encapsulates the complete units mapping for wind velocity and geometric dimensions passed to OpenSTAAD.</summary>
    public class WindUnitsConfiguration
    {
        /// <summary>Gets or sets the velocity unit for wind speed (Index 0).</summary>
        public WindVelocityUnit WindSpeedUnit { get; set; } = WindVelocityUnit.Mph;

        /// <summary>Gets or sets the length unit for ground height above sea level (Index 1).</summary>
        public WindLengthUnit HeightAboveSeaLevelUnit { get; set; } = WindLengthUnit.Feet;

        /// <summary>Gets or sets the length unit for escarpment / hill height H (Index 2).</summary>
        public WindLengthUnit EscarpmentHeightUnit { get; set; } = WindLengthUnit.Feet;

        /// <summary>Gets or sets the length unit for escarpment upwind distance Lh (Index 3).</summary>
        public WindLengthUnit EscarpmentLhUnit { get; set; } = WindLengthUnit.Feet;

        /// <summary>Gets or sets the length unit for escarpment crest-to-structure distance x (Index 4).</summary>
        public WindLengthUnit EscarpmentXUnit { get; set; } = WindLengthUnit.Feet;

        /// <summary>Gets or sets the length unit for the structure height (Index 5).</summary>
        public WindLengthUnit StructureHeightUnit { get; set; } = WindLengthUnit.Feet;

        /// <summary>Gets or sets the length unit for the primary structure plan dimension (Length L, Width W, Dim M) (Index 6).</summary>
        public WindLengthUnit StructureDimension1Unit { get; set; } = WindLengthUnit.Feet;

        /// <summary>Gets or sets the length unit for the secondary structure plan dimension (Width B, Depth D', Dim N, Member Diameter) (Index 7).</summary>
        public WindLengthUnit StructureDimension2Unit { get; set; } = WindLengthUnit.Feet;

        /// <summary>Creates a unit configuration with standard Imperial units (mph for speed, feet for all lengths).</summary>
        /// <returns>A new mutable configuration using mph and feet.</returns>
        public static WindUnitsConfiguration CreateImperial() => new();

        /// <summary>Creates a unit configuration with standard Metric units (m/s for speed, meters for all lengths).</summary>
        /// <returns>A new mutable configuration using metres per second and metres.</returns>
        public static WindUnitsConfiguration CreateMetric()
        {
            return new WindUnitsConfiguration
            {
                WindSpeedUnit = WindVelocityUnit.MetersPerSecond,
                HeightAboveSeaLevelUnit = WindLengthUnit.Meters,
                EscarpmentHeightUnit = WindLengthUnit.Meters,
                EscarpmentLhUnit = WindLengthUnit.Meters,
                EscarpmentXUnit = WindLengthUnit.Meters,
                StructureHeightUnit = WindLengthUnit.Meters,
                StructureDimension1Unit = WindLengthUnit.Meters,
                StructureDimension2Unit = WindLengthUnit.Meters
            };
        }

        internal void Validate()
        {
            WindInput.Defined(WindSpeedUnit, nameof(WindSpeedUnit));
            WindInput.Defined(HeightAboveSeaLevelUnit, nameof(HeightAboveSeaLevelUnit));
            WindInput.Defined(EscarpmentHeightUnit, nameof(EscarpmentHeightUnit));
            WindInput.Defined(EscarpmentLhUnit, nameof(EscarpmentLhUnit));
            WindInput.Defined(EscarpmentXUnit, nameof(EscarpmentXUnit));
            WindInput.Defined(StructureHeightUnit, nameof(StructureHeightUnit));
            WindInput.Defined(StructureDimension1Unit, nameof(StructureDimension1Unit));
            WindInput.Defined(StructureDimension2Unit, nameof(StructureDimension2Unit));
        }

        /// <summary>Marshals the units configuration into the exact 8-element integer array expected by OpenSTAAD COM.</summary>
        /// <returns>Codes for speed, ground elevation, H, Lh, x, structure height and the two plan dimensions, in that order.</returns>
        /// <exception cref="ArgumentOutOfRangeException">A unit code is undefined.</exception>
        public int[] ToIntArray()
        {
            Validate();
            return new int[8]
            {
                (int)WindSpeedUnit,
                (int)HeightAboveSeaLevelUnit,
                (int)EscarpmentHeightUnit,
                (int)EscarpmentLhUnit,
                (int)EscarpmentXUnit,
                (int)StructureHeightUnit,
                (int)StructureDimension1Unit,
                (int)StructureDimension2Unit
            };
        }
    }
}
