using System;
using StaadPro.Interop.Core.Adapters.Interfaces;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Enums.AnalysisCommands;
using StaadPro.Interop.Core.Models;
namespace StaadPro.Interop.Core.Adapters.Models
{
    /// <summary>Captures the native Commands binding for guarded analysis command configuration.</summary>
    public sealed class OSCommandsAdapter : OSBaseAdapter, IOSCommands
    {
        /// <summary>Captures the native Commands object from the supplied wrapper.</summary>
        /// <param name="wrapper">The wrapper exposing the required native binding.</param>
        /// <exception cref="ArgumentNullException">The wrapper is null.</exception>
        /// <exception cref="ArgumentException">The native Commands binding is unavailable.</exception>
        public OSCommandsAdapter(OpenStaadWrapper wrapper) : base(wrapper)
        {
            ComObject = (object)wrapper.RawCommands ?? throw new ArgumentException("The Commands binding is unavailable.", nameof(wrapper));
        }
        /// <summary>Gets the native object captured when this adapter was constructed.</summary>
        public dynamic ComObject { get; }

        /// <include file="../../Documentation/AnalysisCommandAndReaction.xml" path="doc/members/member[@name='PerformAnalysis']/*" />
        public IOSCommands PerformAnalysis(PrintOption printOption) =>
            Wrapper.UseCommandsBinding(this, wrapper =>
            {
                ValidatePrintOption(printOption);
                wrapper.RawCommands.PerformAnalysis((int)printOption);
                return this;
            });

        /// <include file="../../Documentation/AnalysisCommandAndReaction.xml" path="doc/members/member[@name='PerformPDeltaAnalysisNoConverge']/*" />
        public IOSCommands PerformPDeltaAnalysisNoConverge(int numberOfIterations, PrintOption printOption) =>
            Wrapper.UseCommandsBinding(this, wrapper =>
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(numberOfIterations);
                ValidatePrintOption(printOption);
                wrapper.RawCommands.PerformPDeltaAnalysisNoConverge(numberOfIterations, (int)printOption);
                return this;
            });

        /// <include file="../../Documentation/AnalysisCommandAndReaction.xml" path="doc/members/member[@name='PerformPDeltaAnalysisEx']/*" />
        public IOSCommands PerformPDeltaAnalysisEx(int numberOfIterations, PrintOption printOption,
            PDeltaDisplacementEffect displacementEffect, bool includeGeometricStiffness) =>
            Wrapper.UseCommandsBinding(this, wrapper =>
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(numberOfIterations);
                ValidatePrintOption(printOption);
                if (!Enum.IsDefined(displacementEffect))
                    throw new ArgumentOutOfRangeException(nameof(displacementEffect));
                wrapper.RawCommands.PerformPDeltaAnalysisEx(numberOfIterations, (int)printOption,
                    (int)displacementEffect, (short)(includeGeometricStiffness ? 1 : 0));
                return this;
            });

        private static void ValidatePrintOption(PrintOption printOption)
        {
            if (!Enum.IsDefined(printOption))
                throw new ArgumentOutOfRangeException(nameof(printOption));
        }
    }
}
