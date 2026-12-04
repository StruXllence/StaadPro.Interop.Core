namespace StaadPro.Interop.Core.Models
{
    /// <summary>Reports the index and virtual node numbering for a generated circular boundary.</summary>
    public readonly struct CircularRegionResult
    {
        internal CircularRegionResult(int regionId, int idLastUsedNode)
        {
            RegionId = regionId;
            IdLastUsedNode = idLastUsedNode;
        }

        /// <summary>Gets the zero-based native region index, or -1 on rejection.</summary>
        public int RegionId { get; }

        /// <summary>Gets the last generated boundary number, including when STAAD rejects the region. No analytical nodes were reserved.</summary>
        public int IdLastUsedNode { get; }
    }
}
