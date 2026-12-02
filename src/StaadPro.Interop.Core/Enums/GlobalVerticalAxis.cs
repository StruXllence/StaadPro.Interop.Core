using System.ComponentModel;

namespace StaadPro.Interop.Core.Enums
{
    /// <summary>Identifies the global vertical axis of the active STAAD model.</summary>
    public enum GlobalVerticalAxis
    {
        /// <summary>Global Y is upward.</summary>
        [Description("Global Y axis upwards")]
        Y = 0,

        /// <summary>Global Z is upward.</summary>
        [Description("Global Z axis upwards")]
        Z = 1
    }
}
