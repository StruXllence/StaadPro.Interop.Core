namespace StaadPro.Interop.Core.Models.Loads.Seismic;

/// <summary>Identifies the global direction of shear walls in an IS 1893-2016 seismic definition.</summary>
public enum SeismicWallDirection
{
    /// <summary>Global X direction. OpenSTAAD receives the text X.</summary>
    X = 0,

    /// <summary>Global Z direction. OpenSTAAD receives the text Z.</summary>
    Z = 1
}
