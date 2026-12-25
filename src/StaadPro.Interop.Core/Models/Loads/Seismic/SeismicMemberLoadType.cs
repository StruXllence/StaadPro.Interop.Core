namespace StaadPro.Interop.Core.Models.Loads.Seismic
{
    /// <summary>Selects how a member contributes weight to the seismic definition.</summary>
    public enum SeismicMemberLoadType
    {
        /// <summary>Uniformly distributes the weight intensity over the specified length of the member.</summary>
        Uniform = 1,

        /// <summary>Applies a concentrated weight at one distance from the member start node.</summary>
        Concentrated = 2
    }
}
