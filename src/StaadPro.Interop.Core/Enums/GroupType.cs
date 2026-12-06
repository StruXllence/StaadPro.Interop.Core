namespace StaadPro.Interop.Core.Enums
{
    /// <summary>Selects the native OpenSTAAD group inventory.</summary>
    public enum GroupType
    {
        /// <summary>Node groups.</summary>
        Nodes = 1,
        /// <summary>Beam member groups.</summary>
        Beams = 2,
        /// <summary>Plate groups.</summary>
        Plates = 3,
        /// <summary>Solid groups.</summary>
        Solids = 4,
        /// <summary>Groups that may contain members, plates and solids.</summary>
        Geometry = 5,
        /// <summary>Floor beam groups.</summary>
        Floor = 6
    }
}
