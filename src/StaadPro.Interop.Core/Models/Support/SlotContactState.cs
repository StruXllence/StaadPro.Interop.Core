namespace StaadPro.Interop.Core.Models.Support
{
    /// <summary>Identifies which stop is engaged along a sliding support's global axis.</summary>
    public enum SlotContactState
    {
        /// <summary>Neither stop is engaged.</summary>
        Open = 0,

        /// <summary>The stop in the negative direction is engaged.</summary>
        Negative = 1,

        /// <summary>The stop in the positive direction is engaged.</summary>
        Positive = 2
    }
}
