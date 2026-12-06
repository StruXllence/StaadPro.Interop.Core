![StaadPro.Interop.Core](https://raw.githubusercontent.com/StruXllence/StaadPro.Interop.Core/staadpro-interop-core/docs/images/logo-with-text-core-400.png)

# StaadPro.Interop.Core: OpenSTAAD for C# and .NET 9

[![Build and Test Core](https://github.com/StruXllence/StaadPro.Interop.Core/actions/workflows/build-and-test.yml/badge.svg?branch=staadpro-interop-core)](https://github.com/StruXllence/StaadPro.Interop.Core/actions/workflows/build-and-test.yml?query=branch%3Astaadpro-interop-core) [![NuGet latest preview](https://img.shields.io/nuget/vpre/StaadPro.Interop.Core?style=flat-square&label=nuget&color=F78C1E)](https://www.nuget.org/packages/StaadPro.Interop.Core) [![License: Apache 2.0](https://img.shields.io/badge/License-Apache%202.0-007EC6?style=flat-square)](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/LICENSE) [![.NET 9.0 Windows](https://img.shields.io/badge/.NET-9.0%20Windows-512BD4?style=flat-square&logo=dotnet&logoColor=white)](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Installation.md)

StaadPro.Interop.Core is an open-source, strongly typed **C# OpenSTAAD wrapper for Bentley STAAD.Pro** on **Windows .NET 9 (.NET Core)**. Attach to a STAAD.Pro session, check process/model identity, and read cached native version, model units and application-window metadata with detailed XML IntelliSense.

By **Srinivasa Rao Masanam**. Published by **StruXllence**.

[![YouTube](https://img.shields.io/badge/YouTube-%40StruXllence-FF0000?style=flat-square&logo=youtube&logoColor=white)](https://www.youtube.com/@StruXllence) [![Website](https://img.shields.io/badge/Website-Live-16A34A?style=flat-square)](https://struxllence.com) [![Forum](https://img.shields.io/badge/Community-Forum-0866C6?style=flat-square)](https://forum.struxllence.com) [![Forum preview](https://img.shields.io/badge/Revamp%20forum-Preview-7657B5?style=flat-square)](https://new-forum.struxllence.com)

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

## Install the OpenSTAAD C# package

Install the latest published preview from NuGet.org:

~~~powershell
dotnet add ./YourApp.csproj package StaadPro.Interop.Core --prerelease --source https://api.nuget.org/v3/index.json
~~~
In Visual Studio's NuGet Package Manager, enable **Include prerelease** and search for **StaadPro.Interop.Core**. Target `net9.0-windows` and use an STA entry point for native automation. The NuGet badge tracks the latest public preview; see the [installation guide](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Installation.md) for exact-version and local-feed instructions.

## Version 1.0.0-preview.20261206.1

This Core preview contains wrapper/acquisition infrastructure and **53 common Root contracts and three optional Root operations**: metadata, model/process and path observations, model/application requests, job-information snapshots and updates, window controls, input-unit changes, model coordination and analysis requests/status. Geometry provides 94 operations, including node coordinate edits, group creation and discovery, single and batch analytical entity creation, and annular surfaces. [Node and group editing](docs/Geometry-Incidence.md#edit-node-coordinates-and-groups). [Analytical entity creation](docs/Geometry-Incidence.md#create-analytical-entities-in-batches). [Parametric surfaces and guided supports](docs/Geometry-Incidence.md#parametric-surface-mutations). `IdentifyPhysicalMembers` and `GroupPhysicalMembersByPlanAngle` build detached runs and angle groups. `IsZUp`, `GetGlobalVerticalAxis` and `GetParametricSurfaceCount` read the active model. [Physical-member and model queries](docs/Geometry-Incidence.md#physical-member-and-model-queries). See [the connectivity guide](docs/Geometry-Incidence.md#beam-and-plate-connectivity). See [supplied-node hydration and inventory tasks](docs/Geometry-Inventories.md#supplied-node-hydration-and-inventory-tasks), [generic model and ID queries](docs/Geometry-Inventories.md#generic-model-and-id-queries), [generic selection](docs/Geometry-Selected-Entities.md#generic-selection), [member and plate incidence](docs/Geometry-Incidence.md), [beam and plate selection](docs/Geometry-Beam-Plate-Selection.md), [node selection](docs/Geometry-Node-Selection.md) and [model-wide inventories](docs/Geometry-Inventories.md). Output includes pointwise plate stress and offset-aware global member-end forces, including transfer to the physical incidence joint. See the [point stress and member-offset guide](docs/Point-Stress-and-Member-Offsets.md). See the [plate cut-line guide](docs/Plate-Cut-Line-Resultants.md) for axis selection and failure handling. See [load-case metadata](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Load-Case-Metadata.md) for Boolean/count separation, bounded inventories, family identity and detached records. Load provides nineteen metadata, filter, envelope and combination-definition contracts; Output provides eighty-five availability, member-end force, buckling, steel-design, support-reaction/force, static-check and plate-center/corner stress and force contracts, including complete reported steel records and governing-member selection. See [load definitions](docs/Load-Definitions.md) for classifications, membership and ordinary coefficients, and [buckling results](docs/Buckling-Results.md) for factors and six-component mode vectors, and [steel-design queries](docs/Steel-Design-Queries.md) for ratio sentinels and owning-thread task semantics. See [member batch queries](docs/Member-Batch-Queries.md) for captured IDs, reference-key dictionaries, two-stage managed population and task execution. See [steel-design records](docs/Steel-Design-Records.md) for status/case/force qualification and supplied physical-member ranking. See [support reactions and static checks](docs/Support-Reactions-and-Static-Checks.md) for six-component signs, copied records and settled tasks on the owning COM thread. See [static-check batches and plate-center stresses](docs/Static-Check-Batches-and-Plate-Center-Stresses.md) for duplicate observations, sequential compatibility calls, stress units and result context. See [plate moments and surface stresses](docs/Plate-Center-Moments-and-Surface-Stresses.md) for native units, surface/output order, scalar model scope and qualification. See [plate-center composite results](docs/Plate-Center-Composite-Results.md) for component selection, captured identities, Cartesian order and complete-result behavior. See [plate-corner forces](docs/Plate-Corner-Forces.md) for node-number selection, optional single-corner hydration, batch deduplication, captured-key indexes and native status differences. See the [member-local frame and force examples](docs/Member-Local-Plate-Corner-Forces.md). Property, Support, Design, Commands, Table, View and IDEA StatiCa adapters expose their native bindings. The standalone guided pin formatter emits culture-invariant STAAD input without a wrapper. `SlotDofRestraint.Spring` creates a validated stiffness value. `SlotBaseRestraints.GuidedPin` creates an ordinary six-degree restraint.

The package targets **net9.0-windows**. It has no dependency on the Framework StaadPro.Interop package, WPF or Newtonsoft.Json. Live use requires a separately installed, licensed STAAD.Pro application with compatible OpenSTAAD members. Build/package checks do not certify every native build or licensing state.

## Connect to STAAD.Pro from C#

The default factory verifies the hosting process, native model identity and Geometry/Load readiness. It prefers an already-open requested model, then a reachable verified blank, then a permitted newly opened target. **A returned blank remains blank; the requested target is not opened into it.** Use `Acquire()` when the outcome matters.

~~~csharp
using System;
using StaadPro.Interop.Core.Services;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var result = OpenStaadWrapperProvider.Acquire(@"C:/Models/Structure.std");
        if (!result.Succeeded)
        {
            Console.WriteLine(result.Failure);
            foreach (string message in result.Diagnostics) Console.WriteLine(message);
            return;
        }
        using var wrapper = result.Wrapper;
        Console.WriteLine($"{result.Outcome}: '{result.ActualPath}'");
        var root = wrapper.Root;
        Console.WriteLine(root.GetApplicationVersion()?.Display);
        Console.WriteLine(root.GetBaseUnit());
        Console.WriteLine(root.GetInputUnitForForce());
        Console.WriteLine(root.GetInputUnitForLength());
        Console.WriteLine(root.GetMainWindowHandle());
        Console.WriteLine(root.GetStaadFileFullPath());
        Console.WriteLine(root.GetStaadFileFolder());
        Console.WriteLine(root.IsPhysicalModel());
        Console.WriteLine(root.GetErrorMessage());
        Console.WriteLine(root.GetProcessId());
    }
}
~~~
Get(path) returns a wrapper or throws OpenStaadAcquisitionException with diagnostic evidence. GetRunning() attaches only and never starts STAAD. The static Acquire()/Get() without a path attaches first; when no supported application exists, installed-executable lookup can enable creation of a temporary STD model. The advanced OpenStaadSessionProvider.Acquire() without a path remains attachment only.

Create, use and dispose connections on the appropriate Windows STA thread. Wrapper refresh/live disposal enforce their constructing thread and reject reentrancy. Raw native objects remain outside managed thread/operation validation. Synchronous COM calls cannot be forcibly interrupted by the logical timeout. A missing license, inaccessible root or hung application can prevent acquisition; failures are reported rather than disguised as successful wrappers.

## Root metadata and IntelliSense

The five metadata methods reuse wrapper snapshots without COM dispatch. `GetApplicationVersion()` returns an independent native version, distinct from the host assembly version. Input units can be compatibility fallbacks; the handle is borrowed and may be zero or stale. `RefreshUnits()` updates units while retaining Root. After `RefreshComObjects()`, reacquire `wrapper.Root`: retained adapters are rejected. Root reads also reject disposal, another thread and reads during refresh. See the [Root metadata contracts](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Root-Metadata.md).

The five [live Root observations](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Root-Observations.md) each issue one native query. Path/folder/error text is preserved exactly; unwritten or malformed text is rejected rather than treated as a blank. Physical-model flags and process IDs are validated without coercing arbitrary values. All managed Root reads share binding, thread and reentrancy guards. A PID is a live identifier; the cached window handle is a different value. Error-message reads retain native state semantics.

Passed **1,955 offline tests**. Installed-package verification compiles **173 XML examples**, README usage and all fifteen Root/domain guides, checks all 53 common Root contracts and three optional operations and exercises explicit edits against a managed native stand-in. Earlier read-only named-session and same-process target-reuse checks succeeded on STAAD.Pro 26.00.01.491 without startup. This increment performs no live model mutation or new native qualification; cross-version/startup and engineering acceptance remain separate.

## Model paths and identity

Use `GetStaadFileNameOnly()` for the current filename, `GetAnlFileFullPath()` for the expected `.ANL` path and `GetOpenedStaadFilename()` for an absolute normalized path. `IsTarget(string staadFileFullPath)` and `ModelIsOpen(string fileFullPath)` compare complete paths, including directories. Each helper makes one native filename query. An explicitly blank session returns empty/false; malformed output throws. The analysis path is a prediction and does not prove results exist. See the [path-helper contracts and C# examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Root-Path-Helpers.md).

## Common questions

### Can I use OpenSTAAD with .NET Core?

This package targets Windows .NET 9 (`net9.0-windows`), using late-bound COM access without a Bentley interop-assembly dependency. It requires the Windows .NET runtime and compatible installed STAAD.Pro; it does not run on Linux or macOS. For the separate .NET Framework package, see [StaadPro.Interop](https://www.nuget.org/packages/StaadPro.Interop).

### Does this preview automate geometry, loads or analysis?

### Where can I find examples or report an issue?

Start with the [installation guide](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Installation.md), [C# Root examples](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Root-Metadata.md) and [wrapper/acquisition design](https://github.com/StruXllence/StaadPro.Interop.Core/blob/staadpro-interop-core/docs/Wrapper-Foundation.md). Report reproducible defects through [GitHub Issues](https://github.com/StruXllence/StaadPro.Interop.Core/issues), or join the [StruXllence community forum](https://forum.struxllence.com) for discussion.

This project is independent and is neither affiliated with, sponsored by nor endorsed by Bentley Systems. Bentley, STAAD, STAAD.Pro and OpenSTAAD names and marks belong to their respective owners. Apache-2.0 applies with the retained MIT-origin notice; see [LICENSE](LICENSE), [NOTICE](NOTICE.md) and [trademark guidance](TRADEMARKS.md). Copyright (c) 2026 StruXllence.
