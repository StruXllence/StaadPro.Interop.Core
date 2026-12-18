namespace StaadPro.Interop.Core.Enums
{
    /// <summary>Identifies the direction code submitted with a support settlement.</summary>
    /// <remarks>OpenSTAAD documents codes 1 through 3 for global translations. The rotation codes are preserved for compatible native versions.</remarks>
    public enum SettlementDirection
    {
        /// <summary>Translation along global X (code 1).</summary>
        Fx = 1,

        /// <summary>Translation along global Y (code 2).</summary>
        Fy = 2,

        /// <summary>Translation along global Z (code 3).</summary>
        Fz = 3,

        /// <summary>Rotation about global X (code 4).</summary>
        Mx = 4,

        /// <summary>Rotation about global Y (code 5).</summary>
        My = 5,

        /// <summary>Rotation about global Z (code 6).</summary>
        Mz = 6
    }
}
