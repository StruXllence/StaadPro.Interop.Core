![StaadPro.Interop.Core](https://raw.githubusercontent.com/StruXllence/StaadPro.Interop.Core/staadpro-interop-core/docs/images/logo-with-text-core-400.png)

# StaadPro.Interop.Core

[![Build and Test Core](https://github.com/StruXllence/StaadPro.Interop.Core/actions/workflows/build-and-test.yml/badge.svg?branch=staadpro-interop-core)](https://github.com/StruXllence/StaadPro.Interop.Core/actions/workflows/build-and-test.yml?query=branch%3Astaadpro-interop-core) [![NuGet latest preview](https://img.shields.io/nuget/vpre/StaadPro.Interop.Core?style=flat-square&label=nuget&color=F78C1E)](https://www.nuget.org/packages/StaadPro.Interop.Core) [![License: Apache 2.0](https://img.shields.io/badge/License-Apache%202.0-007EC6?style=flat-square)](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/LICENSE) [![.NET 9.0 Windows](https://img.shields.io/badge/.NET-9.0%20Windows-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Installation.md)

**More from StruXllence**

[![Draftzy](https://img.shields.io/badge/Draftzy-CAD-2563EB?style=flat-square)](https://struxllence.com/apps/windows/draftzy/) [![DiskContour](https://img.shields.io/badge/DiskContour-Storage%20analyzer-087E8B?style=flat-square)](https://struxllence.com/software/#diskcontour) [![Typluency](https://img.shields.io/badge/Typluency-Typing%20tutor-6D28D9?style=flat-square)](https://struxllence.com/apps/windows/typluency/)

Explore [ReInventCapture](https://struxllence.com/apps/windows/reinventcapture/), whose Windows installer is pending, and follow [ReInventAudio](https://struxllence.com/software/#reinventaudio) and [ReInventVideo](https://struxllence.com/software/#reinventvideo) in development. [Windows software catalog](https://struxllence.com/software/).

**Automate Bentley STAAD.Pro from C# on Windows.** Attach to an OpenSTAAD session, read or edit analytical geometry, work with load cases, and retrieve analysis results through typed APIs with XML IntelliSense.

The package ships a `net9.0-windows` assembly. The installed-package checks also cover `net10.0-windows` consumers. Running OpenSTAAD calls requires a separately installed and licensed STAAD.Pro. For .NET Framework 4.8.1, use [StaadPro.Interop](https://github.com/StruXllence/StaadPro.Interop).

[NuGet](https://www.nuget.org/packages/StaadPro.Interop.Core) · [Quick start](#connect-to-staadpro-from-c) · [Release notes](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Release-Notes.md) · [Report an issue](https://github.com/StruXllence/StaadPro.Interop.Core/issues/new/choose)

## Install the OpenSTAAD C# package

Set your project target to `net10.0-windows` or `net9.0-windows`. Replace `YourApp.csproj` with your project file and install the latest public preview.

~~~powershell
dotnet add ./YourApp.csproj package StaadPro.Interop.Core --prerelease --source https://api.nuget.org/v3/index.json
~~~
In Visual Studio's NuGet Package Manager, enable **Include prerelease** and search for **StaadPro.Interop.Core**. Use an STA entry point for native automation. See the [installation guide](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Installation.md) for exact-version and local-feed instructions.

## Connect to STAAD.Pro from C#

Open an analytical model in STAAD.Pro. In a Windows console project, use this STA entry point to print the open model path and analytical node count.

~~~csharp
using System;
using System.Linq;
using StaadPro.Interop.Core.Services;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        using var wrapper = OpenStaadWrapperProvider.GetRunning();
        if (wrapper?.Geometry == null)
        {
            Console.WriteLine("Open a STAAD.Pro analytical model, then retry.");
            return;
        }

        var path = wrapper.Root.GetStaadFileFullPath();
        if (string.IsNullOrWhiteSpace(path))
        {
            Console.WriteLine("The STAAD.Pro session has no open model.");
            return;
        }

        Console.WriteLine(path);
        Console.WriteLine(wrapper.Geometry.GetAllNodesList().Count() + " analytical nodes");
    }
}
~~~

`GetRunning()` attaches to a running session. Use `Acquire(path)` when you need to select a specific model and inspect the acquisition outcome and diagnostics. Create, use and dispose the wrapper on the same STA thread. [Session and model acquisition](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Wrapper-Foundation.md).

## Version 1.0.0-preview.20270102

Use `PerformPDeltaAnalysisNoConverge` to add the fixed-iteration small-delta command, or `PerformPDeltaAnalysisEx` to choose the displacement effect and geometric stiffness. [P-Delta analysis commands](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Root-Analysis.md#configure-a-p-delta-analysis).

## Version 1.0.0-preview.20270101

Use `wrapper.Commands.PerformAnalysis` to add a first-order elastic analysis command with a print option. Use `TryGetSupportReactions` to read global reactions and handle an unavailable result. [Analysis commands](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Root-Analysis.md#configure-a-first-order-analysis) · [Support reactions](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Support-Reactions-and-Static-Checks.md#try-to-read-support-reactions)

## Version 1.0.0-preview.20261231

Use `DeleteDirectAnalysisDefinitionParameter` to remove FLEX or AXIAL settings. Use `DeleteDirectAnalysisDefinition` to remove the entire definition. [Direct Analysis deletion examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#remove-direct-analysis-parameters-or-the-definition).

## Version 1.0.0-preview.20261230

Use `AddDirectAnalysisAxialParameter` with member IDs or submit FLEX and AXIAL settings through `AddDirectAnalysisDefinitionParameter(DirectAnalysisParameters)`. [Direct Analysis examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#submit-axial-and-typed-direct-analysis-requests).

## Version 1.0.0-preview.20261228

Use `AddDirectAnalysisDefinitionParameter` with `Beam` instances or `AddDirectAnalysisFlexParameter` with analytical member IDs. [Direct Analysis examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#set-direct-analysis-parameters-for-beams).

## Version 1.0.0-preview.20261227

Use the array overload of `AddResponseSpectrumLoadEx` to add a generated or custom spectrum to the active load case. Use `AddDirectAnalysisDefinitionParameter` with analytical member IDs to add FLEX or AXIAL settings. [Load examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#submit-spectrum-arrays-and-direct-analysis-parameters).

## Version 1.0.0-preview.20261226

Use `AddSeismicDefMemberWeight` with `Beam` instances or call `AddSeismicDefMemberUniformWeight` with member IDs to apply a full-length uniform weight by default. [Seismic member weight examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#add-seismic-member-weight-from-beams-or-with-uniform-defaults).

## Version 1.0.0-preview.20261225

Use `AddSeismicDefJointWeight` for a single node and `AddSeismicDefMemberWeight` for uniform or concentrated weights on selected analytical members. [Seismic weight examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#add-seismic-weight-to-one-node-or-a-member-selection).

## Version 1.0.0-preview.20261224.1

Use either `AddSeismicDefJointWeight` overload to add the same joint weight to selected analytical nodes in an existing seismic definition. Supply node numbers or `Node` instances. [Joint weight examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#add-joint-weight-to-a-seismic-definition).

## Version 1.0.0-preview.20261224

Use the typed `ModifySeismicDefinitionParams` overload to update an existing IBC seismic definition, and `AddSeismicDefSelfWeight` to add the structure's self-weight with a configurable factor. [Seismic definition examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#update-ibc-seismic-parameters).

## Version 1.0.0-preview.20261223.3

Use the typed `ModifySeismicDefinitionParams` overloads for IS 1893-2016 and IS 1893-2002/2005 definitions. The overloads send each model's parameters through the validated seismic batch update. [IS 1893 parameter examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#update-is-1893-seismic-parameters).

## Version 1.0.0-preview.20261223.2

Added `ModifySeismicDefinitionParams` for ordered batch updates of an existing seismic definition. Added `StaadInput.CalculateAxialStopArea` to calculate the auxiliary member area for an elastic sliding stop. [Seismic batch updates](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#update-a-batch-of-seismic-parameters) · [Elastic stop area](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Incidence.md#calculate-an-elastic-stops-auxiliary-member-area).

## Version 1.0.0-preview.20261223

Use `ComputeWallWindPressureProfileASCE72016` to calculate the point count for an ASCE 7-2016 wall profile with explicit wind speed and ground elevation. Use `AddSeismicDefinition` with a typed definition code and an optional accidental torsion flag. [Load definition examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#asce-7-2016-wall-pressure-profiles).

## Version 1.0.0-preview.20261222.4

Use `AddWindDefinitionASCE7Parameters` to define ASCE 7 wind inputs with explicit units and optional factor overrides. Use `ComputeWallWindPressureProfile` to get the number of pressure points for a pre-2016 loading code. [ASCE 7 wind examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#asce-7-wind-inputs).

## Version 1.0.0-preview.20261222.3

Use `DeleteWindDefinition` with a positive type number to remove one wind definition. Use `DeleteAllWindDefinitions` for all definitions. Check the returned status before saving the model. [Wind definition deletion](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#delete-wind-definitions).

## Version 1.0.0-preview.20261222.2

Added `AddWindIntensity` for ordered `WindIntensityPair` values and `StaadInput.FormatMultilinearSpringPoint` for an elastic sliding stop's breakpoint. [Wind intensity profiles](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#add-wind-pressures-at-multiple-heights) · [Multilinear springs](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Incidence.md#format-a-multilinear-spring-point).

## Version 1.0.0-preview.20261222.1

Added `AddWindIntensity` for matching sequences of wind pressures and heights. Added `StaadInput.FormatSupportDisplacement` for the signed clearance of a rigid sliding stop. [Wind intensity profiles](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#add-wind-pressures-at-multiple-heights) · [Sliding support input](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Incidence.md#open-state-sliding-supports).

## Version 1.0.0-preview.20261222

Use `AddWindExposure` with a single analytical node number and `AddWindIntensity` with one pressure and height pair in an existing wind definition. Both calls return the OpenSTAAD status. [Wind definition examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#add-wind-intensity-at-a-height).

## Version 1.0.0-preview.20261221.2

`AddWindExposure` assigns an exposure factor to selected analytical nodes in an existing wind definition. Supply node numbers or `Node` records and check the returned OpenSTAAD status. [Assign wind exposure](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#assign-wind-exposure).

## Version 1.0.0-preview.20261221.1

Added `AddWindDefinition` to register a named wind definition and return the native status. Added `StaadInput.FormatLinearSupport` for a node number and a typed fixed-but definition. [Wind definitions](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md#add-a-wind-definition) · [Support formatting](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Incidence.md#open-state-sliding-supports).

## Version 1.0.0-preview.20261221

Added `AddSupportSettlement` for a sequence of `Node` records. The adapter snapshots node IDs before activating the case and submits a single native assignment. Added a typed `SlotBaseRestraints.FromFixedBut` overload that imports a `FixedButSupportDefinition` directly at the supplied node. [Support settlement](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Case-Metadata.md#assign-support-settlement-to-a-node-selection) · [Fixed-but restraints](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Incidence.md#open-state-sliding-supports).

## Version 1.0.0-preview.20261218.3

`AddSupportSettlement` accepts a single `Node` or a sequence of node numbers. Pass a primary or reference load case and one signed settlement to apply to the selection. [Support settlement](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Case-Metadata.md#assign-support-settlement-to-a-node-selection).

## Version 1.0.0-preview.20261218.2

`AddAxialThermalGradientTo` accepts the thread-count signature and applies one uniform temperature load on the owning COM thread. `AddSupportSettlement` applies a displacement to one analytical node in a primary or reference load case. [Temperature assignment](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Case-Metadata.md#assign-a-uniform-temperature-change) · [Support settlement](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Case-Metadata.md#assign-support-settlement-to-one-node).

## Version 1.0.0-preview.20261218.1

The two `AddAxialThermalGradientTo` overloads apply a uniform temperature change to selected beams or plates. Pass a primary case number or an `ILoadCase` record for a primary or reference case. [Temperature load assignment](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Case-Metadata.md#assign-a-uniform-temperature-change).

## Version 1.0.0-preview.20261218

`AddSelfweightInXYZTo` accepts the thread-count signature and submits selected entities in one call on the owning COM thread. `SlotBaseRestraints.FromVerifiedPlainGlobalObservation` converts observed fixed, pinned and fixed-but supports into detached global restraints. [Self-weight assignment](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Case-Metadata.md#assign-self-weight-to-selected-entities) · [Sliding supports](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Incidence.md#open-state-sliding-supports).

## Version 1.0.0-preview.20261217.4

`AddSelfweightInXYZTo` assigns self-weight to selected analytical entities in a primary or reference case. `SlotBaseRestraints.ToFixedBut` exports six global releases and stiffnesses for reuse. [Self-weight assignment](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Case-Metadata.md#assign-self-weight-to-selected-entities) · [Sliding supports](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Incidence.md#open-state-sliding-supports).

## Version 1.0.0-preview.20261217.3

`CreateReferenceLoadCases` validates and creates explicitly numbered reference definitions and verifies them against the model inventory. `SlotBaseRestraints.FromFixedBut` converts six global release flags and spring stiffnesses into a detached restraint value. [Reference cases](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Case-Metadata.md#create-a-set-of-reference-load-cases) · [Sliding supports](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Incidence.md#open-state-sliding-supports).

## Version 1.0.0-preview.20261217.2

Added `CreateLoadCombinations` for editor combinations and `CreatePrimaryLoadCases` for explicitly numbered primary cases. Both validate the full batch, check each native acknowledgement, and verify the created numbers. [Create load combinations](docs/Load-Definitions.md#create-load-combinations) · [Create primary cases](docs/Load-Case-Metadata.md#create-a-set-of-primary-load-cases).

## Version 1.0.0-preview.20261217.1

`CreateLoadEnvelopExt` creates a load envelope from case numbers or `EditorLoadCombination` records for existing combinations. Both overloads return the Load adapter after OpenSTAAD confirms creation. [Create a load envelope](docs/Load-Definitions.md#create-a-load-envelope).

## Version 1.0.0-preview.20261216.4

`ClearReferenceLoadCase(ILoadCase loadCase)` clears a single reference case. The `ClearPrimaryLoadCases` overload for case records and an `isReferenceLoad` flag filters the batch to the requested family before clearing its load items. [Clear load items](docs/Load-Case-Metadata.md#clear-load-items).

## Version 1.0.0-preview.20261216.3

`ClearPrimaryLoadCase(ILoadCase loadCase)` clears one primary case's load items. `ClearReferenceLoadCases(IEnumerable<ILoadCase> loadCases)` selects the reference cases from a sequence of records and clears their load items. Both retain the case definitions. [Clear load items](docs/Load-Case-Metadata.md#clear-load-items).

## Version 1.0.0-preview.20261216.2

Added two `ClearPrimaryLoadCases` overloads for primary case numbers and `ILoadCase` records. Both verify the target numbers against the current model before clearing load items. [Clear load items](docs/Load-Case-Metadata.md#clear-load-items).

## Version 1.0.0-preview.20261216.1

`ClearReferenceLoadCases` clears load items through the dedicated reference-case route. `AssignOpenSlidingSupport` assigns the open restraints from a configured sliding support. [Load clearing](docs/Load-Case-Metadata.md#clear-load-items) · [Support assignment](docs/Geometry-Incidence.md#merge-existing-nodes-and-assign-a-linear-support).

## Version 1.0.0-preview.20261216

`CreateNewPrimaryLoadEx2(LoadCase lc)` creates a primary case at the record's number. `ClearPrimaryLoadCases(lcIds, isReferenceLoad)` clears load items from the selected primary cases or reference definitions. [Load case creation and clearing](docs/Load-Case-Metadata.md#create-a-load-case).

## Version 1.0.0-preview.20261215.5

`CreateNewReferenceLoad(LoadCase lc)` creates a reference definition from the record’s number, title and engineering type. `CreateNewPrimaryLoadEx(LoadCase lc)` uses the title and engineering type with automatic numbering. Both return the verified number. [Create a load case](docs/Load-Case-Metadata.md#create-a-load-case).

## Version 1.0.0-preview.20261215.4

`CreateNewReferenceLoad(lcId, lcTitle, loadType)` creates a reference load definition at the requested number. `CreateNewPrimaryLoad(lcTitle, loadType)` lets OpenSTAAD assign the primary case number. Both return a verified case number. [Create a load case](docs/Load-Case-Metadata.md#create-a-load-case).

## Version 1.0.0-preview.20261215.3

`CreateNewLoadCase` creates a primary case or reference definition from an `ILoadCase`. `CreateNewPrimaryLoad` creates a primary case at an explicit number and returns the verified number. [Create a load case](docs/Load-Case-Metadata.md#create-a-load-case).

## Version 1.0.0-preview.20261215.2

`AddRepeatLoadsTo` appends a factored repeat load to an existing primary case. `CheckSlidingState` checks an assumed contact state using the existing displacement and reaction results. [Repeat load assignment](docs/Load-Case-Metadata.md#append-a-repeat-load) · [Sliding state check](docs/Support-Reactions-and-Static-Checks.md#check-a-solved-sliding-state).

## Version 1.0.0-preview.20261215.1

`AddNodalLoadsFromGroupsByLoadCase` appends typed joint-load groups in case and group order. `AddReferenceLoadsTo` appends an item containing factored reference loads to a primary case. [Grouped nodal assignment](docs/Load-Case-Metadata.md#assign-grouped-joint-loads) · [Reference load assignment](docs/Load-Case-Metadata.md#assign-reference-loads-to-a-primary-case).

## Version 1.0.0-preview.20261215

`AddMemberLoad` accepts a beam sequence for one member load definition. `AddMemberLoadsFromGroupsByLoadCase` appends previously grouped assignments in case and group order. Both verify the native write status and the active case. [Batch and grouped member loads](docs/Load-Case-Metadata.md#assign-loads-to-a-batch-of-members).

## Version 1.0.0-preview.20261214.3

`AddNodalLoad` accepts one `Node` and a `Forces` payload. `AddMemberLoad` accepts one `Beam` and a concentrated, linear, trapezoidal or uniform member load definition. Both verify native acknowledgement in the selected primary or reference case. [Joint load assignment](docs/Load-Case-Metadata.md#assign-a-joint-load-to-nodes) · [Member load assignment](docs/Load-Case-Metadata.md#assign-a-load-to-one-member).

## Version 1.0.0-preview.20261214.2

`AddNodalLoad` appends a joint load to selected nodes. `ReadSlidingReaction` reads the signed reaction component along the configured sliding axis. [Assign joint loads](docs/Load-Case-Metadata.md#assign-a-joint-load-to-nodes) · [Read sliding reactions](docs/Support-Reactions-and-Static-Checks.md#read-a-sliding-reaction).

## Version 1.0.0-preview.20261214.1

`PopulateMemberLoads` and `PopulateNodalLoads` refresh the supplied entities' managed assignments. The grouped queries return named case and assignment groups and preserve repeated loads. `GetRepeatLoadCases` finds primary cases with reported repeat-load commands. [Load population and grouping](docs/Load-Case-Metadata.md#populate-and-group-load-assignments).

## Version 1.0.0-preview.20261214

`PopulateMemberUniformlyDistributedLoads` and `PopulateMemberUniformMoments` append assigned uniform forces and moments from primary and reference cases to `Beam.MemberLoadItems` after all reads succeed. [Populate distributed member loads](docs/Load-Case-Metadata.md#populate-distributed-member-loads).

## Version 1.0.0-preview.20261213.4

`PopulateMemberLinearVaryingLoads` and `PopulateMemberTrapezoidalLoads` append distributed force assignments from primary and reference cases to `Beam.MemberLoadItems` after all reads succeed. [Populate distributed member loads](docs/Load-Case-Metadata.md#populate-distributed-member-loads).

## Version 1.0.0-preview.20261213.3

`PopulateMemberConcentratedLoads` and `PopulateMemberConcentratedMoments` append assignments from primary and reference cases to `Beam.MemberLoadItems` after the full batch reads successfully. [Populate concentrated member loads](docs/Load-Case-Metadata.md#populate-concentrated-member-loads).

## Version 1.0.0-preview.20261213.2

`GetMemberUniformlyDistributedLoads` and `GetMemberUniformMoments` read assigned uniform forces and moments for a member in a primary or reference case. Each result retains its direction, signed intensity, span and eccentricity. [Uniform member forces and moments](docs/Load-Case-Metadata.md#read-uniform-member-forces-and-moments).

## Version 1.0.0-preview.20261213.1

`GetMemberLinearVaryingLoads` and `GetMemberTrapezoidalLoads` read assigned force distributions for an analytical member in a primary or reference case. Read the start, end and midspan intensities for linear and triangular loads, or the endpoint intensities and span distances for trapezoidal loads. [Distributed member loads](docs/Load-Case-Metadata.md#read-distributed-member-loads).

## Version 1.0.0-preview.20261213

`GetMemberConcentratedLoads` and `GetMemberConcentratedMoments` read assigned point forces and moments for an analytical member in a primary or reference case. Each record preserves the native direction, signed magnitude, position and eccentricity. [Concentrated member loads](docs/Load-Case-Metadata.md#read-concentrated-member-loads).

## Version 1.0.0-preview.20261212.5

`SetLoadCaseActive` activates a primary or reference case and verifies the active number. `GetNodalLoads` returns the six signed force and moment components for each assignment at a node in the supplied case. [Load activation and nodal assignments](docs/Load-Case-Metadata.md#activate-a-case-and-read-nodal-loads).

## Version 1.0.0-preview.20261212.1

`CreateMultipleBeamsExtended` validates the supplied Root and verifies the ordered endpoints after a batch of analytical beams is created. `SetOneWaySpring2026` sets compression-only or tension-only behavior on an existing translational spring through a compatible OpenSTAAD binding. [Batch beam creation](docs/Geometry-Incidence.md#create-analytical-entities-in-batches) and [One-way spring assignment](docs/Geometry-Incidence.md#assign-one-way-spring-behavior).

## Version 1.0.0-preview.20261212

`CreateMultipleNodesExtended` validates the supplied Root and creates an ordered batch of analytical nodes. `AddDisplacementToEnforcedSupport` adds a signed global translation to an existing primary case after qualifying the support and load-case activation. [Batch node creation](docs/Geometry-Incidence.md#create-analytical-entities-in-batches) and [Prescribed support displacement](docs/Load-Case-Metadata.md#prescribe-an-enforced-support-displacement).

## Version 1.0.0-preview.20261211.2

`MergeNodesExtended` merges existing nodes into a retained ID and verifies the resulting node inventory. `AssignNewLinearSupport` creates a six-degree linear support for an unsupported node and reads back its assigned definition reference. [Geometry and support example](docs/Geometry-Incidence.md#merge-existing-nodes-and-assign-a-linear-support).

## Version 1.0.0-preview.20261211.1

`CreateMultipleNodes(nodes)` accepts any bounded node sequence and verifies the created IDs. `ReadSlidingDisplacement` reads the signed translation along the configured sliding axis for a load case. [Batch node creation](docs/Geometry-Incidence.md#create-analytical-entities-in-batches) · [Sliding displacement](docs/Support-Reactions-and-Static-Checks.md#read-nodal-displacements).

## Version 1.0.0-preview.20261211

`DeleteExistingGeometry` removes solids, plates and analytical members before nodes, then verifies the four native counts. `StaadInput.BuildContact` prepares open, rigid-stop and elastic-stop input fragments. [Geometry and contact examples](docs/Geometry-Incidence.md#delete-existing-analytical-geometry).

`SelectMultiplePlates(IEnumerable<Plate>)` selects plates from supplied objects and verifies the selected IDs. `ReadDisplacements` returns the six global displacement and rotation components for a node and load case. [Plate selection](docs/Geometry-Incidence.md#check-and-populate-selection) ? [Nodal displacements](docs/Support-Reactions-and-Static-Checks.md#read-nodal-displacements).

Clear plate, solid, physical member and surface selections through Geometry. Each operation verifies that its corresponding selection is empty. `StaadInput.BuildOpen` prepares the free-sliding SUPPORTS command while preserving transverse and rotational restraints. [Typed group queries](docs/Geometry-Incidence.md#filter-and-read-groups) and [open-state sliding supports](docs/Geometry-Incidence.md#open-state-sliding-supports).

This Core preview contains wrapper/acquisition infrastructure and **53 common Root contracts and three optional Root operations**: metadata, model/process and path observations, model/application requests, job-information snapshots and updates, window controls, input-unit changes, model coordination and analysis requests/status. Geometry provides 144 operations, including entity-number and group inventories, typed group inventories and member reads, node coordinate edits, group creation and discovery, single and batch analytical entity creation, node merges, and annular surfaces. [Node and group editing](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Incidence.md#edit-node-coordinates-and-groups). [Analytical entity creation](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Incidence.md#create-analytical-entities-in-batches). [Parametric surfaces and guided supports](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Incidence.md#parametric-surface-mutations).

`IdentifyPhysicalMembers` and `GroupPhysicalMembersByPlanAngle` build detached runs and angle groups. `IsZUp`, `GetGlobalVerticalAxis` and `GetParametricSurfaceCount` read the active model. [Physical-member and model queries](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Incidence.md#physical-member-and-model-queries). See [the connectivity guide](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Incidence.md#beam-and-plate-connectivity). See [supplied-node hydration and inventory tasks](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Inventories.md#supplied-node-hydration-and-inventory-tasks), [generic model and ID queries](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Inventories.md#generic-model-and-id-queries), [generic selection](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Selected-Entities.md#generic-selection), [member and plate incidence](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Incidence.md), [beam and plate selection](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Beam-Plate-Selection.md), [node selection](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Node-Selection.md) and [model-wide inventories](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Geometry-Inventories.md).

Output includes pointwise plate stress and offset-aware global member-end forces, including transfer to the physical incidence joint. See the [point stress and member-offset guide](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Point-Stress-and-Member-Offsets.md). See the [plate cut-line guide](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Plate-Cut-Line-Resultants.md) for axis selection and failure handling. See [load-case metadata](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Case-Metadata.md) for Boolean/count separation, bounded inventories, family identity and detached records.

Load provides fifty-one contracts for case metadata, creation and activation, nodal and member load queries and assignments, load population, envelopes, combination definitions and prescribed support displacement. Output provides ninety-one availability, member-end force, buckling, steel-design, support-reaction/force, static-check and plate-center/corner stress and force contracts, including complete reported steel records and governing-member selection. See [load definitions](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Definitions.md) for classifications, membership and ordinary coefficients, and [buckling results](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Buckling-Results.md) for factors and six-component mode vectors, and [steel-design queries](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Steel-Design-Queries.md) for ratio sentinels and owning-thread task semantics. See [member batch queries](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Member-Batch-Queries.md) for captured IDs, reference-key dictionaries, two-stage managed population and task execution. See [steel-design records](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Steel-Design-Records.md) for status/case/force qualification and supplied physical-member ranking. See [support reactions and static checks](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Support-Reactions-and-Static-Checks.md) for six-component signs, copied records and settled tasks on the owning COM thread. See [static-check batches and plate-center stresses](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Static-Check-Batches-and-Plate-Center-Stresses.md) for duplicate observations, sequential compatibility calls, stress units and result context. See [plate moments and surface stresses](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Plate-Center-Moments-and-Surface-Stresses.md) for native units, surface/output order, scalar model scope and qualification. See [plate-center composite results](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Plate-Center-Composite-Results.md) for component selection, captured identities, Cartesian order and complete-result behavior. See [plate-corner forces](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Plate-Corner-Forces.md) for node-number selection, optional single-corner hydration, batch deduplication, captured-key indexes and native status differences. See the [member-local frame and force examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Member-Local-Plate-Corner-Forces.md).

Property, Support, Design, Commands, Table, View and IDEA StatiCa adapters expose their native bindings. The standalone guided pin formatter emits culture-invariant STAAD input without a wrapper. `SlotDofRestraint.Spring` creates a validated stiffness value. `SlotBaseRestraints.GuidedPin` creates an ordinary six-degree restraint.

The package targets **net9.0-windows**. It has no dependency on the Framework StaadPro.Interop package, WPF or Newtonsoft.Json. Live use requires a separately installed, licensed STAAD.Pro application with compatible OpenSTAAD members. Build/package checks do not certify every native build or licensing state.

## Root metadata and IntelliSense

The five metadata methods reuse wrapper snapshots without COM dispatch. `GetApplicationVersion()` returns an independent native version, distinct from the host assembly version. Input units can be compatibility fallbacks; the handle is borrowed and may be zero or stale. `RefreshUnits()` updates units while retaining Root. After `RefreshComObjects()`, reacquire `wrapper.Root`: retained adapters are rejected. Root reads also reject disposal, another thread and reads during refresh. See the [Root metadata contracts](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Root-Metadata.md).

The five [live Root observations](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Root-Observations.md) each issue one native query. Path/folder/error text is preserved exactly; unwritten or malformed text is rejected rather than treated as a blank. Physical-model flags and process IDs are validated without coercing arbitrary values. All managed Root reads share binding, thread and reentrancy guards. A PID is a live identifier; the cached window handle is a different value. Error-message reads retain native state semantics.

The Windows build runs offline tests, validates the NuGet archive, and compiles examples from its shipped XML documentation. Native availability and units are documented for each operation.

## Model paths and identity

Use `GetStaadFileNameOnly()` for the current filename, `GetAnlFileFullPath()` for the expected `.ANL` path and `GetOpenedStaadFilename()` for an absolute normalized path. `IsTarget(string staadFileFullPath)` and `ModelIsOpen(string fileFullPath)` compare complete paths, including directories. Each helper makes one native filename query. An explicitly blank session returns empty/false; malformed output throws. The analysis path is a prediction and does not prove results exist. See the [path-helper contracts and C# examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Root-Path-Helpers.md).

## Common questions

### Can I use OpenSTAAD with .NET Core?

Use this package in Windows .NET applications. It uses late-bound OpenSTAAD COM dispatch and ships the `net9.0-windows` asset used by the .NET 9 and .NET 10 verification consumers.

### Does this preview automate geometry, loads or analysis?

### Where can I find examples or report an issue?

Start with the [installation guide](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Installation.md), [C# Root examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Root-Metadata.md) and [wrapper/acquisition design](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Wrapper-Foundation.md). Report reproducible defects through [GitHub Issues](https://github.com/StruXllence/StaadPro.Interop.Core/issues/new/choose), or join the [StruXllence community forum](https://forum.struxllence.com) for discussion.

This project is independent and is neither affiliated with, sponsored by nor endorsed by Bentley Systems. Bentley, STAAD, STAAD.Pro and OpenSTAAD names and marks belong to their respective owners. Apache-2.0 applies with the retained MIT-origin notice; see [LICENSE](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/LICENSE), [NOTICE](NOTICE.md) and [trademark guidance](TRADEMARKS.md). Copyright (c) 2026 StruXllence.

## StruXllence resources

[![YouTube](https://img.shields.io/badge/YouTube-%40StruXllence-FF0000?style=flat-square&logo=youtube&logoColor=white)](https://www.youtube.com/@StruXllence) [![Website](https://img.shields.io/badge/Website-Live-16A34A?style=flat-square)](https://struxllence.com) [![Forum](https://img.shields.io/badge/Community-Forum-0866C6?style=flat-square)](https://forum.struxllence.com) [![Forum preview](https://img.shields.io/badge/Revamp%20forum-Preview-7657B5?style=flat-square)](https://new-forum.struxllence.com)

By **Srinivasa Rao Masanam**. Published by **StruXllence**.

## StruXllence themes for Visual Studio Code

[![Install StruXllence Themes from Visual Studio Marketplace](https://img.shields.io/badge/StruXllence%20Themes-Install-007ACC?style=flat-square)](https://marketplace.visualstudio.com/items?itemName=StruXllence.struxllence-themes)

Code your C# and OpenSTAAD tools with **StruXllence Themes**, a dark and light Visual Studio Code theme suite with matching file and product icons by Srinivasa Rao Masanam.

[Install StruXllence Themes from the Visual Studio Marketplace](https://marketplace.visualstudio.com/items?itemName=StruXllence.struxllence-themes) or use the command line:

~~~powershell
code --install-extension StruXllence.struxllence-themes
# For VS Code Insiders:
code-insiders --install-extension StruXllence.struxllence-themes
~~~

After installation, run **Preferences: Color Theme** and select **StruXllence Dark** or **StruXllence Light**. See the [theme previews and icon setup](https://github.com/StruXllence/struxllence-themes). The editor theme is optional and is installed separately from the NuGet library.
