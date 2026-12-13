namespace StaadPro.Interop.Core.Enums
{
    /// <summary>Identifies a member load's local, global or projected direction in OpenSTAAD.</summary>
    /// <remarks>OpenSTAAD uses codes 1 through 6 for local and global axes. Codes 7 through 9 identify projected directions when reported.</remarks>
    public enum LoadDirection
    {
        /// <summary>The member's local X axis.</summary>
        LocalX = 1,

        /// <summary>The member's local Y axis.</summary>
        LocalY = 2,

        /// <summary>The member's local Z axis.</summary>
        LocalZ = 3,

        /// <summary>The model's global X axis.</summary>
        GlobalX = 4,

        /// <summary>The model's global Y axis.</summary>
        GlobalY = 5,

        /// <summary>The model's global Z axis.</summary>
        GlobalZ = 6,

        /// <summary>The projected global X direction for loads that support projection.</summary>
        ProjectedX = 7,

        /// <summary>The projected global Y direction for loads that support projection.</summary>
        ProjectedY = 8,

        /// <summary>The projected global Z direction for loads that support projection.</summary>
        ProjectedZ = 9
    }
}
