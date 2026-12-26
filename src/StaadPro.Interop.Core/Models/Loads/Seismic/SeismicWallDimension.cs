namespace StaadPro.Interop.Core.Models.Loads.Seismic;

/// <summary>Stores the length and thickness of a shear wall for an IS 1893-2016 seismic definition.</summary>
/// <remarks>Set both dimensions in the model's input length units. Submission requires finite positive values.</remarks>
public class SeismicWallDimension
{
    /// <summary>Gets or sets the wall length in model input length units.</summary>
    public double Length { get; set; }

    /// <summary>Gets or sets the wall thickness in model input length units.</summary>
    public double Thickness { get; set; }

    /// <summary>Creates an editable wall with both dimensions initially zero.</summary>
    public SeismicWallDimension() { }

    /// <summary>Stores the supplied dimensions for validation when the wall is submitted.</summary>
    /// <param name="length">Finite positive wall length in model input length units.</param>
    /// <param name="thickness">Finite positive wall thickness in the same units.</param>
    public SeismicWallDimension(double length, double thickness)
    {
        Length = length;
        Thickness = thickness;
    }
}
