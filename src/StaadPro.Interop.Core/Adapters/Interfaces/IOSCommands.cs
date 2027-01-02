using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Enums.AnalysisCommands;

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

        /// <include file="../../Documentation/AnalysisCommandAndReaction.xml" path="doc/members/member[@name='PerformPDeltaAnalysisNoConverge']/*" />
        IOSCommands PerformPDeltaAnalysisNoConverge(int numberOfIterations, PrintOption printOption);

        /// <include file="../../Documentation/AnalysisCommandAndReaction.xml" path="doc/members/member[@name='PerformPDeltaAnalysisEx']/*" />
        IOSCommands PerformPDeltaAnalysisEx(int numberOfIterations, PrintOption printOption,
            PDeltaDisplacementEffect displacementEffect, bool includeGeometricStiffness);
    }
}
