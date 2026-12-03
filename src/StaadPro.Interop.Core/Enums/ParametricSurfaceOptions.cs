namespace StaadPro.Interop.Core.Enums
{
    /// <summary>Classifies a parametric surface.</summary>
    public enum SurfaceType
    {
        /// <summary>Leaves the classification unspecified.</summary>
        None = 0,
        /// <summary>Classifies the surface as a wall.</summary>
        Wall = 1,
        /// <summary>Classifies the surface as a slab.</summary>
        Slab = 2
    }

    /// <summary>Controls automatic generation of boundary and density objects.</summary>
    public enum AutoGenerate
    {
        /// <summary>Uses manual boundary and density configuration.</summary>
        No = 0,
        /// <summary>Allows automatic boundary and density configuration.</summary>
        Yes = 1
    }
}
