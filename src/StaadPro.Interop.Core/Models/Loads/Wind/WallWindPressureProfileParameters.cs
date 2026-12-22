using System;
using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Models.Loads.Wind
{
    /// <summary>Encapsulates parameters for computing the wall wind pressure profile for pre-2016 ASCE 7 codes in OpenSTAAD.</summary>
    public class WallWindPressureProfileParameters
    {
        /// <summary>Gets or sets the pre-2016 ASCE 7 loading code.</summary>
        public ASCE7LoadingCode LoadingCode { get; set; } = ASCE7LoadingCode.ASCE7_2005_2010;

        /// <summary>Gets or sets the positive basic wind speed in the selected velocity unit. The default is 85 mph.</summary>
        public double WindSpeed { get; set; } = 85.0;

        /// <summary>Gets or sets the building classification or risk category.</summary>
        public ASCE7BuildingClassification BuildingClassification { get; set; } = ASCE7BuildingClassification.CategoryII;

        /// <summary>Gets the structure type from the supplied geometry, or Building if the geometry is missing.</summary>
        public ASCE7StructureType StructureType => StructureData?.StructureType ?? ASCE7StructureType.Building;

        /// <summary>Gets or sets the terrain exposure category.</summary>
        public ASCE7ExposureCategory ExposureCategory { get; set; } = ASCE7ExposureCategory.ExposureB;

        /// <summary>Gets or sets whether topographic speed-up over hills or escarpments is considered.</summary>
        public bool ConsiderEscarpment { get; set; }

        /// <summary>Gets or sets the speed and length units. Defaults to mph and feet. Changing units does not convert values.</summary>
        public WindUnitsConfiguration Units { get; set; } = WindUnitsConfiguration.CreateImperial();

        /// <summary>Gets or sets the topographic hill / escarpment data.</summary>
        public WindEscarpmentData EscarpmentData { get; set; } = new WindEscarpmentData();

        /// <summary>Gets or sets the structure-specific geometry and dynamic parameters.</summary>
        public IASCE7StructureData StructureData { get; set; } = new ASCE7BuildingData();

        /// <summary>Gets or sets the building wall orientation (Windward, Leeward, SideWall).</summary>
        public ASCE7WallType WallType { get; set; } = ASCE7WallType.Windward;

        /// <summary>Checks required inputs, units, numeric ranges and structure data before use.</summary>
        /// <remarks>The adapter checks the seven structure values when it converts the selected geometry.</remarks>
        /// <exception cref="ArgumentNullException">A required configuration or the structure data is missing.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An input is nonfinite, outside its range or an undefined enumeration value.</exception>
        public void Validate()
        {
            WindInput.Defined(LoadingCode, nameof(LoadingCode));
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
