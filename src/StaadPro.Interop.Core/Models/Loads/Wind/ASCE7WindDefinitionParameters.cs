using System;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Models.Loads.Wind
{
    /// <summary>Encapsulates the complete set of parameters required to generate an ASCE 7 wind definition via OpenSTAAD.</summary>
    public class ASCE7WindDefinitionParameters
    {
        /// <summary>Gets or sets the positive wind definition type number. Defaults to 1.</summary>
        public int TypeNumber { get; set; } = 1;

        /// <summary>Gets or sets the ASCE 7 publication code (ASCE 7-95, 7-02, 7-05/10, 7-16).</summary>
        public ASCE7Publication Publication { get; set; } = ASCE7Publication.ASCE7_16;

        /// <summary>Gets or sets the positive basic wind speed in the selected velocity unit. The default is 85 mph.</summary>
        public double WindSpeed { get; set; } = 85.0;

        /// <summary>Gets or sets the ground elevation for the ASCE 7-2016 Ke factor. Use zero for earlier editions.</summary>
        public double HeightAboveSeaLevel { get; set; }

        /// <summary>Gets or sets the building classification or risk category.</summary>
        public ASCE7BuildingClassification BuildingClassification { get; set; } = ASCE7BuildingClassification.CategoryII;

        /// <summary>Gets or sets the exposure category (Exposure A, B, C, or D).</summary>
        public ASCE7ExposureCategory ExposureCategory { get; set; } = ASCE7ExposureCategory.ExposureB;

        /// <summary>Gets or sets whether topographic speed-up effects over hills or escarpments are considered.</summary>
        public bool ConsiderEscarpment { get; set; }

        /// <summary>Gets or sets the building wall orientation to generate wind load on (Windward, Leeward, or SideWall).</summary>
        public ASCE7WallType WallType { get; set; } = ASCE7WallType.Windward;

        /// <summary>Gets or sets whether the structure is dynamically flexible (true) or rigid (false).</summary>
        public bool IsFlexible { get; set; }

        /// <summary>Gets or sets the topographic escarpment / hill parameters.</summary>
        public WindEscarpmentData EscarpmentData { get; set; } = new WindEscarpmentData();

        /// <summary>Gets or sets the structure-specific geometry and dynamic properties (Building, Tank, Sign, Tower).</summary>
        public IASCE7StructureData StructureData { get; set; } = new ASCE7BuildingData();

        /// <summary>Gets or sets the speed and length units. Defaults to mph and feet. Changing units does not convert values.</summary>
        public WindUnitsConfiguration Units { get; set; } = WindUnitsConfiguration.CreateImperial();

        /// <summary>Gets or sets the factor calculation flags and overrides (Kz, Kzt, I, Kd, Ke, G, Cp, Gcpi).</summary>
        public WindFactorsConfiguration Factors { get; set; } = new WindFactorsConfiguration();

        /// <summary>Checks required inputs, units, numeric ranges and structure data before use.</summary>
        /// <remarks>The adapter checks the seven structure values when it converts the selected geometry.</remarks>
        /// <exception cref="ArgumentNullException">A required configuration or the structure data is missing.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An input is nonfinite, outside its range or an undefined enumeration value.</exception>
        public void Validate()
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(TypeNumber, nameof(TypeNumber));
            WindInput.Defined(Publication, nameof(Publication));
            WindInput.Finite(HeightAboveSeaLevel, nameof(HeightAboveSeaLevel));
            ArgumentOutOfRangeException.ThrowIfNegative(HeightAboveSeaLevel, nameof(HeightAboveSeaLevel));
            if (Publication != ASCE7Publication.ASCE7_16 && HeightAboveSeaLevel != 0)
                throw new ArgumentOutOfRangeException(nameof(HeightAboveSeaLevel), "Use zero elevation for editions before ASCE 7-2016.");
            ArgumentNullException.ThrowIfNull(Factors);
            Factors.Validate();
            WindInput.Finite(WindSpeed, nameof(WindSpeed));
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(WindSpeed, nameof(WindSpeed));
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
