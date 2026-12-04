namespace StaadPro.Interop.Core.Enums
{
    /// <summary>Specifies how OpenSTAAD treats a polygon inside a parametric surface.</summary>
    public enum RegionType
    {
        /// <summary>Defines a region where the mesh may be refined.</summary>
        Region = 0,

        /// <summary>Defines an opening in the surface mesh.</summary>
        Opening = 1
    }
}
