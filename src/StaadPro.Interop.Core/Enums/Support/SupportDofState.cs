namespace StaadPro.Interop.Core.Enums.Support
{
    /// <summary>Identifies the observed OpenSTAAD state of one support degree of freedom.</summary>
    public enum SupportDofState
    {
        /// <summary>Elastic restraint with a separate spring stiffness.</summary>
        Spring = -1,

        /// <summary>Fixed degree of freedom.</summary>
        Fixed = 0,

        /// <summary>Released degree of freedom.</summary>
        Released = 1
    }
}
