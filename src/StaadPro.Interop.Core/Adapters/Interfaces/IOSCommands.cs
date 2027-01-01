using StaadPro.Interop.Core.Enums;

namespace StaadPro.Interop.Core.Adapters.Interfaces
{
    /// <summary>Provides guarded commands for configuring analysis in the active STAAD.Pro model.</summary>
    public interface IOSCommands : IOSBase
    {
        /// <summary>Gets the captured native Commands object for advanced, apartment-aware interoperation.</summary>
        /// <remarks>Raw access is outside managed operation validation. Do not use a captured binding after wrapper refresh/disposal.</remarks>
        dynamic ComObject { get; }

        /// <include file="../../Documentation/AnalysisCommandAndReaction.xml" path="doc/members/member[@name='PerformAnalysis']/*" />
        IOSCommands PerformAnalysis(PrintOption printOption);
    }
}
