using System;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Models.Loads.Wind
{
    /// <summary>Encapsulates parameters for computing the wall wind pressure profile for ASCE 7-2016 in OpenSTAAD.</summary>
    public class ASCE72016WallWindPressureProfileParameters
    {
        /// <summary>Gets or sets the positive basic wind speed in the selected velocity unit. Defaults to 85 mph.</summary>
        public double WindSpeed { get; set; } = 85.0;

        /// <summary>Gets or sets the nonnegative ground elevation in the selected elevation unit. Defaults to zero. OpenSTAAD uses it to evaluate the Ke factor.</summary>
        public double HeightAboveSeaLevel { get; set; }

        /// <summary>Gets or sets the building classification or risk category.</summary>
        public ASCE7BuildingClassification BuildingClassification { get; set; } = ASCE7BuildingClassification.CategoryII;

        /// <summary>Gets the classification of the supplied structure, or Building when the structure is missing.</summary>
        public ASCE7StructureType StructureType => StructureData?.StructureType ?? ASCE7StructureType.Building;

        /// <summary>Gets or sets the terrain exposure category.</summary>
        public ASCE7ExposureCategory ExposureCategory { get; set; } = ASCE7ExposureCategory.ExposureB;

        /// <summary>Gets or sets whether topographic speed-up over hills or escarpments is considered.</summary>
        public bool ConsiderEscarpment { get; set; }

        /// <summary>Gets or sets the speed and length units. Defaults to mph and feet. Changing units leaves the numeric inputs as supplied.</summary>
        public WindUnitsConfiguration Units { get; set; } = WindUnitsConfiguration.CreateImperial();

        /// <summary>Gets or sets the topographic hill / escarpment data.</summary>
        public WindEscarpmentData EscarpmentData { get; set; } = new WindEscarpmentData();

        /// <summary>Gets or sets the structure-specific dimensions and dynamic parameters. Supply dimensions before requesting a profile.</summary>
        public IASCE7StructureData StructureData { get; set; } = new ASCE7BuildingData();

        /// <summary>Gets or sets the building wall orientation (Windward, Leeward, SideWall).</summary>
        public ASCE7WallType WallType { get; set; } = ASCE7WallType.Windward;

        /// <summary>Checks the required profile inputs and validates the configured units and structure.</summary>
        /// <exception cref="ArgumentNullException">The units, topography or structure configuration is missing.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A code is undefined, a number is nonfinite or a value is outside its range.</exception>
        public void Validate()
        {
            WindInput.Finite(WindSpeed, nameof(WindSpeed));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(WindSpeed, nameof(WindSpeed));
            WindInput.Finite(HeightAboveSeaLevel, nameof(HeightAboveSeaLevel));
            ArgumentOutOfRangeException.ThrowIfNegative(HeightAboveSeaLevel, nameof(HeightAboveSeaLevel));
            WindInput.Defined(BuildingClassification, nameof(BuildingClassification));
            WindInput.Defined(ExposureCategory, nameof(ExposureCategory));
            WindInput.Defined(WallType, nameof(WallType));
            ArgumentNullException.ThrowIfNull(Units);
            ArgumentNullException.ThrowIfNull(EscarpmentData);
            ArgumentNullException.ThrowIfNull(StructureData);
            Units.Validate();
            EscarpmentData.Validate();
            StructureData.Validate();
        }
    }
}
