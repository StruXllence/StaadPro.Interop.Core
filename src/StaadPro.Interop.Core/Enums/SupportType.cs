namespace StaadPro.Interop.Core.Enums
{
    /// <summary>Identifies an observed native support type.</summary>
    public enum SupportType
    {
        /// <summary>Native general-error result.</summary>
        GeneralError = -1,
        /// <summary>No support is assigned.</summary>
        NoSupport = 0,
        /// <summary>Pinned support.</summary>
        Pinned = 1,
        /// <summary>Fixed support.</summary>
        Fixed = 2,
        /// <summary>Fixed support with releases or springs.</summary>
        FixedBut = 3,
        /// <summary>Enforced support.</summary>
        Enforced = 4,
        /// <summary>Enforced support with releases.</summary>
        EnforcedBut = 5,
        /// <summary>Inclined support.</summary>
        Inclined = 6,
        /// <summary>Elastic footing.</summary>
        ElasticFooting = 7,
        /// <summary>Elastic mat.</summary>
        ElasticMat = 8,
        /// <summary>Plate mat.</summary>
        PlateMat = 9,
        /// <summary>Multilinear spring.</summary>
        MultilinearSpring = 10,
        /// <summary>Generated pinned support.</summary>
        GeneratedPinned = 11,
        /// <summary>Generated fixed support.</summary>
        GeneratedFixed = 12,
        /// <summary>Generated fixed support with releases.</summary>
        GeneratedFixedBut = 13
    }
}
