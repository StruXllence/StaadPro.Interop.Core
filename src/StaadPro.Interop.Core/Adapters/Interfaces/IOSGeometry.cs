using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StaadPro.Interop.Core.Common;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Adapters.Interfaces
{
    /// <summary>Provides guarded read access to model geometry IDs, incidence, coordinates and selected entities.</summary>
    public interface IOSGeometry : IOSBase
    {
        /// <summary>Gets the captured native Geometry object for advanced, apartment-aware interoperation.</summary>
        /// <remarks>Raw access is outside managed operation validation. Do not use a captured binding after wrapper refresh/disposal.</remarks>
        dynamic ComObject { get; }

        /// <summary>Reads the complete analytical member ID inventory of the current native model.</summary>
        /// <returns>A detached sequence of unique positive analytical member IDs in native order, or an empty sequence when the native count is zero. Re-enumerating the sequence makes no native calls.</returns>
        /// <remarks>
        /// <para>Reads <c>GetMemberCount</c> and accepts an integral count from zero to 1,000,000. For a positive count, supplies an Int32 SAFEARRAY to the void <c>GetBeamList</c> call. The output must contain exactly the reported number of positive, unique IDs. A replacement array or a nonzero lower bound is supported. Reads the count again after filling the list and throws if it changed.</para>
        /// <para>The inventory covers the entire model, irrespective of selection. It performs no entity hydration, sorting, retries or model changes. Count rechecking detects changes in size during the read. Edits that keep the same count can still affect the snapshot.</para>
        /// <para>Runs eagerly on the wrapper's constructing COM thread under one current-binding operation lease. Reacquire Geometry after refresh. The guard cannot coordinate raw COM access, other wrappers or external model edits.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The adapter is stale or manually constructed, the caller is on another thread or reentrant, or native output is invalid.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native error propagates, including its HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected Geometry binding lacks a required native signature.</exception>
        /// <example><code>
        /// foreach (int id in wrapper.Geometry.GetAllBeamsList()) Console.WriteLine(id);
        /// </code></example>
        IEnumerable<int> GetAllBeamsList();

        /// <summary>Reads the complete node ID inventory of the current native model.</summary>
        /// <returns>A detached sequence of unique positive node IDs in native order, or an empty sequence when the native count is zero. Re-enumerating the sequence makes no native calls.</returns>
        /// <remarks>
        /// <para>Reads <c>GetNodeCount</c> and accepts an integral count from zero to 1,000,000. For a positive count, supplies an Int32 SAFEARRAY to the void <c>GetNodeList</c> call. The output must contain exactly the reported number of positive, unique IDs. A replacement array or a nonzero lower bound is supported. Reads the count again after filling the list and throws if it changed.</para>
        /// <para>The inventory covers the entire model, irrespective of selection. It performs no entity hydration, sorting, retries or model changes. Count rechecking detects changes in size during the read. Edits that keep the same count can still affect the snapshot.</para>
        /// <para>Runs eagerly on the wrapper's constructing COM thread under one current-binding operation lease. Reacquire Geometry after refresh. The guard cannot coordinate raw COM access, other wrappers or external model edits.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The adapter is stale or manually constructed, the caller is on another thread or reentrant, or native output is invalid.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native error propagates, including its HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected Geometry binding lacks a required native signature.</exception>
        /// <example><code>
        /// foreach (int id in wrapper.Geometry.GetAllNodesList()) Console.WriteLine(id);
        /// </code></example>
        IEnumerable<int> GetAllNodesList();

        /// <summary>Reads the complete plate ID inventory of the current native model.</summary>
        /// <returns>A detached sequence of unique positive plate IDs in native order, or an empty sequence when the native count is zero. Re-enumerating the sequence makes no native calls.</returns>
        /// <remarks>
        /// <para>Reads <c>GetPlateCount</c> and accepts an integral count from zero to 1,000,000. For a positive count, supplies an Int32 SAFEARRAY to the void <c>GetPlateList</c> call. The output must contain exactly the reported number of positive, unique IDs. A replacement array or a nonzero lower bound is supported. Reads the count again after filling the list and throws if it changed.</para>
        /// <para>The inventory covers the entire model, irrespective of selection. It performs no entity hydration, sorting, retries or model changes. Count rechecking detects changes in size during the read. Edits that keep the same count can still affect the snapshot.</para>
        /// <para>Runs eagerly on the wrapper's constructing COM thread under one current-binding operation lease. Reacquire Geometry after refresh. The guard cannot coordinate raw COM access, other wrappers or external model edits.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The adapter is stale or manually constructed, the caller is on another thread or reentrant, or native output is invalid.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native error propagates, including its HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected Geometry binding lacks a required native signature.</exception>
        /// <example><code>
        /// foreach (int id in wrapper.Geometry.GetAllPlatesList()) Console.WriteLine(id);
        /// </code></example>
        IEnumerable<int> GetAllPlatesList();

        /// <summary>Reads the complete solid ID inventory of the current native model.</summary>
        /// <returns>A detached sequence of unique positive solid IDs in native order, or an empty sequence when the native count is zero. Re-enumerating the sequence makes no native calls.</returns>
        /// <remarks>
        /// <para>Reads <c>GetSolidCount</c> and accepts an integral count from zero to 1,000,000. For a positive count, supplies an Int32 SAFEARRAY to the void <c>GetSolidList</c> call. The output must contain exactly the reported number of positive, unique IDs. A replacement array or a nonzero lower bound is supported. Reads the count again after filling the list and throws if it changed.</para>
        /// <para>The inventory covers the entire model, irrespective of selection. It performs no entity hydration, sorting, retries or model changes. Count rechecking detects changes in size during the read. Edits that keep the same count can still affect the snapshot.</para>
        /// <para>Runs eagerly on the wrapper's constructing COM thread under one current-binding operation lease. Reacquire Geometry after refresh. The guard cannot coordinate raw COM access, other wrappers or external model edits.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The adapter is stale or manually constructed, the caller is on another thread or reentrant, or native output is invalid.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native error propagates, including its HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected Geometry binding lacks a required native signature.</exception>
        /// <example><code>
        /// foreach (int id in wrapper.Geometry.GetAllSolidsList()) Console.WriteLine(id);
        /// </code></example>
        IEnumerable<int> GetAllSolidsList();

        /// <summary>Reads one node's global coordinates from the current native model.</summary>
        /// <param name="nId">The positive analytical node number. Zero represents an absent node and skips native dispatch.</param>
        /// <returns>A new detached <see cref="Node"/> with the requested ID and three finite coordinates in the length units supplied by OpenSTAAD, or <see langword="null"/> for zero. Editing the returned node changes managed metadata only.</returns>
        /// <remarks>
        /// <para>Uses the void <c>GetNodeCoordinates</c> call and requires it to write three finite Double values. Zero and negative coordinate components are valid. If a positive node number cannot be read, the native error or the invalid-output exception propagates. No coordinate conversion, enumeration, separate existence query or model mutation occurs.</para>
        /// <para>Runs eagerly on the wrapper's constructing COM thread under one current-binding operation lease. Reacquire Geometry after refresh. The guard cannot coordinate raw COM access, other wrappers or external model edits.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="nId"/> is negative.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The adapter is stale or manually constructed, the caller is on another thread or reentrant, or native output is invalid.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native error propagates, including its HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected Geometry binding lacks a required native signature.</exception>
        /// <example><code>
        /// var node = wrapper.Geometry.GetNode(1);
        /// Console.WriteLine($"{node.Id}: ({node.X}, {node.Y}, {node.Z})");
        /// </code></example>
        Node GetNode(int nId);

        /// <summary>Finds the first supplied node whose ID matches the requested number.</summary>
        /// <param name="nId">The exact ID to match in the supplied sequence. Zero and negative IDs can match caller-supplied metadata.</param>
        /// <param name="fromModelNodes">A non-null sequence of supplied nodes. Enumeration stops at the first match.</param>
        /// <returns>The matching supplied <see cref="Node"/> instance, or <see langword="null"/> if no ID matches. The method returns its coordinates and identity unchanged.</returns>
        /// <remarks>
        /// <para>Compares the stored IDs in sequence order and preserves the first matching reference even when IDs repeat. Performs a managed lookup without calling OpenSTAAD or converting coordinates.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire the adapter after refresh. Raw native access, other wrappers and external UI are outside the guard.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The supplied sequence is null.</exception>
        /// <exception cref="ArgumentException">A visited sequence element is null.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The adapter is stale or manually constructed, or the caller is on another thread or reentrant.</exception>
        /// <example><code>
        /// var nodes = new[] { new StaadPro.Interop.Core.Entities.Node(3, 2, 0, 0) };
        /// var node = wrapper.Geometry.GetNode(3, nodes);
        /// if (node != null) Console.WriteLine(node.X);
        /// </code></example>
        Node GetNode(int nId, IEnumerable<Node> fromModelNodes);

        /// <summary>Reads the IDs of nodes currently selected in the native model.</summary>
        /// <returns>A fresh set of unique positive selected-node IDs. An empty selection returns an empty set. Set iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads an integral GetNoOfSelectedNodes count from zero through 1,000,000. A positive count uses void GetSelectedNodes with an Int32 SAFEARRAY and integer zero for native selection order. The array must contain the expected number of unique positive Int32 IDs. Accepts a nonzero lower bound or replacement array and rechecks the count before publishing results. The count check can detect a size change. It cannot certify an atomic snapshot of the selection.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire the adapter after refresh. Raw native access, other wrappers and external UI are outside the guard.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native count, array or coordinate output is malformed or inconsistent.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native exception and HRESULT are preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected Geometry binding lacks a required native signature.</exception>
        /// <example><code>
        /// foreach (int id in wrapper.Geometry.GetSelectedNodesIds()) Console.WriteLine(id);
        /// </code></example>
        HashSet<int> GetSelectedNodesIds();

        /// <summary>Reads the native node selection and retrieves each selected node's coordinates.</summary>
        /// <returns>A fresh set of detached <see cref="Node"/> instances with positive IDs and finite global XYZ coordinates. An empty selection returns an empty set. Set iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads an integral GetNoOfSelectedNodes count from zero through 1,000,000. A positive count uses void GetSelectedNodes with an Int32 SAFEARRAY and integer zero for native selection order. The array must contain the expected number of unique positive Int32 IDs. Accepts a nonzero lower bound or replacement array and rechecks the count before publishing results. The count check can detect a size change. It cannot certify an atomic snapshot of the selection.</para>
        /// <para>Uses the captured ID list and reads each node exactly once through the same finite-Double coordinate check as GetNode(int). Coordinates retain OpenSTAAD length units and editing the returned nodes changes only managed metadata. A failed coordinate read throws before a set is returned.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire the adapter after refresh. Raw native access, other wrappers and external UI are outside the guard.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native count, array or coordinate output is malformed or inconsistent.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native exception and HRESULT are preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected Geometry binding lacks a required native signature.</exception>
        /// <example><code>
        /// foreach (var node in wrapper.Geometry.GetSelectedNodesExt())
        ///     Console.WriteLine($"{node.Id}: ({node.X}, {node.Y}, {node.Z})");
        /// </code></example>
        HashSet<Node> GetSelectedNodesExt();

        /// <summary>Maps the current native node selection to caller-supplied node objects.</summary>
        /// <param name="fromModelNodes">A non-null sequence of nodes to match by ID. Each selected ID uses the first supplied match.</param>
        /// <returns>A fresh set of the matching supplied <see cref="Node"/> instances. If any selected ID is missing from the supplied sequence, the set contains one <see langword="null"/> marker. Empty selection returns an empty set. Set iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads an integral GetNoOfSelectedNodes count from zero through 1,000,000. A positive count uses void GetSelectedNodes with an Int32 SAFEARRAY and integer zero for native selection order. The array must contain the expected number of unique positive Int32 IDs. Accepts a nonzero lower bound or replacement array and rechecks the count before publishing results. The count check can detect a size change. It cannot certify an atomic snapshot of the selection.</para>
        /// <para>Enumerates the supplied sequence at most once and stops when every selected ID has been matched. A missing ID uses the source contract's null marker. The result keeps the supplied node references and coordinates. The only native reads are for selected IDs and selection counts.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire the adapter after refresh. Raw native access, other wrappers and external UI are outside the guard.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The supplied sequence is null.</exception>
        /// <exception cref="ArgumentException">A visited sequence element is null.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native count, array or coordinate output is malformed or inconsistent.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native exception and HRESULT are preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected Geometry binding lacks a required native signature.</exception>
        /// <example><code>
        /// var nodes = new[] { new StaadPro.Interop.Core.Entities.Node(3, 2, 0, 0) };
        /// foreach (var node in wrapper.Geometry.GetSelectedNodesExt(nodes))
        ///     if (node != null) Console.WriteLine(node.Id);
        /// </code></example>
        HashSet<Node> GetSelectedNodesExt(IEnumerable<Node> fromModelNodes);

        /// <summary>Reads the selected node IDs in native selection order and returns a settled task.</summary>
        /// <returns>A completed task with a caller-owned array in native order, including an empty array for zero selection, or a faulted task with the original validation or native exception.</returns>
        /// <remarks>
        /// <para>Reads an integral GetNoOfSelectedNodes count from zero through 1,000,000. A positive count uses void GetSelectedNodes with an Int32 SAFEARRAY and integer zero for native selection order. The array must contain the expected number of unique positive Int32 IDs. Accepts a nonzero lower bound or replacement array and rechecks the count before publishing results. The count check can detect a size change. It cannot certify an atomic snapshot of the selection.</para>
        /// <para>Native calls and validation complete synchronously before the task is returned. Invocation may block. Awaiting the returned task does not move COM work to a background thread.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire the adapter after refresh. Raw native access, other wrappers and external UI are outside the guard.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native count, array or coordinate output is malformed or inconsistent. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native exception and HRESULT are preserved. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected Geometry binding lacks a required native signature. The task faults.</exception>
        /// <example><code>
        /// var ids = wrapper.Geometry.GetSelectedNodesListAsync().GetAwaiter().GetResult();
        /// Console.WriteLine(ids.Length);
        /// </code></example>
        Task<int[]> GetSelectedNodesListAsync();

        /// <summary>Reads the IDs of analytical members currently selected in the native model.</summary>
        /// <returns>A fresh set of unique positive IDs. No selection returns an empty set. Set iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads an integral GetNoOfSelectedBeams count from zero through 1,000,000. A positive count calls void GetSelectedBeams with an Int32 SAFEARRAY and integer zero for native selection order. The buffer must contain the reported number of unique positive IDs. A replacement array or nonzero lower bound is supported. The count is checked again before returning the result.</para>
        /// <para>Runs on the wrapper's constructing COM thread under one current-binding operation. Reacquire the adapter after refresh. External edits that leave the count unchanged can affect the read. These calls observe the selection without changing it.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or the native count or ID array is malformed or inconsistent.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native exception and HRESULT are preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected Geometry binding lacks a required native signature.</exception>
        /// <example><code>
        /// var ids = wrapper.Geometry.GetSelectedBeamsIds();
        /// foreach (int id in ids) Console.WriteLine(id);
        /// </code></example>
        HashSet<int> GetSelectedBeamsIds();

        /// <summary>Reads selected analytical member IDs in native selection order and returns a settled task.</summary>
        /// <returns>A completed task with a detached Int32 array in native order, including an empty array for no selection, or a faulted task.</returns>
        /// <remarks>
        /// <para>Reads an integral GetNoOfSelectedBeams count from zero through 1,000,000. A positive count calls void GetSelectedBeams with an Int32 SAFEARRAY and integer zero for native selection order. The buffer must contain the reported number of unique positive IDs. A replacement array or nonzero lower bound is supported. The count is checked again before returning the result.</para>
        /// <para>Native reads and validation finish synchronously before the task is returned. Invocation can block. The task preserves the original validation or native exception.</para>
        /// <para>Runs on the wrapper's constructing COM thread under one current-binding operation. Reacquire the adapter after refresh. External edits that leave the count unchanged can affect the read. These calls observe the selection without changing it.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or the native count or ID array is malformed or inconsistent. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native exception and HRESULT are preserved. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected Geometry binding lacks a required native signature. The task faults.</exception>
        /// <example><code>
        /// var ids = wrapper.Geometry.GetSelectedBeamsListAsync().GetAwaiter().GetResult();
        /// foreach (int id in ids) Console.WriteLine(id);
        /// </code></example>
        Task<int[]> GetSelectedBeamsListAsync();

        /// <summary>Reads the IDs of plate elements currently selected in the native model.</summary>
        /// <returns>A fresh set of unique positive IDs. No selection returns an empty set. Set iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads an integral GetNoOfSelectedPlates count from zero through 1,000,000. A positive count calls void GetSelectedPlates with an Int32 SAFEARRAY and integer zero for native selection order. The buffer must contain the reported number of unique positive IDs. A replacement array or nonzero lower bound is supported. The count is checked again before returning the result.</para>
        /// <para>Runs on the wrapper's constructing COM thread under one current-binding operation. Reacquire the adapter after refresh. External edits that leave the count unchanged can affect the read. These calls observe the selection without changing it.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or the native count or ID array is malformed or inconsistent.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native exception and HRESULT are preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected Geometry binding lacks a required native signature.</exception>
        /// <example><code>
        /// var ids = wrapper.Geometry.GetSelectedPlatesIds();
        /// foreach (int id in ids) Console.WriteLine(id);
        /// </code></example>
        HashSet<int> GetSelectedPlatesIds();

        /// <summary>Reads selected plate element IDs in native selection order and returns a settled task.</summary>
        /// <returns>A completed task with a detached Int32 array in native order, including an empty array for no selection, or a faulted task.</returns>
        /// <remarks>
        /// <para>Reads an integral GetNoOfSelectedPlates count from zero through 1,000,000. A positive count calls void GetSelectedPlates with an Int32 SAFEARRAY and integer zero for native selection order. The buffer must contain the reported number of unique positive IDs. A replacement array or nonzero lower bound is supported. The count is checked again before returning the result.</para>
        /// <para>Native reads and validation finish synchronously before the task is returned. Invocation can block. The task preserves the original validation or native exception.</para>
        /// <para>Runs on the wrapper's constructing COM thread under one current-binding operation. Reacquire the adapter after refresh. External edits that leave the count unchanged can affect the read. These calls observe the selection without changing it.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or the native count or ID array is malformed or inconsistent. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native exception and HRESULT are preserved. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected Geometry binding lacks a required native signature. The task faults.</exception>
        /// <example><code>
        /// var ids = wrapper.Geometry.GetSelectedPlatesListAsync().GetAwaiter().GetResult();
        /// foreach (int id in ids) Console.WriteLine(id);
        /// </code></example>
        Task<int[]> GetSelectedPlatesListAsync();

        /// <summary>Maps selected analytical member numbers to caller-supplied beam objects.</summary>
        /// <param name="fromModelBeams">A non-null beam sequence. Each selected ID uses the first supplied beam with that ID.</param>
        /// <returns>A fresh set containing the matching supplied <see cref="Beam"/> references and one <see langword="null"/> entry if any selected ID is missing. An empty selection returns an empty set. Set iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads an integral GetNoOfSelectedBeams count from zero through 1,000,000. A positive count calls void GetSelectedBeams with an Int32 SAFEARRAY and integer zero for native selection order. The buffer must contain the reported number of unique positive IDs. A replacement array or nonzero lower bound is supported. The count is checked again before returning the result.</para>
        /// <para>Enumerates the supplied sequence at most once and stops when every selected ID has a match. The only native reads are for the selected IDs and their counts. Supplied incidence and other metadata remain as provided.</para>
        /// <para>The set uses the Beam ID equality contract. Remove a beam from the set before changing its ID and reinsert it after the change.</para>
        /// <para>Runs on the wrapper's constructing COM thread under one current-binding operation. Reacquire the adapter after refresh. External edits that leave the count unchanged can affect the read. These calls observe the selection without changing it.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The supplied beam sequence is null.</exception>
        /// <exception cref="ArgumentException">An inspected sequence element is null.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or the native count or ID array is malformed or inconsistent.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native exception and HRESULT are preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected Geometry binding lacks a required native signature.</exception>
        /// <example><code>
        /// var beams = new[] { new StaadPro.Interop.Core.Entities.Beam { Id = 3 } };
        /// foreach (var beam in wrapper.Geometry.GetSelectedBeamsExt(beams))
        ///     if (beam != null) Console.WriteLine(beam.Id);
        /// </code></example>
        HashSet<Beam> GetSelectedBeamsExt(IEnumerable<Beam> fromModelBeams);

        /// <summary>Reads a detached analytical member with its native start and end nodes.</summary>
        /// <param name="beamNumber">Positive analytical member number. Zero represents no member and skips native calls.</param>
        /// <returns>A new beam with the requested ID and two detached endpoints, or <see langword="null"/> for zero.</returns>
        /// <remarks>
        /// <para>Reads member incidence and then the two finite global XYZ positions in OpenSTAAD length units. Preserves native start and end order. Beta angle and design metadata are not queried.</para>
        /// <para>OpenSTAAD must report integral zero success from <c>GetMemberIncidence</c>. Failed status and malformed outputs stop the read without exposing a partial native result.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire Geometry after refresh. The call observes the model without changing it. Coordinate external edits with the owning thread.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="beamNumber"/> is negative.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, native incidence failed, or returned values are unwritten or invalid.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native failure and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// var beam = wrapper.Geometry.GetBeam(17);
        /// if (beam != null) Console.WriteLine(beam.StartNode.Id);
        /// </code></example>
        Beam GetBeam(int beamNumber);

        /// <summary>Reads member incidence and resolves its ends against supplied nodes.</summary>
        /// <param name="bId">Positive analytical member number. Zero returns null without reading incidence or enumerating the supplied nodes.</param>
        /// <param name="fromModelNodes">Non-null node sequence for a positive member number. The first matching object for each node ID is used.</param>
        /// <returns>A new beam with the requested ID and the matching supplied references. A missing endpoint is null. A zero member number returns null.</returns>
        /// <remarks>
        /// <para>Reads only native member incidence. Enumerates supplied nodes at most once and stops when both endpoints are found. It performs no coordinate queries or conversion and leaves supplied objects unchanged. Beta and design metadata are not queried.</para>
        /// <para>OpenSTAAD must report integral zero success from <c>GetMemberIncidence</c>. Failed status and malformed outputs stop the read without exposing a partial native result.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire Geometry after refresh. The call observes the model without changing it. Coordinate external edits with the owning thread.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="bId"/> is negative.</exception>
        /// <exception cref="ArgumentNullException">A required supplied sequence is null.</exception>
        /// <exception cref="ArgumentException">An inspected supplied node is null.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, native incidence failed, or returned values are unwritten or invalid.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native failure and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// var nodes = new[] { new StaadPro.Interop.Core.Entities.Node(11, 0, 0, 0) };
        /// var beam = wrapper.Geometry.GetBeam(17, nodes);
        /// if (beam?.StartNode != null) Console.WriteLine(beam.StartNode.Id);
        /// </code></example>
        Beam GetBeam(int bId, IEnumerable<Node> fromModelNodes);

        /// <summary>Reads a detached plate and its native incidence coordinates.</summary>
        /// <param name="pId">Positive analytical plate element number.</param>
        /// <returns>A new plate with the requested ID and detached A/B/C/D nodes. D is null for an absent fourth node. A repeated D shares the corresponding earlier node reference.</returns>
        /// <remarks>
        /// <para>The first three node IDs must be distinct and positive. D can be zero or a positive ID, including a repeated closing node. Queries each unique positive node ID once. Coordinates are written finite global XYZ values in OpenSTAAD length units.</para>
        /// <para>OpenSTAAD must report integral zero success from <c>GetPlateIncidence</c>. Failed status and malformed outputs stop the read without exposing a partial native result.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire Geometry after refresh. The call observes the model without changing it. Coordinate external edits with the owning thread.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="pId"/> is nonpositive.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, native incidence failed, or returned values are unwritten or invalid.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native failure and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// var plate = wrapper.Geometry.GetPlate(17);
        /// Console.WriteLine(plate.A.Id);
        /// </code></example>
        Plate GetPlate(int pId);

        /// <summary>Reads native plate incidence and resolves its corners against supplied nodes.</summary>
        /// <param name="pId">Positive analytical plate element number.</param>
        /// <param name="fromModelNodes">Non-null node sequence. The first matching object for each positive incidence ID is used.</param>
        /// <returns>A new plate with matching supplied references in A/B/C/D order. Unmatched nodes and a zero D use null. A repeated D shares its earlier matching reference.</returns>
        /// <remarks>
        /// <para>Reads and validates native incidence before matching supplied nodes. Enumerates the sequence at most once and stops once all required IDs match. No coordinate read or conversion occurs. Supplied nodes are left unchanged.</para>
        /// <para>OpenSTAAD must report integral zero success from <c>GetPlateIncidence</c>. Failed status and malformed outputs stop the read without exposing a partial native result.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire Geometry after refresh. The call observes the model without changing it. Coordinate external edits with the owning thread.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="pId"/> is nonpositive.</exception>
        /// <exception cref="ArgumentNullException">A required supplied sequence is null.</exception>
        /// <exception cref="ArgumentException">An inspected supplied node is null.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, native incidence failed, or returned values are unwritten or invalid.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native failure and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// var nodes = new[] { new StaadPro.Interop.Core.Entities.Node(11, 0, 0, 0) };
        /// var plate = wrapper.Geometry.GetPlate(17, nodes);
        /// if (plate.A != null) Console.WriteLine(plate.A.Id);
        /// </code></example>
        Plate GetPlate(int pId, IEnumerable<Node> fromModelNodes);

        /// <summary>Reads an eager, ordered snapshot of the unique native plate corners.</summary>
        /// <param name="pId">Positive analytical plate element number.</param>
        /// <returns>A detached sequence of three or four nodes in first-seen A/B/C/D order. A zero or repeated D adds no entry. Re-enumerating the result makes no native calls.</returns>
        /// <remarks>
        /// <para>Requires three distinct positive A/B/C IDs. Each distinct corner ID is queried once and must yield finite global XYZ coordinates in OpenSTAAD length units.</para>
        /// <para>OpenSTAAD must report integral zero success from <c>GetPlateIncidence</c>. Failed status and malformed outputs stop the read without exposing a partial native result.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire Geometry after refresh. The call observes the model without changing it. Coordinate external edits with the owning thread.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="pId"/> is nonpositive.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, native incidence failed, or returned values are unwritten or invalid.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native failure and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// foreach (var node in wrapper.Geometry.GetPlateIncidence(17))
        ///     Console.WriteLine($"{node.Id}: ({node.X}, {node.Y}, {node.Z})");
        /// </code></example>
        IEnumerable<Node> GetPlateIncidence(int pId);

        /// <summary>Reads the currently selected analytical members with their native incidence and coordinates.</summary>
        /// <returns>A fresh set of detached Beam objects, or an empty set when the selection is empty. Shared node IDs reuse one detached node within this call. Set iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads and validates selected analytical member IDs and their incidence before resolving nodes. Native selection counts are bounded at 1,000,000. Preserves native start/end order and requires distinct positive endpoint IDs. Beta angle and design metadata keep their default values.</para>
        /// <para>Reads finite global XYZ coordinates in OpenSTAAD length units once for each distinct incident node. A failed native read stops the operation before a partial set can be returned.</para>
        /// <para>Uses one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire Geometry after refresh. The query does not change model geometry or selection and may observe external edits between native calls.</para>
        /// <para>A beam's ID controls set equality. Remove a beam from the set before changing its ID and reinsert it afterward.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native selection, incidence or coordinate output is unsuccessful or invalid.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native failure and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// foreach (var item in wrapper.Geometry.GetSelectedBeamsExt())
        ///     Console.WriteLine(item.Id);
        /// </code></example>
        HashSet<Beam> GetSelectedBeamsExt();

        /// <summary>Reads selected analytical member incidence and matches its nodes against caller-supplied data.</summary>
        /// <param name="fromModelNodes">Non-null node sequence. The first supplied reference for each required positive node ID is used.</param>
        /// <returns>A fresh set of detached Beam objects, or an empty set when the selection is empty. Unmatched node slots are null. Set iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads and validates selected analytical member IDs and their incidence before resolving nodes. Native selection counts are bounded at 1,000,000. Preserves native start/end order and requires distinct positive endpoint IDs. Beta angle and design metadata keep their default values.</para>
        /// <para>Enumerates the supplied sequence at most once, stopping when all incidence IDs match. An empty selection skips enumeration. Supplied nodes retain their coordinates and identity. No native coordinate reads occur.</para>
        /// <para>Uses one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire Geometry after refresh. The query does not change model geometry or selection and may observe external edits between native calls.</para>
        /// <para>A beam's ID controls set equality. Remove a beam from the set before changing its ID and reinsert it afterward.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The supplied node sequence is null.</exception>
        /// <exception cref="ArgumentException">An inspected supplied node is null.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native selection, incidence or coordinate output is unsuccessful or invalid.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native failure and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// var nodes = new[] { new StaadPro.Interop.Core.Entities.Node(11, 2, 0, 0) };
        /// foreach (var item in wrapper.Geometry.GetSelectedBeamsExt(nodes))
        ///     Console.WriteLine(item.Id);
        /// </code></example>
        HashSet<Beam> GetSelectedBeamsExt(IEnumerable<Node> fromModelNodes);

        /// <summary>Reads the currently selected plates with their native incidence and coordinates.</summary>
        /// <returns>A fresh set of detached Plate objects, or an empty set when the selection is empty. Shared node IDs reuse one detached node within this call. Set iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads and validates selected plate IDs and their incidence before resolving nodes. Native selection counts are bounded at 1,000,000. Preserves A/B/C/D slots. A zero D is null. A repeated D shares the earlier reference when the node is available.</para>
        /// <para>Reads finite global XYZ coordinates in OpenSTAAD length units once for each distinct incident node. A failed native read stops the operation before a partial set can be returned.</para>
        /// <para>Uses one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire Geometry after refresh. The query does not change model geometry or selection and may observe external edits between native calls.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native selection, incidence or coordinate output is unsuccessful or invalid.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native failure and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// foreach (var item in wrapper.Geometry.GetSelectedPlatesExt())
        ///     Console.WriteLine(item.Id);
        /// </code></example>
        HashSet<Plate> GetSelectedPlatesExt();

        /// <summary>Reads selected plate incidence and matches its nodes against caller-supplied data.</summary>
        /// <param name="fromModelNodes">Non-null node sequence. The first supplied reference for each required positive node ID is used.</param>
        /// <returns>A fresh set of detached Plate objects, or an empty set when the selection is empty. Unmatched node slots are null. Set iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads and validates selected plate IDs and their incidence before resolving nodes. Native selection counts are bounded at 1,000,000. Preserves A/B/C/D slots. A zero D is null. A repeated D shares the earlier reference when the node is available.</para>
        /// <para>Enumerates the supplied sequence at most once, stopping when all incidence IDs match. An empty selection skips enumeration. Supplied nodes retain their coordinates and identity. No native coordinate reads occur.</para>
        /// <para>Uses one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire Geometry after refresh. The query does not change model geometry or selection and may observe external edits between native calls.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The supplied node sequence is null.</exception>
        /// <exception cref="ArgumentException">An inspected supplied node is null.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native selection, incidence or coordinate output is unsuccessful or invalid.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native failure and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// var nodes = new[] { new StaadPro.Interop.Core.Entities.Node(11, 2, 0, 0) };
        /// foreach (var item in wrapper.Geometry.GetSelectedPlatesExt(nodes))
        ///     Console.WriteLine(item.Id);
        /// </code></example>
        HashSet<Plate> GetSelectedPlatesExt(IEnumerable<Node> fromModelNodes);

        /// <summary>Finds the first supplied beam with the requested analytical member ID.</summary>
        /// <param name="bId">Positive beam ID to match. Zero returns null without enumerating the supplied sequence.</param>
        /// <param name="fromModelNodes">Non-null sequence for a positive ID. The lookup stops at the first matching beam.</param>
        /// <returns>The original supplied beam reference, or <see langword="null"/> when the ID is zero or absent.</returns>
        /// <remarks>
        /// <para>Uses only the supplied metadata. Performs no native selection, incidence or coordinate read. Preserves the object's endpoints, beta angle and other metadata as supplied.</para>
        /// <para>Runs under the current Geometry binding guard. Invoke on the wrapper's constructing thread and reacquire the adapter after refresh.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The beam ID is negative.</exception>
        /// <exception cref="ArgumentNullException">The sequence is null for a positive ID.</exception>
        /// <exception cref="ArgumentException">An inspected supplied beam is null.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid.</exception>
        /// <example><code>
        /// var beams = new[] { new StaadPro.Interop.Core.Entities.Beam { Id = 42 } };
        /// var beam = wrapper.Geometry.GetBeam(42, beams);
        /// if (beam != null) Console.WriteLine(beam.Id);
        /// </code></example>
        Beam GetBeam(int bId, IEnumerable<Beam> fromModelNodes);

        /// <summary>Reads the currently selected IDs for one supported entity family.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <returns>A fresh set of unique positive IDs, or an empty set when those entities are unselected. Iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Uses the same native selection count and ID list as the corresponding typed selector. Counts are bounded at 1,000,000 and verified after filling a positive, unique ID list. No incidence or coordinate read occurs.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire Geometry after refresh. Other wrappers, raw COM access and external selection edits are outside this guard.</para>
        /// </remarks>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid or native output fails qualification.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The native error propagates with its original HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// foreach (int id in wrapper.Geometry.GetSelectedEntitiesIds&lt;StaadPro.Interop.Core.Entities.Node&gt;())
        ///     Console.WriteLine(id);
        /// </code></example>
        HashSet<int> GetSelectedEntitiesIds<T>() where T : class, IEntity;

        /// <summary>Reads the currently selected entities and hydrates their geometry from the native model.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <returns>A fresh set of detached entities, or an empty set for an empty selection. Iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads the selected IDs before hydration. Nodes have finite global coordinates in OpenSTAAD length units. Beams and plates use native incidence and share one detached node per incident ID within the result. A qualification error aborts the read before any partial set is returned.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire Geometry after refresh. Other wrappers, raw COM access and external selection edits are outside this guard.</para>
        /// <para>Entity IDs control set equality. Remove an entity from its set before changing its ID and reinsert it afterward.</para>
        /// </remarks>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid or native output fails qualification.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The native error propagates with its original HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// foreach (var beam in wrapper.Geometry.GetSelectedEntities&lt;StaadPro.Interop.Core.Entities.Beam&gt;())
        ///     Console.WriteLine($"{beam.Id}: {beam.StartNode.Id} to {beam.EndNode.Id}");
        /// </code></example>
        HashSet<T> GetSelectedEntities<T>() where T : class, IEntity;

        /// <summary>Reads the current selection and resolves selected or incident nodes from caller-supplied nodes.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="fromModelNodes">A non-null node sequence. Each required ID uses the first supplied node with that ID.</param>
        /// <returns>A fresh set, or an empty set for an empty selection. A node set includes one null entry if any selected ID is absent. Beam and plate sets preserve every selected entity and leave unmatched or absent incidence slots null. Iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads selected IDs and, for beams and plates, qualifies native incidence before enumeration. Enumerates the sequence at most once and stops when all required nodes are found. An empty selection skips enumeration. Supplied node references and coordinates are preserved without reading native coordinates.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire Geometry after refresh. Other wrappers, raw COM access and external selection edits are outside this guard.</para>
        /// <para>Entity IDs control set equality. Remove an entity from its set before changing its ID and reinsert it afterward.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="fromModelNodes"/> is null.</exception>
        /// <exception cref="ArgumentException">An inspected item in <paramref name="fromModelNodes"/> is null.</exception>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid or native output fails qualification.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The native error propagates with its original HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// var nodes = new[] { new StaadPro.Interop.Core.Entities.Node(11, 2, 0, 0) };
        /// foreach (var plate in wrapper.Geometry.GetSelectedEntities&lt;StaadPro.Interop.Core.Entities.Plate&gt;(fromModelNodes: nodes))
        ///     Console.WriteLine(plate.A?.Id);
        /// </code></example>
        HashSet<T> GetSelectedEntities<T>(IEnumerable<Node> fromModelNodes) where T : class, IEntity;

        /// <summary>Reads the currently selected IDs and returns the result as a settled task.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <returns>A completed task holding a fresh set of unique positive IDs, or a faulted task on failure. An empty selection produces an empty set. Iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Uses the same native selection count and ID list as the corresponding typed selector. Counts are bounded at 1,000,000 and verified after filling a positive, unique ID list. No incidence or coordinate read occurs.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire Geometry after refresh. Other wrappers, raw COM access and external selection edits are outside this guard.</para>
        /// <para>The native query completes on the calling thread before the task is returned. The task does not schedule background COM work. Await it to observe any validation, binding or native exception.</para>
        /// </remarks>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported. The task faults.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid or native output fails qualification. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The native error propagates with its original HRESULT. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature. The task faults.</exception>
        /// <example><code>
        /// var ids = wrapper.Geometry.GetSelectedEntitiesIdsAsync&lt;StaadPro.Interop.Core.Entities.Plate&gt;().GetAwaiter().GetResult();
        /// Console.WriteLine(ids.Count);
        /// </code></example>
        Task<HashSet<int>> GetSelectedEntitiesIdsAsync<T>() where T : class, IEntity;

        /// <summary>Hydrates the currently selected native entities and returns the result as a settled task.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="nThreads">A compatibility value from 1 through 512 inclusive. The value is validated and does not create worker threads.</param>
        /// <returns>A completed task holding a fresh set of detached entities, or a faulted task on failure. An empty selection produces an empty set. Iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads the selected IDs before hydration. Nodes have finite global coordinates in OpenSTAAD length units. Beams and plates use native incidence and share one detached node per incident ID within the result. A qualification error aborts the read before any partial set is returned.</para>
        /// <para>Runs under one current Geometry binding operation on the wrapper's constructing COM thread. Reacquire Geometry after refresh. Other wrappers, raw COM access and external selection edits are outside this guard.</para>
        /// <para>Selection and hydration complete on the calling thread before the task is returned. Await it to observe any validation, binding or native exception.</para>
        /// <para>Entity IDs control set equality. Remove an entity from its set before changing its ID and reinsert it afterward.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="nThreads"/> is outside 1 through 512. The task faults.</exception>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported. The task faults.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid or native output fails qualification. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The native error propagates with its original HRESULT. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature. The task faults.</exception>
        /// <example><code>
        /// var beams = wrapper.Geometry.GetSelectedEntitiesAsync&lt;StaadPro.Interop.Core.Entities.Beam&gt;(nThreads: 1).GetAwaiter().GetResult();
        /// Console.WriteLine(beams.Count);
        /// </code></example>
        Task<HashSet<T>> GetSelectedEntitiesAsync<T>(int nThreads) where T : class, IEntity;

        /// <summary>Reads the model-wide IDs for one supported entity family and returns a settled task.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <returns>A completed task with a fresh set of unique positive IDs, or a faulted task on failure. An empty inventory gives an empty set. Set iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads the model-wide count and native ID list for the requested family. Counts must be between zero and 1,000,000. Rechecks a positive count after reading its list of unique positive IDs.</para>
        /// <para>The ID query makes no incidence or coordinate calls.</para>
        /// <para>Use the wrapper's constructing COM thread and current Geometry binding. Reacquire Geometry after refresh. Other wrappers, raw OpenSTAAD access and external model edits are outside this guard.</para>
        /// <para>Completes validation and any native reads before returning a completed or faulted task. Await the task to observe failures. No worker COM calls are scheduled.</para>
        /// </remarks>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported. The task faults.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native output fails qualification. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. Its original exception and HRESULT are preserved. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature. The task faults.</exception>
        /// <example><code>
        /// var beamIds = wrapper.Geometry.GetAllEntitiesIdsAsync&lt;StaadPro.Interop.Core.Entities.Beam&gt;().GetAwaiter().GetResult();
        /// Console.WriteLine(beamIds.Count);
        /// </code></example>
        Task<HashSet<int>> GetAllEntitiesIdsAsync<T>() where T : class, IEntity;

        /// <summary>Hydrates all model entities of the requested type and returns a settled task.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="nThreads">A compatibility value from 1 through 512 inclusive. The value is validated. Core performs native work sequentially.</param>
        /// <returns>A completed task with a detached entity set, or a faulted task on failure. An empty inventory gives an empty set.</returns>
        /// <remarks>
        /// <para>Captures the qualified ID inventory and hydrates it under one Geometry operation. External edits can still affect later native calls. Failed reads return no partial set.</para>
        /// <para>Reads finite global coordinates in OpenSTAAD length units. Beams and plates preserve native incidence order and share one detached node per incident ID within the result. Other entity metadata keeps its default values.</para>
        /// <para>The set has unspecified iteration order. Keep entity IDs unchanged while the objects belong to the set.</para>
        /// <para>Use the wrapper's constructing COM thread and current Geometry binding. Reacquire Geometry after refresh. Other wrappers, raw OpenSTAAD access and external model edits are outside this guard.</para>
        /// <para>Completes validation and any native reads before returning a completed or faulted task. Await the task to observe failures. No worker COM calls are scheduled.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="nThreads"/> is outside 1 through 512. The task faults.</exception>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported. The task faults.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native output fails qualification. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. Its original exception and HRESULT are preserved. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature. The task faults.</exception>
        /// <example><code>
        /// var plates = wrapper.Geometry.GetAllEntitiesAsync&lt;StaadPro.Interop.Core.Entities.Plate&gt;(nThreads: 1).GetAwaiter().GetResult();
        /// Console.WriteLine(plates.Count);
        /// </code></example>
        Task<HashSet<T>> GetAllEntitiesAsync<T>(int nThreads) where T : class, IEntity;

        /// <summary>Hydrates entities by their supplied IDs and returns a settled task.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="entitiesIds">A non-null sequence of at most 1,000,000 IDs, including duplicates. Negative values and zero plate IDs are invalid. A zero node or beam ID contributes one null entry without a native read for that ID.</param>
        /// <param name="nThreads">A compatibility value from 1 through 512 inclusive. The value is validated. Core performs native work sequentially.</param>
        /// <returns>A completed task with a detached entity set, or a faulted task on failure. An empty request gives an empty set.</returns>
        /// <remarks>
        /// <para>Enumerates the supplied sequence once under the binding guard and validates all IDs before reading entities. Only the first occurrence of each ID is used. No inventory or selection lookup occurs. An empty request makes no native calls. Sequence and native errors propagate without a partial set.</para>
        /// <para>Reads finite global coordinates in OpenSTAAD length units. Beams and plates preserve native incidence order and share one detached node per incident ID within the result. Other entity metadata keeps its default values.</para>
        /// <para>The set has unspecified iteration order. Keep entity IDs unchanged while the objects belong to the set.</para>
        /// <para>Use the wrapper's constructing COM thread and current Geometry binding. Reacquire Geometry after refresh. Other wrappers, raw OpenSTAAD access and external model edits are outside this guard.</para>
        /// <para>Completes validation and any native reads before returning a completed or faulted task. Await the task to observe failures. No worker COM calls are scheduled.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="entitiesIds"/> is null. The task faults.</exception>
        /// <exception cref="ArgumentException"><paramref name="entitiesIds"/> exceeds the 1,000,000-item limit. The task faults.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="nThreads"/> is outside 1 through 512, or <paramref name="entitiesIds"/> contains a negative ID or a zero plate ID. The task faults.</exception>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported. The task faults.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native output fails qualification. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. Its original exception and HRESULT are preserved. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature. The task faults.</exception>
        /// <example><code>
        /// var nodes = wrapper.Geometry.GetEntitiesAsync&lt;StaadPro.Interop.Core.Entities.Node&gt;(entitiesIds: new[] { 3, 17 }, nThreads: 1).GetAwaiter().GetResult();
        /// foreach (var node in nodes) Console.WriteLine(node.Id);
        /// </code></example>
        Task<HashSet<T>> GetEntitiesAsync<T>(IEnumerable<int> entitiesIds, int nThreads) where T : class, IEntity;

        /// <summary>Hydrates all model entities of the requested type.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="nThreads">A compatibility value from 1 through 512 inclusive. The value is validated. Core performs native work sequentially.</param>
        /// <returns>A fresh set of detached entities, or an empty set for an empty inventory.</returns>
        /// <remarks>
        /// <para>Captures the qualified ID inventory and hydrates it under one Geometry operation. External edits can still affect later native calls. Failed reads return no partial set.</para>
        /// <para>Reads finite global coordinates in OpenSTAAD length units. Beams and plates preserve native incidence order and share one detached node per incident ID within the result. Other entity metadata keeps its default values.</para>
        /// <para>The set has unspecified iteration order. Keep entity IDs unchanged while the objects belong to the set.</para>
        /// <para>Use the wrapper's constructing COM thread and current Geometry binding. Reacquire Geometry after refresh. Other wrappers, raw OpenSTAAD access and external model edits are outside this guard.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="nThreads"/> is outside 1 through 512.</exception>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native output fails qualification.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. Its original exception and HRESULT are preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// foreach (var beam in wrapper.Geometry.GetAllEntities&lt;StaadPro.Interop.Core.Entities.Beam&gt;(nThreads: 1))
        ///     Console.WriteLine($"{beam.Id} connects {beam.StartNode.Id} and {beam.EndNode.Id}");
        /// </code></example>
        HashSet<T> GetAllEntities<T>(int nThreads) where T : class, IEntity;

        /// <summary>Hydrates entities by their supplied IDs.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="entitiesIds">A non-null sequence of at most 1,000,000 IDs, including duplicates. Negative values and zero plate IDs are invalid. A zero node or beam ID contributes one null entry without a native read for that ID.</param>
        /// <param name="nThreads">A compatibility value from 1 through 512 inclusive. The value is validated. Core performs native work sequentially.</param>
        /// <returns>A fresh set of detached entities, or an empty set for an empty request.</returns>
        /// <remarks>
        /// <para>Enumerates the supplied sequence once under the binding guard and validates all IDs before reading entities. Only the first occurrence of each ID is used. No inventory or selection lookup occurs. An empty request makes no native calls. Sequence and native errors propagate without a partial set.</para>
        /// <para>Reads finite global coordinates in OpenSTAAD length units. Beams and plates preserve native incidence order and share one detached node per incident ID within the result. Other entity metadata keeps its default values.</para>
        /// <para>The set has unspecified iteration order. Keep entity IDs unchanged while the objects belong to the set.</para>
        /// <para>Use the wrapper's constructing COM thread and current Geometry binding. Reacquire Geometry after refresh. Other wrappers, raw OpenSTAAD access and external model edits are outside this guard.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="entitiesIds"/> is null.</exception>
        /// <exception cref="ArgumentException"><paramref name="entitiesIds"/> exceeds the 1,000,000-item limit.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="nThreads"/> is outside 1 through 512, or <paramref name="entitiesIds"/> contains a negative ID or a zero plate ID.</exception>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native output fails qualification.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. Its original exception and HRESULT are preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// foreach (var plate in wrapper.Geometry.GetEntities&lt;StaadPro.Interop.Core.Entities.Plate&gt;(entitiesIds: new[] { 17 }, nThreads: 1))
        ///     Console.WriteLine(plate.A.Id);
        /// </code></example>
        HashSet<T> GetEntities<T>(IEnumerable<int> entitiesIds, int nThreads) where T : class, IEntity;

        /// <summary>Reads the model-wide IDs of one supported entity family.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <returns>A fresh set of unique positive IDs. An empty native inventory gives an empty set. Set iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads the native count and ID array for the requested family. A count from zero through 1,000,000 is accepted. A positive count must match a one-dimensional Int32 array of unique positive IDs and is checked again after filling the array.</para>
        /// <para>The query reads IDs without incidence or coordinate lookups.</para>
        /// <para>Uses the current Geometry binding on the wrapper's constructing COM thread. Reacquire Geometry after refresh. External model editing and raw native calls are outside the binding guard.</para>
        /// </remarks>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native output fails qualification.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. The original exception and HRESULT are preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The Geometry binding lacks a required native signature.</exception>
        /// <example><code>
        /// var ids = wrapper.Geometry.GetAllEntitiesIds&lt;StaadPro.Interop.Core.Entities.Plate&gt;();
        /// Console.WriteLine(ids.Count);
        /// </code></example>
        HashSet<int> GetAllEntitiesIds<T>() where T : class, IEntity;

        /// <summary>Reads the full model inventory and hydrates entities using supplied nodes.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="allNodes">Non-null sequence of caller-supplied nodes with the desired coordinates and IDs.</param>
        /// <param name="nThreads">A compatibility value from 1 through 512 inclusive. Core validates it and performs the read sequentially.</param>
        /// <returns>A fresh set of original supplied nodes or detached beams or plates. An empty inventory gives an empty set.</returns>
        /// <remarks>
        /// <para>Captures the qualified model-wide ID inventory and resolves the entities under a single Geometry operation. An empty inventory skips supplied-node enumeration.</para>
        /// <para>Enumerates supplied nodes at most once and stops after matching all required IDs. The first matching reference for each ID is reused with its existing coordinates. Node queries return those references and one null entry for any missing IDs. Beam and plate queries qualify native incidence, retain all selected entities and leave missing endpoint or corner slots null. The operation makes no native coordinate reads.</para>
        /// <para>Sets have unspecified iteration order. Preserve entity IDs while their objects belong to the set.</para>
        /// <para>Uses the current Geometry binding on the wrapper's constructing COM thread. Reacquire Geometry after refresh. External model editing and raw native calls are outside the binding guard.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="allNodes"/> is null.</exception>
        /// <exception cref="ArgumentException">A visited node is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="nThreads"/> is outside 1 through 512.</exception>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native output fails qualification.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. The original exception and HRESULT are preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The Geometry binding lacks a required native signature.</exception>
        /// <example><code>
        /// var known = new[] { new StaadPro.Interop.Core.Entities.Node(11, 2, 0, 0) };
        /// foreach (var beam in wrapper.Geometry.GetAllEntities&lt;StaadPro.Interop.Core.Entities.Beam&gt;(allNodes: known, nThreads: 1))
        ///     Console.WriteLine(beam.StartNode?.Id);
        /// </code></example>
        HashSet<T> GetAllEntities<T>(IEnumerable<Node> allNodes, int nThreads) where T : class, IEntity;

        /// <summary>Hydrates entities by ID using supplied nodes.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="entitiesIds">Non-null sequence of at most 1,000,000 IDs, including duplicates. Node queries match exact supplied IDs, including zero or negative IDs. Negative beam IDs and nonpositive plate IDs are invalid. A zero beam ID contributes one null entry.</param>
        /// <param name="allNodes">Non-null sequence of caller-supplied nodes with the desired coordinates and IDs.</param>
        /// <param name="nThreads">A compatibility value from 1 through 512 inclusive. Core validates it and performs the read sequentially.</param>
        /// <returns>A fresh set of original supplied nodes or detached beams or plates. An empty request gives an empty set.</returns>
        /// <remarks>
        /// <para>Captures the ID sequence once and deduplicates in first-occurrence order before any native call. The method uses explicit IDs without an inventory or selection lookup. A node request matches the supplied collection entirely in managed code. Empty requests skip both dispatch and supplied-node enumeration.</para>
        /// <para>Enumerates supplied nodes at most once and stops after matching all required IDs. The first matching reference for each ID is reused with its existing coordinates. Node queries return those references and one null entry for any missing IDs. Beam and plate queries qualify native incidence, retain all selected entities and leave missing endpoint or corner slots null. The operation makes no native coordinate reads.</para>
        /// <para>Sets have unspecified iteration order. Preserve entity IDs while their objects belong to the set.</para>
        /// <para>Uses the current Geometry binding on the wrapper's constructing COM thread. Reacquire Geometry after refresh. External model editing and raw native calls are outside the binding guard.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="entitiesIds"/> or <paramref name="allNodes"/> is null.</exception>
        /// <exception cref="ArgumentException">A visited node is null or <paramref name="entitiesIds"/> exceeds 1,000,000 entries.</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="nThreads"/> is outside 1 through 512, or a beam or plate ID is invalid.</exception>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native output fails qualification.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. The original exception and HRESULT are preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The Geometry binding lacks a required native signature.</exception>
        /// <example><code>
        /// var known = new[] { new StaadPro.Interop.Core.Entities.Node(3, 2, 0, 0) };
        /// var nodes = wrapper.Geometry.GetEntities&lt;StaadPro.Interop.Core.Entities.Node&gt;(entitiesIds: new[] { 3, 17 }, allNodes: known, nThreads: 1);
        /// foreach (var node in nodes) Console.WriteLine(node?.Id);
        /// </code></example>
        HashSet<T> GetEntities<T>(IEnumerable<int> entitiesIds, IEnumerable<Node> allNodes, int nThreads) where T : class, IEntity;

        /// <summary>Reads the complete analytical member ID inventory as a settled task.</summary>
        /// <returns>A completed task with a detached array of unique positive IDs in native order, or a faulted task on failure. A native count of zero gives an empty array.</returns>
        /// <remarks>
        /// <para>Uses <c>GetMemberCount</c> and the void <c>GetBeamList</c> call.</para>
        /// <para>Reads the native count and ID array for the requested family. A count from zero through 1,000,000 is accepted. A positive count must match a one-dimensional Int32 array of unique positive IDs and is checked again after filling the array.</para>
        /// <para>Re-enumeration makes no native calls. Replacement arrays and nonzero native lower bounds are supported.</para>
        /// <para>Uses the current Geometry binding on the wrapper's constructing COM thread. Reacquire Geometry after refresh. External model editing and raw native calls are outside the binding guard.</para>
        /// <para>The native read finishes on the calling thread before the task is returned. Await the task to observe validation, binding or native failures.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native output fails qualification. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. The original exception and HRESULT are preserved. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The Geometry binding lacks a required native signature. The task faults.</exception>
        /// <example><code>
        /// var ids = wrapper.Geometry.GetAllBeamsListAsync().GetAwaiter().GetResult();
        /// foreach (int id in ids) Console.WriteLine(id);
        /// </code></example>
        Task<int[]> GetAllBeamsListAsync();

        /// <summary>Reads the complete node ID inventory as a settled task.</summary>
        /// <returns>A completed task with a detached array of unique positive IDs in native order, or a faulted task on failure. A native count of zero gives an empty array.</returns>
        /// <remarks>
        /// <para>Uses <c>GetNodeCount</c> and the void <c>GetNodeList</c> call.</para>
        /// <para>Reads the native count and ID array for the requested family. A count from zero through 1,000,000 is accepted. A positive count must match a one-dimensional Int32 array of unique positive IDs and is checked again after filling the array.</para>
        /// <para>Re-enumeration makes no native calls. Replacement arrays and nonzero native lower bounds are supported.</para>
        /// <para>Uses the current Geometry binding on the wrapper's constructing COM thread. Reacquire Geometry after refresh. External model editing and raw native calls are outside the binding guard.</para>
        /// <para>The native read finishes on the calling thread before the task is returned. Await the task to observe validation, binding or native failures.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native output fails qualification. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. The original exception and HRESULT are preserved. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The Geometry binding lacks a required native signature. The task faults.</exception>
        /// <example><code>
        /// var ids = wrapper.Geometry.GetAllNodesListAsync().GetAwaiter().GetResult();
        /// foreach (int id in ids) Console.WriteLine(id);
        /// </code></example>
        Task<int[]> GetAllNodesListAsync();

        /// <summary>Reads the complete plate ID inventory as a settled task.</summary>
        /// <returns>A completed task with a detached array of unique positive IDs in native order, or a faulted task on failure. A native count of zero gives an empty array.</returns>
        /// <remarks>
        /// <para>Uses <c>GetPlateCount</c> and the void <c>GetPlateList</c> call.</para>
        /// <para>Reads the native count and ID array for the requested family. A count from zero through 1,000,000 is accepted. A positive count must match a one-dimensional Int32 array of unique positive IDs and is checked again after filling the array.</para>
        /// <para>Re-enumeration makes no native calls. Replacement arrays and nonzero native lower bounds are supported.</para>
        /// <para>Uses the current Geometry binding on the wrapper's constructing COM thread. Reacquire Geometry after refresh. External model editing and raw native calls are outside the binding guard.</para>
        /// <para>The native read finishes on the calling thread before the task is returned. Await the task to observe validation, binding or native failures.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native output fails qualification. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. The original exception and HRESULT are preserved. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The Geometry binding lacks a required native signature. The task faults.</exception>
        /// <example><code>
        /// var ids = wrapper.Geometry.GetAllPlatesListAsync().GetAwaiter().GetResult();
        /// foreach (int id in ids) Console.WriteLine(id);
        /// </code></example>
        Task<int[]> GetAllPlatesListAsync();

        /// <summary>Reads the complete solid ID inventory as a settled task.</summary>
        /// <returns>A completed task with a detached array of unique positive IDs in native order, or a faulted task on failure. A native count of zero gives an empty array.</returns>
        /// <remarks>
        /// <para>Uses <c>GetSolidCount</c> and the void <c>GetSolidList</c> call.</para>
        /// <para>Reads the native count and ID array for the requested family. A count from zero through 1,000,000 is accepted. A positive count must match a one-dimensional Int32 array of unique positive IDs and is checked again after filling the array.</para>
        /// <para>Re-enumeration makes no native calls. Replacement arrays and nonzero native lower bounds are supported.</para>
        /// <para>Uses the current Geometry binding on the wrapper's constructing COM thread. Reacquire Geometry after refresh. External model editing and raw native calls are outside the binding guard.</para>
        /// <para>The native read finishes on the calling thread before the task is returned. Await the task to observe validation, binding or native failures.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, or native output fails qualification. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. The original exception and HRESULT are preserved. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The Geometry binding lacks a required native signature. The task faults.</exception>
        /// <example><code>
        /// var ids = wrapper.Geometry.GetAllSolidsListAsync().GetAwaiter().GetResult();
        /// foreach (int id in ids) Console.WriteLine(id);
        /// </code></example>
        Task<int[]> GetAllSolidsListAsync();

        /// <summary>Reads the active model plates incident at a node ID.</summary>
        /// <param name="nodeId">Positive STAAD node ID to match against plate incidence.</param>
        /// <returns>A materialized snapshot of matching plates in the native plate-list order, with detached incidence nodes and their coordinates.</returns>
        /// <remarks>
        /// <para>Reads the bounded model plate inventory and each plate incidence. Only matching plates cause coordinate reads. Their shared positive node IDs use one detached node per ID. Native length units and corner order are preserved. A zero fourth slot remains null.</para>
        /// <para>Uses the current Geometry binding on the wrapper owning COM thread. Reacquire the adapter after refresh. For repeated queries on an existing plate collection, use the overload that accepts that collection.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The node ID is nonpositive.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, the inventory changed, or native output fails qualification.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native method is unavailable.</exception>
        /// <example><code>
        /// var plates = wrapper.Geometry.GetPlatesConnectedAtNode(11);
        /// foreach (var plate in plates) Console.WriteLine(plate.Id);
        /// </code></example>
        IEnumerable<Plate> GetPlatesConnectedAtNode(int nodeId);

        /// <summary>Reads the active model plates incident at the supplied node.</summary>
        /// <param name="node">Non-null node whose positive ID selects the incidence. Its coordinates are not used.</param>
        /// <returns>A materialized snapshot of matching plates in the native plate-list order, with detached incidence nodes and their coordinates.</returns>
        /// <remarks>
        /// <para>Reads the bounded model plate inventory and each plate incidence. Only matching plates cause coordinate reads. Their shared positive node IDs use one detached node per ID. Native length units and corner order are preserved. A zero fourth slot remains null.</para>
        /// <para>Uses the current Geometry binding on the wrapper owning COM thread. Reacquire the adapter after refresh. For repeated queries on an existing plate collection, use the overload that accepts that collection.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">A required reference is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The node ID is nonpositive.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, the inventory changed, or native output fails qualification.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native method is unavailable.</exception>
        /// <example><code>
        /// var plates = wrapper.Geometry.GetPlatesConnectedAtNode(new StaadPro.Interop.Core.Entities.Node { Id = 11 });
        /// foreach (var plate in plates) Console.WriteLine(plate.Id);
        /// </code></example>
        IEnumerable<Plate> GetPlatesConnectedAtNode(Node node);

        /// <summary>Filters supplied plates for incidence at one node ID.</summary>
        /// <param name="nodeId">Positive STAAD node ID to match against plate incidence.</param>
        /// <param name="allPlates">Plate sequence to scan once. Null entries and missing corners are skipped. The sequence may contain at most 1,000,000 entries.</param>
        /// <returns>A materialized snapshot of the matching original plate references in input order. Duplicate occurrences remain in the result.</returns>
        /// <remarks>
        /// <para>Matches A, B, C or D by its node ID and copies only the result collection. It neither hydrates nor modifies the supplied plates. This managed filter makes no COM calls and remains usable with detached data.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">A required reference is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The node ID is nonpositive.</exception>
        /// <exception cref="ArgumentException">The supplied collection exceeds the supported count.</exception>
        /// <example><code>
        /// var node = new StaadPro.Interop.Core.Entities.Node { Id = 11 };
        /// var supplied = new[] { new StaadPro.Interop.Core.Entities.Plate(node, new StaadPro.Interop.Core.Entities.Node { Id = 12 }, new StaadPro.Interop.Core.Entities.Node { Id = 13 }) { Id = 17 } };
        /// var plates = wrapper.Geometry.GetPlatesConnectedAtNode(11, supplied);
        /// foreach (var plate in plates) Console.WriteLine(plate.Id);
        /// </code></example>
        IEnumerable<Plate> GetPlatesConnectedAtNode(int nodeId, IEnumerable<Plate> allPlates);

        /// <summary>Filters supplied plates for incidence at one node.</summary>
        /// <param name="node">Non-null node with a positive STAAD ID. Only this ID is used to match incidence.</param>
        /// <param name="allPlates">Plate sequence to scan once, with at most 1,000,000 occurrences. Null plates and missing corners are skipped.</param>
        /// <returns>A materialized snapshot of the original matching plate references in input order. Duplicate occurrences are preserved.</returns>
        /// <remarks>
        /// <para>Matches A, B, C or D by node ID and copies the collection. Plate instances and their corners stay caller-owned. The filter uses detached data and requires no active COM binding.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="node"/> or <paramref name="allPlates"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The node ID is nonpositive.</exception>
        /// <exception cref="ArgumentException">The supplied collection exceeds the supported count.</exception>
        /// <example><code>
        /// var node = new StaadPro.Interop.Core.Entities.Node { Id = 11 };
        /// var supplied = new[] { new StaadPro.Interop.Core.Entities.Plate(node, new StaadPro.Interop.Core.Entities.Node { Id = 12 }, new StaadPro.Interop.Core.Entities.Node { Id = 13 }) { Id = 17 } };
        /// var plates = wrapper.Geometry.GetPlatesConnectedAtNode(node, supplied);
        /// foreach (var plate in plates) Console.WriteLine(plate.Id);
        /// </code></example>
        IEnumerable<Plate> GetPlatesConnectedAtNode(Node node, IEnumerable<Plate> allPlates);

        /// <summary>Reads the active model plates incident at one node as a task.</summary>
        /// <param name="nodeId">Positive STAAD node ID to match against the four plate incidence slots.</param>
        /// <returns>A completed task with the matching plates, or a faulted task on failure. A materialized snapshot of matching plates in native plate-list order. Each plate contains detached nodes with qualified native coordinates.</returns>
        /// <remarks>
        /// <para>Validation and all native reads finish on the wrapper's owning COM thread before the task is returned. Await observes the result or rethrows the original exception. Call from that thread and reacquire the adapter after a binding refresh.</para>
        /// <para>Validates the bounded native plate inventory and incidence, then reads global coordinates only for the matching plates. Shared positive node IDs reuse a detached node per query. Native length units and corner order are preserved. A zero fourth slot remains null. A failed read faults the task without returning partial data.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The node ID is nonpositive. The task faults.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The calling thread or binding is invalid, the inventory changed, or native output fails qualification. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The native read faults the task with the original exception and HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native method is unavailable. The task faults.</exception>
        /// <example><code>
        /// var plates = wrapper.Geometry.GetPlatesConnectedAtNodeAsync(11).GetAwaiter().GetResult();
        /// foreach (var plate in plates) Console.WriteLine(plate.Id);
        /// </code></example>
        Task<IEnumerable<Plate>> GetPlatesConnectedAtNodeAsync(int nodeId);

        /// <summary>Reads the active model plates incident at one node as a task.</summary>
        /// <param name="node">Non-null node with a positive STAAD ID. Only this ID is used to match incidence.</param>
        /// <returns>A completed task with the matching plates, or a faulted task on failure. A materialized snapshot of matching plates in native plate-list order. Each plate contains detached nodes with qualified native coordinates.</returns>
        /// <remarks>
        /// <para>Validation and all native reads finish on the wrapper's owning COM thread before the task is returned. Await observes the result or rethrows the original exception. Call from that thread and reacquire the adapter after a binding refresh.</para>
        /// <para>Validates the bounded native plate inventory and incidence, then reads global coordinates only for the matching plates. Shared positive node IDs reuse a detached node per query. Native length units and corner order are preserved. A zero fourth slot remains null. A failed read faults the task without returning partial data.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="node"/> is null. The task faults.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The node ID is nonpositive. The task faults.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The calling thread or binding is invalid, the inventory changed, or native output fails qualification. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The native read faults the task with the original exception and HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native method is unavailable. The task faults.</exception>
        /// <example><code>
        /// var node = new StaadPro.Interop.Core.Entities.Node { Id = 11 };
        /// var plates = wrapper.Geometry.GetPlatesConnectedAtNodeAsync(node).GetAwaiter().GetResult();
        /// foreach (var plate in plates) Console.WriteLine(plate.Id);
        /// </code></example>
        Task<IEnumerable<Plate>> GetPlatesConnectedAtNodeAsync(Node node);

        /// <summary>Filters supplied plates for incidence at one node as a task.</summary>
        /// <param name="nodeId">Positive STAAD node ID to match against the four plate incidence slots.</param>
        /// <param name="allPlates">Plate sequence to scan once, with at most 1,000,000 occurrences. Null plates and missing corners are skipped.</param>
        /// <returns>A completed task with the matching plates, or a faulted task on failure. A materialized snapshot of the original matching plate references in input order. Duplicate occurrences are preserved.</returns>
        /// <remarks>
        /// <para>Matches A, B, C or D by node ID and copies the collection. Plate instances and their corners stay caller-owned. The filter uses detached data and requires no active COM binding.</para>
        /// <para>The scan, including enumeration, finishes on the calling thread before the task is returned. Await observes the completed snapshot or rethrows the original validation or enumeration error. An error produces no partial collection.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="allPlates"/> is null. The task faults.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The node ID is nonpositive. The task faults.</exception>
        /// <exception cref="ArgumentException">The supplied collection exceeds the supported count. The task faults.</exception>
        /// <example><code>
        /// var node = new StaadPro.Interop.Core.Entities.Node { Id = 11 };
        /// var supplied = new[] { new StaadPro.Interop.Core.Entities.Plate(node, new StaadPro.Interop.Core.Entities.Node { Id = 12 }, new StaadPro.Interop.Core.Entities.Node { Id = 13 }) { Id = 17 } };
        /// var plates = wrapper.Geometry.GetPlatesConnectedAtNodeAsync(11, supplied).GetAwaiter().GetResult();
        /// foreach (var plate in plates) Console.WriteLine(plate.Id);
        /// </code></example>
        Task<IEnumerable<Plate>> GetPlatesConnectedAtNodeAsync(int nodeId, IEnumerable<Plate> allPlates);

        /// <summary>Filters supplied plates for incidence at one node as a task.</summary>
        /// <param name="node">Non-null node with a positive STAAD ID. Only this ID is used to match incidence.</param>
        /// <param name="allPlates">Plate sequence to scan once, with at most 1,000,000 occurrences. Null plates and missing corners are skipped.</param>
        /// <returns>A completed task with the matching plates, or a faulted task on failure. A materialized snapshot of the original matching plate references in input order. Duplicate occurrences are preserved.</returns>
        /// <remarks>
        /// <para>Matches A, B, C or D by node ID and copies the collection. Plate instances and their corners stay caller-owned. The filter uses detached data and requires no active COM binding.</para>
        /// <para>The scan, including enumeration, finishes on the calling thread before the task is returned. Await observes the completed snapshot or rethrows the original validation or enumeration error. An error produces no partial collection.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="node"/> or <paramref name="allPlates"/> is null. The task faults.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The node ID is nonpositive. The task faults.</exception>
        /// <exception cref="ArgumentException">The supplied collection exceeds the supported count. The task faults.</exception>
        /// <example><code>
        /// var node = new StaadPro.Interop.Core.Entities.Node { Id = 11 };
        /// var supplied = new[] { new StaadPro.Interop.Core.Entities.Plate(node, new StaadPro.Interop.Core.Entities.Node { Id = 12 }, new StaadPro.Interop.Core.Entities.Node { Id = 13 }) { Id = 17 } };
        /// var plates = wrapper.Geometry.GetPlatesConnectedAtNodeAsync(node, supplied).GetAwaiter().GetResult();
        /// foreach (var plate in plates) Console.WriteLine(plate.Id);
        /// </code></example>
        Task<IEnumerable<Plate>> GetPlatesConnectedAtNodeAsync(Node node, IEnumerable<Plate> allPlates);

        /// <summary>Finds analytical beams incident at a node in the active model.</summary>
        /// <param name="node">Non-null node with a positive STAAD ID. Only the ID selects incidence.</param>
        /// <returns>A materialized snapshot of matching beams in native inventory order, with detached endpoint coordinates. No matches yield an empty sequence.</returns>
        /// <remarks>
        /// <para>Reads the bounded analytical member inventory and validates each member incidence before reading coordinates. Hydrates only matches, preserves native length units and shares one detached node per endpoint ID within this query.</para>
        /// <para>Call on the wrapper's owning COM thread and reacquire Geometry after a binding refresh. Failed reads leave no partial result. The query neither changes the model nor uses the supplied node's coordinates.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="node"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The node ID is nonpositive.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The COM thread or binding is invalid, the inventory changed or native data is malformed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native read failed. The original exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native member is unavailable.</exception>
        /// <example><code>
        /// var node = new StaadPro.Interop.Core.Entities.Node { Id = 11 };
        /// var result = wrapper.Geometry.GetBeamsConnectedAtNode(node);
        /// foreach (var beam in result) Console.WriteLine(beam.Id);
        /// </code></example>
        IEnumerable<Beam> GetBeamsConnectedAtNode(Node node);

        /// <summary>Finds analytical beams incident at a node in the active model.</summary>
        /// <param name="node">Non-null node with a positive STAAD ID. Only the ID selects incidence.</param>
        /// <param name="nThreads">Compatibility hint from 1 through 512. The native reads remain serial.</param>
        /// <returns>A materialized snapshot of matching beams in native inventory order, with detached endpoint coordinates. No matches yield an empty sequence.</returns>
        /// <remarks>
        /// <para>Reads the bounded analytical member inventory and validates each member incidence before reading coordinates. Hydrates only matches, preserves native length units and shares one detached node per endpoint ID within this query.</para>
        /// <para>Call on the wrapper's owning COM thread and reacquire Geometry after a binding refresh. Failed reads leave no partial result. The query neither changes the model nor uses the supplied node's coordinates.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="node"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The node ID is nonpositive or the thread hint is outside 1 through 512.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The COM thread or binding is invalid, the inventory changed or native data is malformed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native read failed. The original exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native member is unavailable.</exception>
        /// <example><code>
        /// var node = new StaadPro.Interop.Core.Entities.Node { Id = 11 };
        /// var result = wrapper.Geometry.GetBeamsConnectedAtNode(node, 2);
        /// foreach (var beam in result) Console.WriteLine(beam.Id);
        /// </code></example>
        IEnumerable<Beam> GetBeamsConnectedAtNode(Node node, int nThreads);

        /// <summary>Groups supplied beams into connected components.</summary>
        /// <param name="beams">Sequence to enumerate once, with at most 1,000,000 occurrences. Null entries are skipped and the first occurrence of each entity ID is used.</param>
        /// <returns>Materialized components with original entity references. Components follow the first input entity they contain. A simple chain is ordered end to end. Branched and closed networks use an incidence walk.</returns>
        /// <remarks>
        /// <para>Evaluates only supplied topology. Connectivity is transitive. No COM binding is needed. Keep the supplied topology stable during enumeration. Missing or nonpositive node IDs create no connection.</para>
        /// <para>Beam endpoints match by positive node ID. Beam coordinates are ignored.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="beams"/> is null.</exception>
        /// <exception cref="ArgumentException">The supplied sequence exceeds the supported count.</exception>
        /// <example><code>
        /// var a = new StaadPro.Interop.Core.Entities.Node { Id = 11 }; var b = new StaadPro.Interop.Core.Entities.Node { Id = 12 }; var beams = new[] { new StaadPro.Interop.Core.Entities.Beam(17, a, b) };
        /// var result = wrapper.Geometry.SegregateBeamsByConnectivity(beams);
        /// foreach (var group in result) foreach (var item in group) Console.WriteLine(item.Id);
        /// </code></example>
        IEnumerable<IEnumerable<Beam>> SegregateBeamsByConnectivity(IEnumerable<Beam> beams);

        /// <summary>Groups supplied members into connected components.</summary>
        /// <param name="members">Sequence to enumerate once, with at most 1,000,000 occurrences. Null entries are skipped and the first occurrence of each entity ID is used.</param>
        /// <param name="scope">Use the two endpoints by default, or select every node in the supplied membership set including interior nodes.</param>
        /// <returns>Materialized components with original entity references. Components follow the first input entity they contain. Entities in each component follow input order.</returns>
        /// <remarks>
        /// <para>Evaluates only supplied topology. Connectivity is transitive. No COM binding is needed. Keep the supplied topology stable during enumeration. Missing or nonpositive node IDs create no connection.</para>
        /// <para>Nodes match by equal positive ID and finite coordinates within 1e-6 Euclidean distance in the caller's length units. In AnyNode mode only entries in the supplied Nodes set are used. An absent set contributes no connections.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="members"/> is null.</exception>
        /// <exception cref="ArgumentException">The supplied sequence exceeds the supported count.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The connectivity scope is undefined.</exception>
        /// <example><code>
        /// var a = new StaadPro.Interop.Core.Entities.Node { Id = 11 }; var b = new StaadPro.Interop.Core.Entities.Node { Id = 12 }; var members = new[] { new StaadPro.Interop.Core.Entities.Member(17, a, b) };
        /// var result = wrapper.Geometry.SegregateMembersByConnectivity(members);
        /// foreach (var group in result) foreach (var item in group) Console.WriteLine(item.Id);
        /// </code></example>
        IEnumerable<IEnumerable<Member>> SegregateMembersByConnectivity(IEnumerable<Member> members, MemberConnectivityScope scope = MemberConnectivityScope.EndpointsOnly);

        /// <summary>Groups supplied plates into connected components.</summary>
        /// <param name="plates">Sequence to enumerate once, with at most 1,000,000 occurrences. Null entries are skipped and the first occurrence of each entity ID is used.</param>
        /// <param name="scope">Require a shared boundary edge by default, or allow a shared corner.</param>
        /// <returns>Materialized components with original entity references. Components follow the first input entity they contain. Entities in each component follow input order.</returns>
        /// <remarks>
        /// <para>Evaluates only supplied topology. Connectivity is transitive. No COM binding is needed. Keep the supplied topology stable during enumeration. Missing or nonpositive node IDs create no connection.</para>
        /// <para>Nodes match by equal positive ID and finite coordinates within 1e-6 Euclidean distance in the caller's length units. A shared edge must be consecutive around both corner loops, in either direction. A plate with fewer than three usable distinct corners contributes no edges. A repeated fourth ID is treated as a triangle.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="plates"/> is null.</exception>
        /// <exception cref="ArgumentException">The supplied sequence exceeds the supported count.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The connectivity scope is undefined.</exception>
        /// <example><code>
        /// var a = new StaadPro.Interop.Core.Entities.Node { Id = 11 }; var b = new StaadPro.Interop.Core.Entities.Node { Id = 12 }; var c = new StaadPro.Interop.Core.Entities.Node { Id = 13 }; var plates = new[] { new StaadPro.Interop.Core.Entities.Plate(a, b, c) { Id = 17 } };
        /// var result = wrapper.Geometry.SegregatePlatesByConnectivity(plates);
        /// foreach (var group in result) foreach (var item in group) Console.WriteLine(item.Id);
        /// </code></example>
        IEnumerable<IEnumerable<Plate>> SegregatePlatesByConnectivity(IEnumerable<Plate> plates, PlateConnectivityScope scope = PlateConnectivityScope.SharedEdge);

        /// <summary>Identifies detached physical members from collinear, end-to-end analytical beams.</summary>
        /// <param name="beams">Sequence of up to 1,000,000 supplied beam occurrences. Null entries are skipped. Use positive IDs and distinct endpoints with finite coordinates.</param>
        /// <param name="angularToleranceDegrees">Maximum turn away from a straight continuation in degrees, from zero inclusive to 90 exclusive. Defaults to 0.005 degrees.</param>
        /// <returns>An editable result containing one member per run. Members have sequential local IDs starting at one, the resolved outer endpoints, and the original beams and endpoint nodes. DiscardedBeams is initially empty.</returns>
        /// <remarks>
        /// <para>A run crosses a shared node only where two opposite beam directions uniquely select each other. Unrelated crossing directions can form separate runs. Same-direction overlaps and ambiguous joins cannot extend a run. Isolated beams and beams in a closed run are represented individually.</para>
        /// <para>The sequence is consumed once, and duplicate beam IDs with identical ordered endpoints use the first beam. A repeated node ID must have identical coordinates. No OpenSTAAD binding is used. The operation creates no native members and never modifies the supplied objects.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="beams"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The angular tolerance is outside the supported interval or nonfinite.</exception>
        /// <exception cref="ArgumentException">A beam or endpoint is invalid, repeated IDs conflict, or the input exceeds the occurrence limit.</exception>
        /// <example><code>
        /// var a = new StaadPro.Interop.Core.Entities.Node(1, 0, 0, 0);
        /// var b = new StaadPro.Interop.Core.Entities.Node(2, 1, 0, 0);
        /// var result = wrapper.Geometry.IdentifyPhysicalMembers(new[] { new StaadPro.Interop.Core.Entities.Beam(7, a, b) });
        /// Console.WriteLine(result.Members.Count);
        /// </code></example>
        PhysicalMemberIdentificationResult IdentifyPhysicalMembers(IEnumerable<Beam> beams, double angularToleranceDegrees = 0.005);

        /// <summary>Groups supplied physical members by undirected XZ plan angle.</summary>
        /// <param name="members">Sequence of up to 1,000,000 member occurrences. Null members are skipped. Valid members have two finite endpoints defining a nonzero three-dimensional direction.</param>
        /// <param name="angularToleranceDegrees">Maximum circular difference in degrees from zero inclusive to 90 exclusive. Defaults to 0.001 degrees.</param>
        /// <returns>Materialized groups sorted by representative angle, with angles in the interval [0, 180) and original member occurrences in input order.</returns>
        /// <remarks>
        /// <para>Angles measure from global +X toward +Z. Opposite bearings are folded together, and a purely vertical direction with no XZ projection is assigned zero degrees. This preserves the XZ projection regardless of the active model's vertical-axis setting.</para>
        /// <para>Each member joins the first group whose initial angle is within tolerance, including across the 0/180 seam. No transitive clustering, coordinate conversion or COM access is performed.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="members"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The angular tolerance is outside the supported interval or nonfinite.</exception>
        /// <exception cref="ArgumentException">An endpoint is absent, the direction is zero or nonfinite, or the sequence exceeds the occurrence limit.</exception>
        /// <example><code>
        /// var a = new StaadPro.Interop.Core.Entities.Node(1, 0, 0, 0);
        /// var b = new StaadPro.Interop.Core.Entities.Node(2, 1, 0, 0);
        /// var groups = wrapper.Geometry.GroupPhysicalMembersByPlanAngle(new[] { new StaadPro.Interop.Core.Entities.Member(7, a, b) });
        /// foreach (var group in groups) Console.WriteLine(group.PlanAngleInDegrees);
        /// </code></example>
        IEnumerable<PhysicalMemberPlanAngleGroup> GroupPhysicalMembersByPlanAngle(IEnumerable<Member> members, double angularToleranceDegrees = 1e-3);

        /// <summary>Generates a triangular mesh for an ordered planar polygon in its own three-dimensional plane.</summary>
        /// <param name="boundaryNodes">Ordered boundary of 3 to 512 nodes with unique positive IDs and distinct finite coordinates. Both windings are accepted. Omit a repeated closing node. Supply one simple, nonintersecting contour. Planarity tolerance is 1e-9 of the coordinate extent.</param>
        /// <param name="startingNodeId">Positive first generated node ID, inclusive. The sequence must fit Int32 and avoid boundary IDs.</param>
        /// <param name="startingPlateId">Positive first plate ID, inclusive. Subsequent plate IDs increase by one within Int32.</param>
        /// <param name="minimumAngleDegrees">Requested minimum interior angle, strictly between 0 and 60 degrees. Defaults to 20.</param>
        /// <param name="maximumEdgeLength">Finite maximum edge-length target in the supplied length units. Zero disables the length target.</param>
        /// <returns>A managed mesh with the original boundary objects in order, generated nodes, triangular plates, measured minimum angle and a flag for meeting both quality targets. Plate incidence follows the input winding.</returns>
        /// <remarks>
        /// <para>The adapter triangulates the polygon in a normalized local plane, improves unconstrained edges,
        /// and refines with at most 256 insertions. The result preserves original boundary objects and positions.
        /// Refinement can split a boundary edge along its original segment. These split nodes appear in
        /// <see cref="PolygonMeshResult.InteriorNodes"/> along with any strictly interior nodes.</para>
        /// <para>Keep input IDs and coordinates stable during the call. Inspect <see cref="PolygonMeshResult.ReachedTargetQuality"/>
        /// and <see cref="PolygonMeshResult.AchievedMinimumAngleDegrees"/> before using the result.
        /// The operation calculates detached geometry. Verify available IDs before explicitly creating native entities.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The boundary is null.</exception>
        /// <exception cref="ArgumentException">The boundary is invalid, too small or large, nonplanar, or cannot be triangulated at its coordinate precision. A generated node ID collides with a boundary ID.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A starting ID, angle, or edge-length target is outside its supported range.</exception>
        /// <exception cref="OverflowException">A generated identifier would exceed Int32.MaxValue.</exception>
        /// <exception cref="InvalidOperationException">The triangulation has an unresolved triangle or invalid topology at the supplied coordinate precision.</exception>
        /// <example><code>
        /// var outline = new[] {
        ///     new StaadPro.Interop.Core.Entities.Node(1, 0, 0, 0),
        ///     new StaadPro.Interop.Core.Entities.Node(2, 4, 0, 0),
        ///     new StaadPro.Interop.Core.Entities.Node(3, 4, 0, 4),
        ///     new StaadPro.Interop.Core.Entities.Node(4, 0, 0, 4)
        /// };
        /// var mesh = wrapper.Geometry.GeneratePolygonMesh(outline, startingNodeId: 100, startingPlateId: 200, maximumEdgeLength: 2.5);
        /// Console.WriteLine(mesh.ReachedTargetQuality);
        /// </code></example>
        PolygonMeshResult GeneratePolygonMesh(IReadOnlyList<Node> boundaryNodes, int startingNodeId, int startingPlateId, double minimumAngleDegrees = 20.0, double maximumEdgeLength = 0.0);

        /// <summary>Determines whether global Z is upward in the active STAAD model.</summary>
        /// <returns>True for a Z-up model. False for a Y-up model.</returns>
        /// <remarks>
        /// <para>Reads the current Geometry binding once on the wrapper's owning COM thread. Accepts a Boolean or the integral values -1, 0 and 1. Reacquire the adapter after refreshing the binding.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The wrapper has been disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, or the native result is missing or malformed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native read fails. The original exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding does not expose the required method.</exception>
        /// <example><code>
        /// Console.WriteLine(wrapper.Geometry.IsZUp());
        /// </code></example>
        bool IsZUp();

        /// <summary>Reads the active STAAD model's global upward axis.</summary>
        /// <returns>The Y or Z member of GlobalVerticalAxis. Native true maps to Z and false maps to Y.</returns>
        /// <remarks>
        /// <para>Uses the same guarded single native observation as IsZUp and does not cache or change the axis convention. Invoke it on the wrapper's owning COM thread. Reacquire Geometry after refreshing the binding.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The wrapper has been disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, or the native result is missing or malformed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native read fails. The original exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding does not expose the required method.</exception>
        /// <example><code>
        /// Console.WriteLine(wrapper.Geometry.GetGlobalVerticalAxis());
        /// </code></example>
        GlobalVerticalAxis GetGlobalVerticalAxis();

        /// <summary>Reads the number of parametric surface definitions in the active STAAD model.</summary>
        /// <returns>A nonnegative native Int32 count. Zero denotes a model with no parametric surface definitions.</returns>
        /// <remarks>
        /// <para>Calls the current Geometry binding once on the wrapper's owning COM thread. This is the count of definitions, independent of how many plates their meshes contain. Reacquire the adapter after refreshing the binding.</para>
        /// </remarks>
        /// <exception cref="ObjectDisposedException">The wrapper has been disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, or the native result is missing or malformed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native read fails. The original exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding does not expose the required method.</exception>
        /// <example><code>
        /// Console.WriteLine(wrapper.Geometry.GetParametricSurfaceCount());
        /// </code></example>
        int GetParametricSurfaceCount();

        /// <summary>Removes the merged mesh for a parametric surface from the active model.</summary>
        /// <param name="surfaceId">The zero-based ID returned when the parametric surface was defined. Zero is valid.</param>
        /// <returns>True when OpenSTAAD reports successful removal. False when OpenSTAAD rejects removal.</returns>
        /// <remarks>Use this to remove mesh geometry while retaining the surface definition for further editing or meshing. Invoke on the wrapper's owning COM thread. Reacquire Geometry after a binding refresh. No automatic save, rollback or retry occurs.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The surface ID is negative.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding is stale, the call is on the wrong thread or reenters a managed operation, or OpenSTAAD returns an invalid status.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native call fails. The original HRESULT is preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The required native method is unavailable.</exception>
        /// <example><code>
        /// Console.WriteLine(wrapper.Geometry.RemoveParametricSurfaceMesh(0));
        /// </code></example>
        bool RemoveParametricSurfaceMesh(int surfaceId);

        /// <summary>Adds an existing parametric surface definition to the active model.</summary>
        /// <param name="surfaceId">The zero-based ID returned when the parametric surface was defined. Zero is valid.</param>
        /// <returns>True when OpenSTAAD reports the definition was added. False when OpenSTAAD rejects the request.</returns>
        /// <remarks>Use this to add the definition independently of merging its mesh. Call CommitParametricSurfaceMesh separately when ready to merge. Invoke on the wrapper's owning COM thread. Reacquire Geometry after a binding refresh. No automatic save, rollback or retry occurs.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The surface ID is negative.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding is stale, the call is on the wrong thread or reenters a managed operation, or OpenSTAAD returns an invalid status.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native call fails. The original HRESULT is preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The required native method is unavailable.</exception>
        /// <example><code>
        /// Console.WriteLine(wrapper.Geometry.AddParametricSurfaceToModel(0));
        /// </code></example>
        bool AddParametricSurfaceToModel(int surfaceId);

        /// <summary>Merges the mesh of an added parametric surface into the active model.</summary>
        /// <param name="surfaceId">The zero-based ID returned when the parametric surface was defined. Zero is valid.</param>
        /// <returns>True when OpenSTAAD reports a successful merge. False when OpenSTAAD rejects the merge.</returns>
        /// <remarks>Use this for a definition already added to the model. Use AddAndCommitParametricSurfaceToModel for a pending definition when both steps should run together. Invoke on the wrapper's owning COM thread. Reacquire Geometry after a binding refresh. No automatic save, rollback or retry occurs.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The surface ID is negative.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding is stale, the call is on the wrong thread or reenters a managed operation, or OpenSTAAD returns an invalid status.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native call fails. The original HRESULT is preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The required native method is unavailable.</exception>
        /// <example><code>
        /// Console.WriteLine(wrapper.Geometry.CommitParametricSurfaceMesh(0));
        /// </code></example>
        bool CommitParametricSurfaceMesh(int surfaceId);

        /// <summary>Adds a parametric surface definition and then merges its mesh into the model.</summary>
        /// <param name="surfaceId">The zero-based ID returned when the parametric surface was defined. Zero is valid.</param>
        /// <returns>AdditionRejected if the add reports failure. MeshCommitRejected if the add succeeds and the merge reports failure. Committed if both calls succeed.</returns>
        /// <remarks>The merge is skipped when addition is rejected or throws. A rejected merge can leave the definition added. Both calls use the same wrapper operation scope. Inspect model state after any exception before retrying. Invoke on the wrapper's owning COM thread. Reacquire Geometry after a binding refresh. No automatic save, rollback or retry occurs.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The surface ID is negative.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding is stale, the call is on the wrong thread or reenters a managed operation, or OpenSTAAD returns an invalid status.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native call fails. The original HRESULT is preserved.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The required native method is unavailable.</exception>
        /// <example><code>
        /// Console.WriteLine(wrapper.Geometry.AddAndCommitParametricSurfaceToModel(0));
        /// </code></example>
        ParametricSurfaceCommitStatus AddAndCommitParametricSurfaceToModel(int surfaceId);

        /// <summary>Defines a parametric surface from existing model vertices.</summary>
        /// <param name="surfaceName">Nonblank surface name without an embedded NUL.</param>
        /// <param name="vertices">Distinct existing node IDs in planar boundary order, without a repeated closing vertex.</param>
        /// <param name="type">Surface classification. Node-based overloads default to None.</param>
        /// <param name="autoGenerate">Automatic boundary and density object generation. Use No or 0 for manual configuration, or Yes or 1 for automatic generation.</param>
        /// <returns>Zero-based index of the new definition. Native -1 indicates rejection.</returns>
        /// <remarks>
        /// <para>The first three IDs define the origin, local X and local Y reference. Checks existence against the current node inventory. OpenSTAAD evaluates geometric suitability. The mesh is merged separately.</para>
        /// <para>Call on the wrapper's owning COM thread and reacquire Geometry after refresh. Dispatch can change the model. No save, rollback or retry is performed.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">A required reference is null.</exception>
        /// <exception cref="ArgumentException">The name, axis reference, vertex count or vertex IDs are invalid.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A selector or axis node ID is out of range.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper has been disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, or the native result or node inventory is malformed. A requested node may also be missing.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch fails with the original HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native member is unavailable.</exception>
        /// <example><code>
        /// var vertices = new[] { new StaadPro.Interop.Core.Entities.Node { Id = 11 }, new StaadPro.Interop.Core.Entities.Node { Id = 12 }, new StaadPro.Interop.Core.Entities.Node { Id = 13 } };
        /// Console.WriteLine(wrapper.Geometry.DefineParametricSurface("Deck", vertices));
        /// </code></example>
        int DefineParametricSurface(string surfaceName, IEnumerable<Node> vertices, SurfaceType type = SurfaceType.None, AutoGenerate autoGenerate = AutoGenerate.No);

        /// <summary>Defines a parametric surface from existing model vertices.</summary>
        /// <param name="surfaceName">Nonblank surface name without an embedded NUL.</param>
        /// <param name="originNode">Existing origin node.</param>
        /// <param name="localXVertex">Existing vertex defining the local X direction.</param>
        /// <param name="localYVertex">Existing vertex defining the local Y side.</param>
        /// <param name="vertices">Distinct existing node IDs in planar boundary order, without a repeated closing vertex.</param>
        /// <param name="type">Surface classification. Node-based overloads default to None.</param>
        /// <param name="autoGenerate">Automatic boundary and density object generation. Use No or 0 for manual configuration, or Yes or 1 for automatic generation.</param>
        /// <returns>Zero-based index of the new definition. Native -1 indicates rejection.</returns>
        /// <remarks>
        /// <para>Checks existence against the current node inventory. OpenSTAAD evaluates geometric suitability. The mesh is merged separately.</para>
        /// <para>Call on the wrapper's owning COM thread and reacquire Geometry after refresh. Dispatch can change the model. No save, rollback or retry is performed.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">A required reference is null.</exception>
        /// <exception cref="ArgumentException">The name, axis reference, vertex count or vertex IDs are invalid.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A selector or axis node ID is out of range.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper has been disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, or the native result or node inventory is malformed. A requested node may also be missing.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch fails with the original HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native member is unavailable.</exception>
        /// <example><code>
        /// var vertices = new[] { new StaadPro.Interop.Core.Entities.Node { Id = 11 }, new StaadPro.Interop.Core.Entities.Node { Id = 12 }, new StaadPro.Interop.Core.Entities.Node { Id = 13 } };
        /// Console.WriteLine(wrapper.Geometry.DefineParametricSurface("Deck", vertices[0], vertices[1], vertices[2], vertices));
        /// </code></example>
        int DefineParametricSurface(string surfaceName, Node originNode, Node localXVertex, Node localYVertex, IEnumerable<Node> vertices, SurfaceType type = SurfaceType.None, AutoGenerate autoGenerate = AutoGenerate.No);

        /// <summary>Defines a parametric surface from existing model vertices.</summary>
        /// <param name="surfaceName">Nonblank surface name without an embedded NUL.</param>
        /// <param name="type">Surface classification. Node-based overloads default to None.</param>
        /// <param name="idOriginNode">Positive existing origin node ID.</param>
        /// <param name="idLocalXVertex">Positive existing local X reference node ID.</param>
        /// <param name="idLocalYVertex">Positive existing local Y reference node ID.</param>
        /// <param name="nVertices">Vertex count, from 3 to 1,000,000 and equal to the array length.</param>
        /// <param name="idsVertices">Ordered array of distinct positive vertex IDs. A separate Int32 array is sent.</param>
        /// <param name="autoGenerate">Automatic boundary and density object generation. Use No or 0 for manual configuration, or Yes or 1 for automatic generation.</param>
        /// <returns>Zero-based index of the new definition. Native -1 indicates rejection.</returns>
        /// <remarks>
        /// <para>Checks existence against the current node inventory. OpenSTAAD evaluates geometric suitability. The mesh is merged separately.</para>
        /// <para>Call on the wrapper's owning COM thread and reacquire Geometry after refresh. Dispatch can change the model. No save, rollback or retry is performed.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">A required reference is null.</exception>
        /// <exception cref="ArgumentException">The name, axis reference, vertex count or vertex IDs are invalid.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A selector or axis node ID is out of range.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper has been disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, or the native result or node inventory is malformed. A requested node may also be missing.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch fails with the original HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native member is unavailable.</exception>
        /// <example><code>
        /// Console.WriteLine(wrapper.Geometry.DefineParametricSurface("Deck", StaadPro.Interop.Core.Enums.SurfaceType.Slab, 11, 12, 13, 3, new[] { 11, 12, 13 }, 0));
        /// </code></example>
        int DefineParametricSurface(string surfaceName, SurfaceType type, int idOriginNode, int idLocalXVertex, int idLocalYVertex, int nVertices, int[] idsVertices, int autoGenerate);

        /// <summary>Adds a mesh density point to a parametric surface definition.</summary>
        /// <param name="surfaceId">Zero-based surface definition index.</param>
        /// <param name="densityPoint">Point with finite global coordinates in model units. Its node ID is unused.</param>
        /// <param name="density">Native integer mesh bias. Higher values increase local refinement in the applicable mesh mode.</param>
        /// <returns>Zero-based index of the new density point. Native -1 indicates rejection.</returns>
        /// <remarks>
        /// <para>Supply a point on the surface interior, away from edges. Coordinates pass through in native units and the mesh is merged separately.</para>
        /// <para>Call on the wrapper's owning COM thread and reacquire Geometry after refresh. Dispatch can change the model. No save, rollback or retry is performed.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">A required reference is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The surface ID is negative or a coordinate is nonfinite.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper has been disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, or the native result is malformed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch fails with the original HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native member is unavailable.</exception>
        /// <example><code>
        /// var point = new StaadPro.Interop.Core.Entities.Node(0.5, 0, 0.5);
        /// Console.WriteLine(wrapper.Geometry.AddDensityPointToSurface(0, point, 2));
        /// </code></example>
        int AddDensityPointToSurface(int surfaceId, Node densityPoint, int density);

        /// <summary>Adds a mesh density point to a parametric surface definition.</summary>
        /// <param name="surfaceId">Zero-based surface definition index.</param>
        /// <param name="xDensityPoint">Finite global X in model length units.</param>
        /// <param name="yDensityPoint">Finite global Y in model length units.</param>
        /// <param name="zDensityPoint">Finite global Z in model length units.</param>
        /// <param name="density">Native integer mesh bias. Higher values increase local refinement in the applicable mesh mode.</param>
        /// <returns>Zero-based index of the new density point. Native -1 indicates rejection.</returns>
        /// <remarks>
        /// <para>Supply a point on the surface interior, away from edges. Coordinates pass through in native units and the mesh is merged separately.</para>
        /// <para>Call on the wrapper's owning COM thread and reacquire Geometry after refresh. Dispatch can change the model. No save, rollback or retry is performed.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The surface ID is negative or a coordinate is nonfinite.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper has been disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, or the native result is malformed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch fails with the original HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native member is unavailable.</exception>
        /// <example><code>
        /// Console.WriteLine(wrapper.Geometry.AddDensityPointToSurface(0, 0.5, 0, 0.5, 2));
        /// </code></example>
        int AddDensityPointToSurface(int surfaceId, double xDensityPoint, double yDensityPoint, double zDensityPoint, int density);

        /// <summary>Adds a mesh density control line to a parametric surface definition.</summary>
        /// <param name="surfaceId">Zero-based index of the target parametric surface definition.</param>
        /// <param name="sNodeDensityLine">Start point with finite global coordinates in native model length units. Its node ID is unused.</param>
        /// <param name="eNodeDensityLine">End point with finite global coordinates in native model length units. Its node ID is unused.</param>
        /// <param name="sDensity">Native integer mesh density at the start point. Passed through to OpenSTAAD.</param>
        /// <param name="eDensity">Native integer mesh density at the end point. Passed through to OpenSTAAD.</param>
        /// <param name="nDivisions">Native integer number of divisions along the line. OpenSTAAD evaluates its suitability.</param>
        /// <returns>A zero-based index of the new density line. Native -1 indicates rejection.</returns>
        /// <remarks>
        /// <para>Use distinct points on the surface and keep density lines clear of crossings. OpenSTAAD validates the geometry and receives the controls in start-to-end order.</para>
        /// <para>Call on the wrapper's owning COM thread and reacquire Geometry after refresh. This modifies the surface definition. Merge and save are separate operations.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">Either endpoint is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The surface index is negative or a coordinate is nonfinite.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The Geometry binding or owning thread is invalid, or OpenSTAAD returned an undocumented result.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original HRESULT propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks the required operation.</exception>
        /// <example><code>
        /// var start = new StaadPro.Interop.Core.Entities.Node(1, 0, 1);
        /// var end = new StaadPro.Interop.Core.Entities.Node(2, 0, 2);
        /// Console.WriteLine(wrapper.Geometry.AddDensityLineToSurface(0, start, end, 2, 3, 4));
        /// </code></example>
        int AddDensityLineToSurface(int surfaceId, Node sNodeDensityLine, Node eNodeDensityLine, int sDensity, int eDensity, int nDivisions);

        /// <summary>Adds a mesh density control line to a parametric surface definition.</summary>
        /// <param name="surfaceId">Zero-based index of the target parametric surface definition.</param>
        /// <param name="xDensityLineSNode">Finite global X coordinate of the start point in native model length units.</param>
        /// <param name="yDensityLineSNode">Finite global Y coordinate of the start point in native model length units.</param>
        /// <param name="zDensityLineSNode">Finite global Z coordinate of the start point in native model length units.</param>
        /// <param name="sDensity">Native integer mesh density at the start point. Passed through to OpenSTAAD.</param>
        /// <param name="xDensityLineENode">Finite global X coordinate of the end point in native model length units.</param>
        /// <param name="yDensityLineENode">Finite global Y coordinate of the end point in native model length units.</param>
        /// <param name="zDensityLineENode">Finite global Z coordinate of the end point in native model length units.</param>
        /// <param name="eDensity">Native integer mesh density at the end point. Passed through to OpenSTAAD.</param>
        /// <param name="nDivisions">Native integer number of divisions along the line. OpenSTAAD evaluates its suitability.</param>
        /// <returns>A zero-based index of the new density line. Native -1 indicates rejection.</returns>
        /// <remarks>
        /// <para>Use distinct points on the surface and keep density lines clear of crossings. OpenSTAAD validates the geometry and receives the controls in start-to-end order.</para>
        /// <para>Call on the wrapper's owning COM thread and reacquire Geometry after refresh. This modifies the surface definition. Merge and save are separate operations.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The surface index is negative or a coordinate is nonfinite.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The Geometry binding or owning thread is invalid, or OpenSTAAD returned an undocumented result.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original HRESULT propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks the required operation.</exception>
        /// <example><code>
        /// Console.WriteLine(wrapper.Geometry.AddDensityLineToSurface(0, 1, 0, 1, 2, 2, 0, 2, 3, 4));
        /// </code></example>
        int AddDensityLineToSurface(int surfaceId, double xDensityLineSNode, double yDensityLineSNode, double zDensityLineSNode, int sDensity,
            double xDensityLineENode, double yDensityLineENode, double zDensityLineENode, int eDensity, int nDivisions);

        /// <summary>Adds a polygonal refinement region or opening to a parametric surface definition.</summary>
        /// <param name="surfaceId">Zero-based index of the target parametric surface definition.</param>
        /// <param name="polygonNodes">Three to 1,000,000 vertices in boundary order. Supply finite global model coordinates within the surface. Node IDs are unused.</param>
        /// <param name="regionType">Choose <see cref="RegionType.Region"/> for a mesh region or <see cref="RegionType.Opening"/> for an opening.</param>
        /// <returns>A zero-based index of the new region. Native -1 indicates rejection.</returns>
        /// <remarks>
        /// <para>Supply a simple boundary within the surface in traversal order. OpenSTAAD evaluates containment, planarity and shape. This overload sets each vertex density and edge subdivision count to 1.</para>
        /// <para>Call on the wrapper's owning COM thread and reacquire Geometry after refresh. This modifies the surface definition. Merge and save are separate operations.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">A required sequence or array is null.</exception>
        /// <exception cref="ArgumentException">The sequence has an invalid vertex count, a null vertex or nonfinite coordinates.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The surface index or region type is invalid.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The Geometry binding or owning thread is invalid, or OpenSTAAD returned an undocumented result.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original HRESULT propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks the required operation.</exception>
        /// <example><code>
        /// var boundary = new[] { new StaadPro.Interop.Core.Entities.Node(1, 0, 1), new StaadPro.Interop.Core.Entities.Node(2, 0, 1), new StaadPro.Interop.Core.Entities.Node(1, 0, 2) };
        /// Console.WriteLine(wrapper.Geometry.AddPolygonalRegionToSurface(0, boundary, StaadPro.Interop.Core.Enums.RegionType.Opening));
        /// </code></example>
        int AddPolygonalRegionToSurface(int surfaceId, IEnumerable<Node> polygonNodes, RegionType regionType);

        /// <summary>Adds a polygonal refinement region or opening to a parametric surface definition.</summary>
        /// <param name="surfaceId">Zero-based index of the target parametric surface definition.</param>
        /// <param name="polygonNodes">Three to 1,000,000 vertices in boundary order. Supply finite global model coordinates within the surface. Node IDs are unused.</param>
        /// <param name="densities">One native integer mesh density per vertex, in boundary order.</param>
        /// <param name="edgeDivs">One native integer subdivision count per boundary edge, in boundary order.</param>
        /// <param name="regionType">Choose <see cref="RegionType.Region"/> for a mesh region or <see cref="RegionType.Opening"/> for an opening.</param>
        /// <returns>A zero-based index of the new region. Native -1 indicates rejection.</returns>
        /// <remarks>
        /// <para>Supply a simple boundary within the surface in traversal order. OpenSTAAD evaluates containment, planarity and shape. The wrapper passes copied coordinate and control arrays.</para>
        /// <para>Call on the wrapper's owning COM thread and reacquire Geometry after refresh. This modifies the surface definition. Merge and save are separate operations.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">A required sequence or array is null.</exception>
        /// <exception cref="ArgumentException">The sequence has an invalid vertex count, a null vertex or nonfinite coordinates, or a supplied control array has the wrong length.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The surface index or region type is invalid.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The Geometry binding or owning thread is invalid, or OpenSTAAD returned an undocumented result.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original HRESULT propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks the required operation.</exception>
        /// <example><code>
        /// var boundary = new[] { new StaadPro.Interop.Core.Entities.Node(1, 0, 1), new StaadPro.Interop.Core.Entities.Node(2, 0, 1), new StaadPro.Interop.Core.Entities.Node(1, 0, 2) };
        /// Console.WriteLine(wrapper.Geometry.AddPolygonalRegionToSurface(0, boundary, new[] { 2, 3, 2 }, new[] { 4, 4, 3 }, StaadPro.Interop.Core.Enums.RegionType.Region));
        /// </code></example>
        int AddPolygonalRegionToSurface(int surfaceId, IEnumerable<Node> polygonNodes, int[] densities, int[] edgeDivs, RegionType regionType);

        /// <summary>Adds a polygonal refinement region or opening to a parametric surface definition.</summary>
        /// <param name="surfaceId">Zero-based index of the target parametric surface definition.</param>
        /// <param name="countVertices">Number of boundary vertices, from 3 through 1,000,000. Each array must have exactly this length.</param>
        /// <param name="xArrayRegion">Finite global X coordinates in native length units, in boundary order.</param>
        /// <param name="yArrayRegion">Finite global Y coordinates in native length units, in the same order as X.</param>
        /// <param name="zArrayRegion">Finite global Z coordinates in native length units, in the same order as X.</param>
        /// <param name="densities">One native integer mesh density per vertex, in boundary order.</param>
        /// <param name="edgeDivs">One native integer subdivision count per boundary edge, in boundary order.</param>
        /// <param name="regionType">Choose <see cref="RegionType.Region"/> for a mesh region or <see cref="RegionType.Opening"/> for an opening.</param>
        /// <returns>A zero-based index of the new region. Native -1 indicates rejection.</returns>
        /// <remarks>
        /// <para>Supply a simple boundary within the surface in traversal order. OpenSTAAD evaluates containment, planarity and shape. The wrapper passes copied coordinate and control arrays.</para>
        /// <para>Call on the wrapper's owning COM thread and reacquire Geometry after refresh. This modifies the surface definition. Merge and save are separate operations.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">A required sequence or array is null.</exception>
        /// <exception cref="ArgumentException">An array length differs from the vertex count.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The surface index, vertex count or region type is invalid, or a coordinate is nonfinite.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The Geometry binding or owning thread is invalid, or OpenSTAAD returned an undocumented result.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original HRESULT propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks the required operation.</exception>
        /// <example><code>
        /// Console.WriteLine(wrapper.Geometry.AddPolygonalRegionToSurface(0, 3,
        ///     new[] { 1d, 2d, 1d }, new[] { 0d, 0d, 0d }, new[] { 1d, 1d, 2d },
        ///     new[] { 1, 1, 1 }, new[] { 3, 3, 3 }, StaadPro.Interop.Core.Enums.RegionType.Opening));
        /// </code></example>
        int AddPolygonalRegionToSurface(int surfaceId, int countVertices, double[] xArrayRegion, double[] yArrayRegion,
            double[] zArrayRegion, int[] densities, int[] edgeDivs, RegionType regionType);

        /// <summary>Adds a circular opening or mesh region from an XZ polygon generated around a supplied center.</summary>
        /// <param name="surfaceId">Zero-based index of the target parametric surface.</param>
        /// <param name="center">Center with finite global coordinates in native length units. Its node ID is unused.</param>
        /// <param name="radius">Finite positive radius in native length units.</param>
        /// <param name="divisions">Number of equally spaced polygon vertices from 3 through 1,000,000.</param>
        /// <param name="regionType">Select a mesh refinement region or an opening.</param>
        /// <param name="idLastUsedNode">Last virtual boundary node number available before generation. Use zero to start at 1.</param>
        /// <returns>The native zero-based region index or -1, and the last generated boundary number for subsequent numbering.</returns>
        /// <remarks><para>Starts at positive global X and steps toward positive Z at the center's Y. The operation sends a polygon with unit density and one division per edge. The generated numbers are virtual and do not reserve or create analytical nodes.</para><para>Use the wrapper's owning COM thread and reacquire Geometry after refresh. Mesh merge and save are separate operations.</para></remarks>
        /// <exception cref="ArgumentNullException">A required node, name or boundary is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The surface index, center, radius, division count or selector is invalid, or generated numbering or coordinates exceed their representable range.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The current binding is invalid, OpenSTAAD returned a malformed status.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original HRESULT propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired Geometry receiver lacks a required native operation.</exception>
        /// <example><code>
        /// var center = new StaadPro.Interop.Core.Entities.Node(2, 0, 2);
        /// var result = wrapper.Geometry.AddCircularRegionToSurface(0, center, 0.5, 24, StaadPro.Interop.Core.Enums.RegionType.Opening);
        /// Console.WriteLine(result.RegionId);
        /// </code></example>
        CircularRegionResult AddCircularRegionToSurface(int surfaceId, Node center, double radius, int divisions, RegionType regionType, int idLastUsedNode = 0);

        /// <summary>Adds a polygonal approximation of a circular region or opening from supplied boundary coordinates.</summary>
        /// <param name="surfaceId">Zero-based index of the target parametric surface.</param>
        /// <param name="regionNodes">Ordered boundary points with finite global coordinates in native length units. Their node IDs are unused.</param>
        /// <param name="regionType">Select a mesh refinement region or an opening.</param>
        /// <returns>The native zero-based index, or -1 when OpenSTAAD rejects the polygon.</returns>
        /// <remarks><para>Use boundary order and one coordinate triple per vertex. This overload sends a polygon with unit density and one subdivision per edge. STAAD.Pro evaluates its geometry.</para><para>Use the wrapper's owning COM thread and reacquire Geometry after refresh. Mesh merge and save are separate operations.</para></remarks>
        /// <exception cref="ArgumentNullException">A required node, name or boundary is null.</exception>
        /// <exception cref="ArgumentException">The boundary or surface name is invalid.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The surface index or region selector is invalid.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The current binding is invalid, OpenSTAAD returned a malformed status.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original HRESULT propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired Geometry receiver lacks a required native operation.</exception>
        /// <example><code>
        /// var vertices = new[] { new StaadPro.Interop.Core.Entities.Node(3, 0, 2), new StaadPro.Interop.Core.Entities.Node(2, 0, 3),
        ///     new StaadPro.Interop.Core.Entities.Node(1, 0, 2), new StaadPro.Interop.Core.Entities.Node(2, 0, 1) };
        /// Console.WriteLine(wrapper.Geometry.AddCircularRegionToSurface(0, vertices, StaadPro.Interop.Core.Enums.RegionType.Region));
        /// </code></example>
        int AddCircularRegionToSurface(int surfaceId, IEnumerable<Node> regionNodes, RegionType regionType);

        /// <summary>Adds a native circular region or opening using a global center and radius.</summary>
        /// <param name="surfaceId">Zero-based index of the target parametric surface.</param>
        /// <param name="xCenter">Finite global X coordinate in native length units.</param>
        /// <param name="yCenter">Finite global Y coordinate in native length units.</param>
        /// <param name="zCenter">Finite global Z coordinate in native length units.</param>
        /// <param name="rRegion">Finite positive radius in native length units.</param>
        /// <param name="nDivisions">Native subdivision count. OpenSTAAD receives it unchanged.</param>
        /// <param name="density">Native mesh density for the circular boundary. OpenSTAAD receives it unchanged.</param>
        /// <param name="regionType">Select a mesh refinement region or an opening.</param>
        /// <returns>The native zero-based region index, or -1 when OpenSTAAD rejects the request.</returns>
        /// <remarks><para>This overload uses the native circular-region operation. It passes the subdivision count, density and region selector to OpenSTAAD, which evaluates the requested geometry.</para><para>Use the wrapper's owning COM thread and reacquire Geometry after refresh. Mesh merge and save are separate operations.</para></remarks>
        /// <exception cref="ArgumentOutOfRangeException">The surface index, center coordinates, radius or region selector is invalid.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The current binding is invalid, OpenSTAAD returned a malformed status.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original HRESULT propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired Geometry receiver lacks a required native operation.</exception>
        /// <example><code>
        /// Console.WriteLine(wrapper.Geometry.AddCircularRegionToSurface(0, 2, 0, 2, 0.5, 24, 2, StaadPro.Interop.Core.Enums.RegionType.Opening));
        /// </code></example>
        int AddCircularRegionToSurface(int surfaceId, double xCenter, double yCenter, double zCenter,
            double rRegion, int nDivisions, int density, RegionType regionType);

        /// <summary>Defines an annular parametric surface with an ordered outer boundary and a polygonal opening.</summary>
        /// <param name="surfaceName">Nonempty name of the new surface definition.</param>
        /// <param name="outerVertices">Existing outer boundary node IDs in traversal order. The first three set the local axes.</param>
        /// <param name="innerVertices">Ordered points on the inner boundary. OpenSTAAD uses the finite global coordinates in native length units.</param>
        /// <param name="type">Classification of the surface. The default leaves it unspecified.</param>
        /// <param name="autoGenerate">Native automatic boundary and density setting. The default uses manual configuration.</param>
        /// <returns>The zero-based surface index after the opening is accepted, or -1 when the definition is rejected.</returns>
        /// <remarks><para>Captures both boundaries before dispatch. Verifies the outer IDs against the current model, then defines the surface and adds the opening under one guarded operation. Rejection of the opening raises an exception that includes the surface index and can leave the definition in the model.</para><para>Use the wrapper's owning COM thread and reacquire Geometry after refresh. Mesh merge and save are separate operations.</para></remarks>
        /// <exception cref="ArgumentNullException">A required node, name or boundary is null.</exception>
        /// <exception cref="ArgumentException">The boundary or surface name is invalid.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The surface classification or automatic-generation selector is invalid.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The current binding is invalid, OpenSTAAD returned a malformed status, a required outer ID is missing, or the opening was rejected.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original HRESULT propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired Geometry receiver lacks a required native operation.</exception>
        /// <example><code>
        /// var outer = new[] { new StaadPro.Interop.Core.Entities.Node { Id = 11 }, new StaadPro.Interop.Core.Entities.Node { Id = 12 }, new StaadPro.Interop.Core.Entities.Node { Id = 13 } };
        /// var inner = new[] { new StaadPro.Interop.Core.Entities.Node(2, 0, 2), new StaadPro.Interop.Core.Entities.Node(3, 0, 2), new StaadPro.Interop.Core.Entities.Node(2, 0, 3) };
        /// Console.WriteLine(wrapper.Geometry.CreateAnnularParametricSurface("Ring", outer, inner));
        /// </code></example>
        int CreateAnnularParametricSurface(string surfaceName, IEnumerable<Node> outerVertices, IEnumerable<Node> innerVertices,
            SurfaceType type = SurfaceType.None, AutoGenerate autoGenerate = AutoGenerate.No);

        /// <summary>Defines a solid circular surface from ordered existing boundary nodes.</summary>
        /// <param name="surfaceName">Nonempty name of the new parametric surface.</param>
        /// <param name="center">Center in finite global coordinates and native model length units. The node ID is unused.</param>
        /// <param name="vertices">Ordered, distinct positive IDs for existing boundary nodes. The first three establish the local axes.</param>
        /// <param name="autoGenerate">Native automatic boundary and density control setting. Defaults to manual configuration.</param>
        /// <returns>Native zero-based surface index, or -1 when definition is rejected.</returns>
        /// <remarks><para>Adds a density point of 1 at the supplied center and adds the definition to the model. If a later stage fails, the already-created surface can remain.</para><para>Calls run on the wrapper's owning COM thread. Mesh merge and save are separate from this call.</para></remarks>
        /// <exception cref="ArgumentNullException">A required name, center or boundary is null.</exception>
        /// <exception cref="ArgumentException">The name or supplied boundary is malformed.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A coordinate or creation option is invalid.</exception>
        /// <exception cref="InvalidOperationException">The binding or caller thread is invalid, a required analytical node is missing, or OpenSTAAD rejects a later stage or returns an invalid acknowledgement.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. Earlier native changes may remain.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The Geometry binding lacks a required operation.</exception>
        /// <example><code>
        /// var center = new StaadPro.Interop.Core.Entities.Node(0, 0, 0);
        /// var boundary = new[] { new StaadPro.Interop.Core.Entities.Node { Id = 11 },
        ///     new StaadPro.Interop.Core.Entities.Node { Id = 12 }, new StaadPro.Interop.Core.Entities.Node { Id = 13 } };
        /// Console.WriteLine(wrapper.Geometry.CreateSolidCircularParametricSurface("Deck", center, boundary));
        /// </code></example>
        int CreateSolidCircularParametricSurface(string surfaceName, Node center, IEnumerable<Node> vertices,
            AutoGenerate autoGenerate = AutoGenerate.No);

        /// <summary>Creates a solid circular surface and its analytical boundary nodes.</summary>
        /// <param name="surfaceName">Nonempty name of the new parametric surface.</param>
        /// <param name="center">Center in finite global coordinates and native model length units. The node ID is unused.</param>
        /// <param name="radius">Finite positive outer radius in native length units.</param>
        /// <param name="divisions">Number of equally spaced outer boundary vertices, at least three.</param>
        /// <param name="idLastUsedNode">Last analytical node number before the reserved sequential IDs. Supply zero to start at 1 when those IDs are free.</param>
        /// <param name="autoGenerate">Native automatic boundary and density control setting. Defaults to manual configuration.</param>
        /// <returns>The native surface index, or -1 on definition rejection, with the generated boundary nodes.</returns>
        /// <remarks><para>Creates a global XZ ring at the center's Y coordinate, defines the surface, adds its center density point, and adds the definition to the model. Native failures after node creation may leave nodes or a surface in the model.</para><para>Calls run on the wrapper's owning COM thread. Generated IDs must be free and are read back after bulk node creation. Mesh merge and save are separate from this call.</para></remarks>
        /// <exception cref="ArgumentNullException">A required name, center or boundary is null.</exception>
        /// <exception cref="ArgumentException">The name or supplied boundary is malformed.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A coordinate or creation option is invalid, or generated coordinates, count or numbering are out of range.</exception>
        /// <exception cref="InvalidOperationException">The binding or caller thread is invalid, a required analytical node is missing or already in use, or OpenSTAAD rejects a later stage or returns an invalid acknowledgement.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. Earlier native changes may remain.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The Geometry binding lacks a required operation.</exception>
        /// <example><code>
        /// var center = new StaadPro.Interop.Core.Entities.Node(0, 0, 0);
        /// Console.WriteLine(wrapper.Geometry.CreateSolidCircularParametricSurface("Deck", center, 3, 24, 100).SurfaceId);
        /// </code></example>
        SolidCircularSurfaceResult CreateSolidCircularParametricSurface(string surfaceName, Node center,
            double radius, int divisions, int idLastUsedNode = 0, AutoGenerate autoGenerate = AutoGenerate.No);

        /// <summary>Defines an annular surface with generated outer and inner boundaries.</summary>
        /// <param name="surfaceName">Nonempty name of the new parametric surface.</param>
        /// <param name="center">Center in finite global coordinates and native model length units. The node ID is unused.</param>
        /// <param name="rOuter">Finite positive outer radius in native length units.</param>
        /// <param name="divOuter">Number of equally spaced outer boundary vertices, at least three.</param>
        /// <param name="rInner">Finite positive opening radius in native length units.</param>
        /// <param name="divInner">Number of equally spaced opening vertices, at least three.</param>
        /// <param name="idLastUsedNode">Last analytical node number before the reserved sequential IDs. Supply zero to start at 1 when those IDs are free.</param>
        /// <param name="autoGenerate">Native automatic boundary and density control setting. Defaults to manual configuration.</param>
        /// <returns>The native surface index, or -1 on definition rejection, with both generated boundaries.</returns>
        /// <remarks><para>Creates two concentric global XZ rings as analytical nodes before defining the surface and its polygonal opening. The inner radius must be smaller. Native failures can leave created nodes or a surface definition in the model.</para><para>Calls run on the wrapper's owning COM thread. Generated IDs must be free and are read back after bulk node creation. Mesh merge and save are separate from this call.</para></remarks>
        /// <exception cref="ArgumentNullException">A required name, center or boundary is null.</exception>
        /// <exception cref="ArgumentException">The name or supplied boundary is malformed.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A coordinate or creation option is invalid, or generated coordinates, count or numbering are out of range.</exception>
        /// <exception cref="InvalidOperationException">The binding or caller thread is invalid, a required analytical node is missing or already in use, or OpenSTAAD rejects a later stage or returns an invalid acknowledgement.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. Earlier native changes may remain.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The Geometry binding lacks a required operation.</exception>
        /// <example><code>
        /// var center = new StaadPro.Interop.Core.Entities.Node(0, 0, 0);
        /// Console.WriteLine(wrapper.Geometry.CreateAnnularParametricSurface("Ring", center, 4, 24, 2, 16, 100).SurfaceId);
        /// </code></example>
        AnnularSurfaceResult CreateAnnularParametricSurface(string surfaceName, Node center, double rOuter, int divOuter,
            double rInner, int divInner, int idLastUsedNode = 0, AutoGenerate autoGenerate = AutoGenerate.No);

        /// <summary>Defines an annular surface with an existing outer boundary and a generated inner opening.</summary>
        /// <param name="surfaceName">Nonempty name of the new parametric surface.</param>
        /// <param name="center">Center in finite global coordinates and native model length units. The node ID is unused.</param>
        /// <param name="peripheralNodes">Ordered, distinct positive IDs for the existing outer ring. The first three establish the local axes.</param>
        /// <param name="rInner">Finite positive opening radius in native length units.</param>
        /// <param name="divInner">Number of equally spaced opening vertices, at least three.</param>
        /// <param name="idLastUsedNode">Last analytical node number before the reserved sequential IDs. Supply zero to start at 1 when those IDs are free.</param>
        /// <param name="autoGenerate">Native automatic boundary and density control setting. Defaults to manual configuration.</param>
        /// <returns>The native surface index, or -1 on definition rejection, with generated opening nodes and an empty generated-periphery list.</returns>
        /// <remarks><para>Checks the existing outer node IDs before creating a global XZ ring at the center's Y coordinate. The inner ring must lie within the existing boundary. Native failures can leave created nodes or a surface definition in the model.</para><para>Calls run on the wrapper's owning COM thread. Generated IDs must be free and are read back after bulk node creation. Mesh merge and save are separate from this call.</para></remarks>
        /// <exception cref="ArgumentNullException">A required name, center or boundary is null.</exception>
        /// <exception cref="ArgumentException">The name or supplied boundary is malformed.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A coordinate or creation option is invalid, or generated coordinates, count or numbering are out of range.</exception>
        /// <exception cref="InvalidOperationException">The binding or caller thread is invalid, a required analytical node is missing or already in use, or OpenSTAAD rejects a later stage or returns an invalid acknowledgement.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. Earlier native changes may remain.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The Geometry binding lacks a required operation.</exception>
        /// <example><code>
        /// var center = new StaadPro.Interop.Core.Entities.Node(0, 0, 0);
        /// var boundary = new[] { new StaadPro.Interop.Core.Entities.Node { Id = 11 },
        ///     new StaadPro.Interop.Core.Entities.Node { Id = 12 }, new StaadPro.Interop.Core.Entities.Node { Id = 13 } };
        /// Console.WriteLine(wrapper.Geometry.CreateAnnularParametricSurface("Ring", center, boundary, 1, 16, 100).SurfaceId);
        /// </code></example>
        AnnularSurfaceResult CreateAnnularParametricSurface(string surfaceName, Node center, IEnumerable<Node> peripheralNodes,
            double rInner, int divInner, int idLastUsedNode = 0, AutoGenerate autoGenerate = AutoGenerate.No);

        /// <summary>Defines an annular surface with a generated outer ring and a supplied polygonal opening.</summary>
        /// <param name="surfaceName">Nonempty name of the surface definition.</param>
        /// <param name="center">Center of the outer ring in finite global coordinates and native model length units. Its node ID is unused.</param>
        /// <param name="rOuter">Finite positive outer radius in native model length units.</param>
        /// <param name="divOuter">Number of circumferential vertices, from 3 through 1,000,000.</param>
        /// <param name="openingNodes">At least three ordered inner boundary points inside the outer ring. OpenSTAAD uses their finite coordinates and ignores their IDs.</param>
        /// <param name="idLastUsedNode">ID immediately before the generated outer node range. Supply zero to start at 1 if those IDs are free.</param>
        /// <param name="autoGenerate">Native automatic boundary and density setting. The default uses manual configuration.</param>
        /// <returns>A result with the zero-based native surface index and the generated outer nodes. A rejected definition returns index -1 with the generated nodes. The generated opening-node list is empty.</returns>
        /// <remarks><para>Generates the outer ring in global XZ at the center's Y. Captures the opening before any write, checks free IDs, verifies the newly created analytical nodes, and adds the supplied polygonal opening after the definition succeeds. If opening creation fails, the surfaced exception gives the retained surface index. Earlier native changes can remain.</para><para>Call on the wrapper's owning COM thread. Reacquire Geometry after refresh. An error during or after native dispatch can leave a change in the model. Save is a separate operation.</para></remarks>
        /// <exception cref="ArgumentNullException">A required input is null.</exception>
        /// <exception cref="ArgumentException">The name or opening boundary is malformed.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An input coordinate, selector, radius, division count or generated ID range is invalid.</exception>
        /// <exception cref="InvalidOperationException">The binding is invalid, node creation or read-back is incomplete, or OpenSTAAD rejects the opening or returns an unexpected result.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired Geometry binding lacks a required operation.</exception>
        /// <example><code>
        /// var center = new StaadPro.Interop.Core.Entities.Node(0, 0, 0);
        /// var opening = new[] { new StaadPro.Interop.Core.Entities.Node(1, 0, 0), new StaadPro.Interop.Core.Entities.Node(0, 0, 1), new StaadPro.Interop.Core.Entities.Node(-1, 0, 0) };
        /// var ring = wrapper.Geometry.CreateAnnularParametricSurface("Deck", center, 4, 24, opening, 100);
        /// System.Console.WriteLine(ring.SurfaceId);
        /// </code></example>
        AnnularSurfaceResult CreateAnnularParametricSurface(string surfaceName, Node center, double rOuter, int divOuter,
            IEnumerable<Node> openingNodes, int idLastUsedNode = 0, AutoGenerate autoGenerate = AutoGenerate.No);

        /// <summary>Creates one analytical node with a supplied number and coordinates.</summary>
        /// <param name="node">Node whose positive free ID and finite global X, Y and Z coordinates are used in native model length units.</param>
        /// <returns>The current Geometry adapter after native read-back reports the requested node ID.</returns>
        /// <remarks><para>Captures the supplied values and checks that the node number is free before the void native call. Confirms that the ID appears in the node inventory after creation. Later edits to the supplied object do not edit the model.</para><para>Call on the wrapper's owning COM thread. Reacquire Geometry after refresh. An error during or after native dispatch can leave a change in the model. Save is a separate operation.</para></remarks>
        /// <exception cref="ArgumentNullException">A required input is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The node number is nonpositive or a coordinate is nonfinite.</exception>
        /// <exception cref="InvalidOperationException">The binding is invalid, the node number is already in use, or native read-back did not confirm creation.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired Geometry binding lacks a required operation.</exception>
        /// <example><code>
        /// wrapper.Geometry.CreateNode(new StaadPro.Interop.Core.Entities.Node(50, 1, 2, 3));
        /// </code></example>
        IOSGeometry CreateNode(Node node);

        /// <summary>Creates one analytical beam between existing nodes.</summary>
        /// <param name="beam">Member with a positive free ID and two distinct positive endpoint IDs. The order is start then end. Endpoint coordinates and beam property metadata are unused.</param>
        /// <returns>The current Geometry adapter after read-back confirms the requested member and ordered incidence.</returns>
        /// <remarks><para>Checks the existing node IDs and reserves no numbers. The member number must be free among beams, plates and solids. The method calls the void native creator and verifies the member ID and ordered endpoints afterward.</para><para>Call on the wrapper's owning COM thread. Reacquire Geometry after refresh. An error during or after native dispatch can leave a change in the model. Save is a separate operation.</para></remarks>
        /// <exception cref="ArgumentNullException">A required input is null.</exception>
        /// <exception cref="ArgumentException">Required corner or end nodes are absent or their IDs are invalid.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The member number is nonpositive.</exception>
        /// <exception cref="InvalidOperationException">The binding is invalid, the number is in use, a node is missing, or native read-back did not confirm the requested incidence.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired Geometry binding lacks a required operation.</exception>
        /// <example><code>
        /// var start = new StaadPro.Interop.Core.Entities.Node { Id = 11 };
        /// var end = new StaadPro.Interop.Core.Entities.Node { Id = 12 };
        /// wrapper.Geometry.CreateBeam(new StaadPro.Interop.Core.Entities.Beam(50, start, end));
        /// </code></example>
        IOSGeometry CreateBeam(Beam beam);

        /// <summary>Creates a triangular or quadrilateral analytical plate between existing nodes.</summary>
        /// <param name="plate">Plate with a positive free ID and ordered positive corner node IDs. A, B and C must be distinct. Null D or a D that repeats an earlier corner represents a triangle.</param>
        /// <returns>The current Geometry adapter after read-back confirms the requested plate and ordered incidence.</returns>
        /// <remarks><para>Preserves the corner sequence and sends A as the fourth native corner for a triangle. The requested number must be free among beams, plates and solids. The native creator returns void, so the wrapper verifies the plate ID and incidence afterward.</para><para>Call on the wrapper's owning COM thread. Reacquire Geometry after refresh. An error during or after native dispatch can leave a change in the model. Save is a separate operation.</para></remarks>
        /// <exception cref="ArgumentNullException">A required input is null.</exception>
        /// <exception cref="ArgumentException">Required corner or end nodes are absent or their IDs are invalid.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The plate number is nonpositive.</exception>
        /// <exception cref="InvalidOperationException">The binding is invalid, the number is in use, a node is missing, or native read-back did not confirm the requested incidence.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired Geometry binding lacks a required operation.</exception>
        /// <example><code>
        /// var a = new StaadPro.Interop.Core.Entities.Node { Id = 11 };
        /// var b = new StaadPro.Interop.Core.Entities.Node { Id = 12 };
        /// var c = new StaadPro.Interop.Core.Entities.Node { Id = 13 };
        /// wrapper.Geometry.CreatePlate(new StaadPro.Interop.Core.Entities.Plate(a, b, c) { Id = 51 });
        /// </code></example>
        IOSGeometry CreatePlate(Plate plate);

        /// <summary>Adds a node at finite global coordinates and lets OpenSTAAD assign its number.</summary>
        /// <param name="node">Supplied coordinates in native model length units. The ID on the supplied object is ignored.</param>
        /// <returns>The positive native node number, zero when native success reports no number, or -2004 when native creation is rejected. A positive number is confirmed in the current node inventory.</returns>
        /// <remarks>Captures coordinates before dispatch and leaves the supplied object unchanged. Native geometry update settings can affect whether an existing node is updated. Call on the wrapper's owning COM thread. Reacquire Geometry after refresh. Saving is a separate operation.</remarks>
        /// <exception cref="ArgumentNullException">The node is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A global coordinate is not finite.</exception>
        /// <exception cref="InvalidOperationException">The binding is invalid, the reply is malformed or unsupported, or a returned number is absent from the native inventory.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired Geometry binding lacks a required operation.</exception>
        /// <example><code>
        /// var newId = wrapper.Geometry.AddNode(new StaadPro.Interop.Core.Entities.Node(1.0, 2.0, 3.0));
        /// System.Console.WriteLine(newId);
        /// </code></example>
        int AddNode(Node node);

        /// <summary>Creates analytical nodes with caller-assigned numbers using one native batch.</summary>
        /// <param name="nodes">Set of nodes with distinct positive IDs and finite global coordinates in native model length units.</param>
        /// <param name="nThreads">Source-compatible value from 1 through 512. Native dispatch uses one call on the wrapper's owning COM thread.</param>
        /// <returns>The current Geometry adapter after read-back confirms the requested node IDs. An empty set returns the current adapter without a native call.</returns>
        /// <remarks>Captures every supplied entry and validates the complete batch before the first native write. Sends a Double coordinate matrix with X, Y and Z columns. Supplies caller-assigned IDs and confirms all requested IDs in the final node inventory. Reacquire Geometry after refresh. A native error or a failed read-back can leave partial changes in the active model. Inspect changes before retrying. Saving is a separate operation.</remarks>
        /// <exception cref="ArgumentNullException">The set or an entity in it is null.</exception>
        /// <exception cref="ArgumentException">The set exceeds the supported size, repeats an ID.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside 1 through 512. A coordinate is nonfinite or a number is nonpositive.</exception>
        /// <exception cref="InvalidOperationException">The binding is invalid, a number is in use, required nodes are missing, the resulting inventory exceeds the read-back limit, or native read-back fails.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired Geometry binding lacks a required operation.</exception>
        /// <example><code>
        /// var nodes = new System.Collections.Generic.HashSet&lt;StaadPro.Interop.Core.Entities.Node&gt; { new(100, 1, 2, 3), new(101, 2, 2, 3) };
        /// wrapper.Geometry.CreateMultipleNodes(nodes, nThreads: 1);
        /// </code></example>
        IOSGeometry CreateMultipleNodes(HashSet<Node> nodes, int nThreads);

        /// <summary>Creates analytical nodes from an ordered sequence of node objects.</summary>
        /// <param name="nodes">A finite sequence of nodes with distinct positive IDs and finite global X, Y and Z coordinates in model length units.</param>
        /// <returns>The current Geometry adapter for fluent chaining after OpenSTAAD reports all requested node IDs. An empty sequence makes no native calls.</returns>
        /// <remarks>
        /// Use this overload for arrays, lists and generated sequences. It enumerates once, captures IDs and coordinates in input order,
        /// and shares the same bounded native batch and inventory verification as <see cref="IOSGeometry.CreateMultipleNodes(HashSet{Node}, int)"/>.
        /// The operation uses the current wrapper's owning COM thread. It checks for occupied IDs before dispatch and reads the resulting ID inventory.
        /// Coordinates are sent to STAAD in model units. Saving is a separate operation. If dispatch or read-back fails, inspect the active model before retrying.
        /// </remarks>
        /// <exception cref="ArgumentNullException">The sequence contains a null node or is null.</exception>
        /// <exception cref="ArgumentException">An ID is repeated or the sequence exceeds the supported batch limit.</exception>
        /// <exception cref="ArgumentOutOfRangeException">An ID is nonpositive or a coordinate is nonfinite.</exception>
        /// <exception cref="InvalidOperationException">The binding is invalid, an ID is occupied, or the resulting inventory cannot be verified.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The binding lacks a required native operation.</exception>
        /// <example><code>
        /// var nodes = new[] { new StaadPro.Interop.Core.Entities.Node(100, 0, 0, 0), new StaadPro.Interop.Core.Entities.Node(101, 2, 0, 0) };
        /// wrapper.Geometry.CreateMultipleNodes(nodes);
        /// </code></example>
        IOSGeometry CreateMultipleNodes(IEnumerable<Node> nodes);

        /// <summary>Creates analytical nodes through the explicit Root binding of this wrapper.</summary>
        /// <param name="openStaad">The current Root adapter from the wrapper that owns this Geometry adapter.</param>
        /// <param name="nodeCollection">An ordered sequence of up to 1,000,000 nodes. Each needs a distinct positive ID and finite X, Y and Z coordinates in model length units.</param>
        /// <returns>The current Geometry adapter after OpenSTAAD reports all requested IDs. An empty sequence completes without native calls.</returns>
        /// <remarks>
        /// Call on the owning COM thread. Capture the sequence once after validating the Root and Geometry bindings,
        /// then check that the IDs are available and submit a single batch. Prepare the nodes before calling when coordinates
        /// require native queries. The current node inventory is read again after dispatch. If a dispatch or read-back fails,
        /// inspect the active model for partial changes before retrying. Save changes explicitly.
        /// </remarks>
        /// <exception cref="ArgumentNullException">An argument or item in the sequence is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A node ID is nonpositive or a coordinate is nonfinite.</exception>
        /// <exception cref="ArgumentException">The Root binding is foreign or replaced, a node ID is repeated, or the sequence is too large.</exception>
        /// <exception cref="InvalidOperationException">The Geometry binding is invalid, a node ID is occupied, or the resulting inventory cannot be verified.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native operation is unavailable.</exception>
        /// <example><code>
        /// var nodes = new[] { new StaadPro.Interop.Core.Entities.Node(100, 0, 0, 0), new StaadPro.Interop.Core.Entities.Node(101, 2, 0, 0) };
        /// wrapper.Geometry.CreateMultipleNodesExtended(wrapper.Root, nodes);
        /// </code></example>
        IOSGeometry CreateMultipleNodesExtended(IOSRoot openStaad, IEnumerable<Node> nodeCollection);

        /// <summary>Merges existing analytical nodes into one retained node.</summary>
        /// <param name="openStaad">The current Root adapter from the wrapper that owns this Geometry adapter.</param>
        /// <param name="retain">The existing node whose positive ID remains in the model. Its coordinates are not used as inputs.</param>
        /// <param name="nodesToMerge">A sequence of distinct existing positive node IDs that includes the retained ID once. At most 1,000,000 entries are accepted.</param>
        /// <returns>The current Geometry adapter for fluent chaining. Passing only the retained ID makes no native calls.</returns>
        /// <remarks>
        /// Capture the nodes once in sequence order, verify their IDs in the active analytical model, and submit one native merge
        /// on the wrapper's owning COM thread. Verify that the retained and unrelated node IDs still exist and the merged-away IDs are gone.
        /// STAAD.Pro applies the connectivity changes. Inspect the model if the native operation or verification fails. Save changes explicitly.
        /// </remarks>
        /// <exception cref="ArgumentNullException">An argument or an entry in the sequence is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A supplied ID is nonpositive.</exception>
        /// <exception cref="ArgumentException">The Root adapter is foreign or replaced, the retained ID is absent, an ID is repeated, or the batch is too large.</exception>
        /// <exception cref="InvalidOperationException">The binding is invalid, an ID is absent from the model, or the native merge or read-back failed.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The native operation failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The binding lacks a required native operation.</exception>
        /// <example><code>
        /// var retain = wrapper.Geometry.GetNode(11);
        /// var merge = wrapper.Geometry.GetNode(12);
        /// wrapper.Geometry.MergeNodesExtended(wrapper.Root, retain, new[] { retain, merge });
        /// </code></example>
        IOSGeometry MergeNodesExtended(IOSRoot openStaad, Node retain, IEnumerable<Node> nodesToMerge);

        /// <summary>Creates a batch of analytical beams between existing nodes.</summary>
        /// <param name="beams">Set of beams with distinct positive IDs. Each beam requires two distinct positive endpoint IDs, in start and end order. Other metadata is ignored.</param>
        /// <param name="nThreads">Source-compatible value from 1 through 512. Native dispatch uses one call on the wrapper's owning COM thread.</param>
        /// <returns>The current Geometry adapter after read-back confirms the requested beam IDs and ordered incidence. An empty set returns the current adapter without a native call.</returns>
        /// <remarks>Captures every supplied entry and validates the complete batch before the first native write. Verifies endpoint IDs and checks target numbers across beams, plates and solids. Sends two ordered integer incidence columns and checks the resulting IDs and endpoints. Reacquire Geometry after refresh. A native error or a failed read-back can leave partial changes in the active model. Inspect changes before retrying. Saving is a separate operation.</remarks>
        /// <exception cref="ArgumentNullException">The set or an entity in it is null.</exception>
        /// <exception cref="ArgumentException">The set exceeds the supported size, repeats an ID or contains invalid incidence.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside 1 through 512. A member number is nonpositive.</exception>
        /// <exception cref="InvalidOperationException">The binding is invalid, a number is in use, required nodes are missing, the resulting inventory exceeds the read-back limit, or native read-back fails.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired Geometry binding lacks a required operation.</exception>
        /// <example><code>
        /// var start = new StaadPro.Interop.Core.Entities.Node { Id = 11 };
        /// var end = new StaadPro.Interop.Core.Entities.Node { Id = 12 };
        /// var beams = new System.Collections.Generic.HashSet&lt;StaadPro.Interop.Core.Entities.Beam&gt; { new(102, start, end) };
        /// wrapper.Geometry.CreateMultipleBeams(beams, nThreads: 1);
        /// </code></example>
        IOSGeometry CreateMultipleBeams(HashSet<Beam> beams, int nThreads);

        /// <summary>Creates analytical beams through an explicit Root binding and verifies their ordered endpoints.</summary>
        /// <param name="openStaad">The current Root adapter from the wrapper that owns this Geometry adapter.</param>
        /// <param name="beamCollection">An ordered sequence of up to 1,000,000 beams. Each beam needs a distinct positive ID and two distinct existing endpoint IDs.</param>
        /// <returns>The current Geometry adapter after the created IDs and ordered incidence are verified. An empty sequence completes without native calls.</returns>
        /// <remarks>
        /// Call on the wrapper's owning COM thread. Validates the Root and Geometry bindings before enumerating
        /// the supplied beams once. Prepare detached beam objects first if their incidence requires native queries.
        /// Checks endpoint availability and number collisions with beams, plates and solids before submitting
        /// a native batch with two integer incidence columns. Inspect the model if dispatch or read-back fails,
        /// since a partial edit can remain. Save changes explicitly.
        /// </remarks>
        /// <exception cref="ArgumentNullException">An argument or a beam in the sequence is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A beam ID is nonpositive.</exception>
        /// <exception cref="ArgumentException">The Root binding is foreign or replaced, the batch is too large, or beam IDs or incidence are invalid.</exception>
        /// <exception cref="InvalidOperationException">The Geometry binding is invalid, an ID is occupied, an endpoint is missing, or read-back failed.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native operation is unavailable.</exception>
        /// <example><code>
        /// var start = new StaadPro.Interop.Core.Entities.Node { Id = 11 };
        /// var end = new StaadPro.Interop.Core.Entities.Node { Id = 12 };
        /// var beams = new[] { new StaadPro.Interop.Core.Entities.Beam(102, start, end) };
        /// wrapper.Geometry.CreateMultipleBeamsExtended(wrapper.Root, beams);
        /// </code></example>
        IOSGeometry CreateMultipleBeamsExtended(IOSRoot openStaad, IEnumerable<Beam> beamCollection);

        /// <summary>Creates a batch of triangular or quadrilateral analytical plates between existing nodes.</summary>
        /// <param name="plates">Set of plates with distinct positive IDs. Each requires three distinct positive corner IDs and can supply a fourth. A missing or repeated fourth corner means a triangle.</param>
        /// <param name="nThreads">Source-compatible value from 1 through 512. Native dispatch uses one call on the wrapper's owning COM thread.</param>
        /// <returns>The current Geometry adapter after read-back confirms the requested plate IDs and ordered incidence. An empty set returns the current adapter without a native call.</returns>
        /// <remarks>Captures every supplied entry and validates the complete batch before the first native write. Verifies corner IDs and checks target numbers across beams, plates and solids. Sends A again as the fourth corner for a triangle. The final incidence check accepts zero or a repeated corner for the fourth slot of a triangle. Reacquire Geometry after refresh. A native error or a failed read-back can leave partial changes in the active model. Inspect changes before retrying. Saving is a separate operation.</remarks>
        /// <exception cref="ArgumentNullException">The set or an entity in it is null.</exception>
        /// <exception cref="ArgumentException">The set exceeds the supported size, repeats an ID or contains invalid incidence.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside 1 through 512. A plate number is nonpositive.</exception>
        /// <exception cref="InvalidOperationException">The binding is invalid, a number is in use, required nodes are missing, the resulting inventory exceeds the read-back limit, or native read-back fails.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native dispatch failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired Geometry binding lacks a required operation.</exception>
        /// <example><code>
        /// var a = new StaadPro.Interop.Core.Entities.Node { Id = 11 };
        /// var b = new StaadPro.Interop.Core.Entities.Node { Id = 12 };
        /// var c = new StaadPro.Interop.Core.Entities.Node { Id = 13 };
        /// var plates = new System.Collections.Generic.HashSet&lt;StaadPro.Interop.Core.Entities.Plate&gt; { new(a, b, c) { Id = 103 } };
        /// wrapper.Geometry.CreateMultiplePlates(plates, nThreads: 1);
        /// </code></example>
        IOSGeometry CreateMultiplePlates(HashSet<Plate> plates, int nThreads);

        /// <summary>Moves an existing analytical node to the supplied global coordinates.</summary>
        /// <param name="id">Positive node number in the active model.</param>
        /// <param name="x">Finite global X coordinate in native model length units.</param>
        /// <param name="y">Finite global Y coordinate in native model length units.</param>
        /// <param name="z">Finite global Z coordinate in native model length units.</param>
        /// <returns>The current Geometry adapter after the requested coordinates are confirmed.</returns>
        /// <remarks>Checks the node inventory before calling the native setter. Reads the coordinates back, allowing floating-point rounding from native unit conversions. Connected geometry follows the native edit. Call on the wrapper's owning COM thread. A failed read-back can follow an applied edit. Save is a separate operation.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The node number is nonpositive or a coordinate is nonfinite.</exception>
        /// <exception cref="InvalidOperationException">The binding is stale, the node is absent, or native read-back could not confirm the coordinates.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native transport failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native Geometry binding is missing a required function.</exception>
        /// <example><code>
        /// wrapper.Geometry.SetNodeCoordinate(11, 2.0, 3.0, 4.0);
        /// </code></example>
        IOSGeometry SetNodeCoordinate(int id, double x, double y, double z);

        /// <summary>Creates one named analytical node, beam or plate group.</summary>
        /// <param name="entityGroup">Group name, entity family and the positive IDs of existing members in that family.</param>
        /// <returns>The current Geometry adapter after native verification.</returns>
        /// <remarks>The group must have a unique name. Dispatches one native CreateGroupEx call and verifies the group's name and complete membership. Name checks are case-insensitive and account for STAAD's optional leading underscore. Runs on the owning COM thread. A failed native write or read-back can leave earlier groups in the active model. Save is a separate operation.</remarks>
        /// <exception cref="ArgumentNullException">A group definition or its containing sequence is null.</exception>
        /// <exception cref="ArgumentException">A name or set of members is invalid, or the batch contains repeated names or exceeds the supported size.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The entity family is unsupported or a member ID is nonpositive.</exception>
        /// <exception cref="InvalidOperationException">The binding is invalid, a name is already in use, a member is absent, or a native operation or its read-back fails.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native transport failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native Geometry binding is missing a required function.</exception>
        /// <example><code>
        /// var group = new StaadPro.Interop.Core.Entities.EntityGroup { GroupName = "_FloorNodes", EntityType = StaadPro.Interop.Core.Enums.EntityType.Nodes };
        /// group.Entities.Add(11);
        /// wrapper.Geometry.CreateGroupFrom(group);
        /// </code></example>
        IOSGeometry CreateGroupFrom(EntityGroup entityGroup);

        /// <summary>Creates a sequence of named analytical node, beam or plate groups.</summary>
        /// <param name="entityGroups">Sequence of at most 1,000,000 group definitions. Each definition supplies a unique name and a nonempty set of existing positive IDs in one entity family.</param>
        /// <returns>The current Geometry adapter after native verification. An empty sequence returns the adapter without native dispatch.</returns>
        /// <remarks>Captures all definitions once and checks every name and ID before the first write. Creates each group in sequence and verifies all memberships after dispatch. Name checks are case-insensitive and account for STAAD's optional leading underscore. Runs on the owning COM thread. A failed native write or read-back can leave earlier groups in the active model. Save is a separate operation.</remarks>
        /// <exception cref="ArgumentNullException">A group definition or its containing sequence is null.</exception>
        /// <exception cref="ArgumentException">A name or set of members is invalid, or the batch contains repeated names or exceeds the supported size.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The entity family is unsupported or a member ID is nonpositive.</exception>
        /// <exception cref="InvalidOperationException">The binding is invalid, a name is already in use, a member is absent, or a native operation or its read-back fails.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native transport failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native Geometry binding is missing a required function.</exception>
        /// <example><code>
        /// var group = new StaadPro.Interop.Core.Entities.EntityGroup { GroupName = "_FloorNodes", EntityType = StaadPro.Interop.Core.Enums.EntityType.Nodes };
        /// group.Entities.Add(11);
        /// wrapper.Geometry.CreateGroupFrom(new[] { group });
        /// </code></example>
        IOSGeometry CreateGroupFrom(IEnumerable<EntityGroup> entityGroups);

        /// <summary>Returns the names of groups in one native group family.</summary>
        /// <param name="groupType">A defined group family, including nodes, beams, plates, solids, mixed geometry or floor beams.</param>
        /// <returns>An owned read-only sequence of names in native order. A zero group count returns an empty sequence.</returns>
        /// <remarks>Uses the native family count to size the array, checks the list status and count, and preserves the returned spelling. Enumerating the result makes no native calls. Acquire and call the Geometry adapter on its owning COM thread.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The group family is undefined.</exception>
        /// <exception cref="InvalidOperationException">The binding is invalid, native retrieval fails, or the count, list or name data is malformed or inconsistent.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native transport failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native Geometry binding is missing a required function.</exception>
        /// <example><code>
        /// foreach (string name in wrapper.Geometry.GetGroupNames(StaadPro.Interop.Core.Enums.GroupType.Beams))
        ///     System.Console.WriteLine(name);
        /// </code></example>
        IEnumerable<string> GetGroupNames(GroupType groupType);

        /// <summary>Reads the highest node number reported by OpenSTAAD.</summary>
        /// <returns>The positive maximum node ID, zero when native returns zero, or -1 for the documented native general-error result.</returns>
        /// <remarks>This value is independent of node count, selection order and creation order. Numbering can contain gaps. Check for a positive value before using it as an ID. Calls the native function once on the wrapper's owning COM thread.</remarks>
        /// <exception cref="InvalidOperationException">The binding is stale, or OpenSTAAD returns a non-integral value, a number outside Int32, or a negative code other than -1.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native transport failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native Geometry operation is unavailable.</exception>
        /// <example><code>
        /// int last = wrapper.Geometry.GetLastNodeNo();
        /// if (last &gt; 0) System.Console.WriteLine(last);
        /// </code></example>
        int GetLastNodeNo();

        /// <summary>Reads the highest analytical beam member number reported by OpenSTAAD.</summary>
        /// <returns>The positive maximum beam ID, zero when native returns zero, or -1 for the documented native general-error result.</returns>
        /// <remarks>This value is independent of beam count, selection order and creation order. Numbering can contain gaps. Check for a positive value before using it as an ID. Calls the native function once on the wrapper's owning COM thread.</remarks>
        /// <exception cref="InvalidOperationException">The binding is stale, or OpenSTAAD returns a non-integral value, a number outside Int32, or a negative code other than -1.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native transport failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native Geometry operation is unavailable.</exception>
        /// <example><code>
        /// int last = wrapper.Geometry.GetLastBeamNo();
        /// if (last &gt; 0) System.Console.WriteLine(last);
        /// </code></example>
        int GetLastBeamNo();

        /// <summary>Reads the highest analytical plate number reported by OpenSTAAD.</summary>
        /// <returns>The positive maximum plate ID, zero when native returns zero, or -1 for the documented native general-error result.</returns>
        /// <remarks>This value is independent of plate count, selection order and creation order. Numbering can contain gaps. Check for a positive value before using it as an ID. Calls the native function once on the wrapper's owning COM thread.</remarks>
        /// <exception cref="InvalidOperationException">The binding is stale, or OpenSTAAD returns a non-integral value, a number outside Int32, or a negative code other than -1.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native transport failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native Geometry operation is unavailable.</exception>
        /// <example><code>
        /// int last = wrapper.Geometry.GetLastPlateNo();
        /// if (last &gt; 0) System.Console.WriteLine(last);
        /// </code></example>
        int GetLastPlateNo();

        /// <summary>Returns the node, beam and plate group names in the active model.</summary>
        /// <returns>An owned read-only sequence. Node groups come first, followed by beam groups and then plate groups. Names retain native order within each family.</returns>
        /// <remarks>Use GetGroupNames with a specific GroupType to read a solid, mixed geometry or floor family. Each included list uses qualified native count and name outputs. The combined snapshot is completed on the owning COM thread before the sequence is returned. External edits can occur between family reads.</remarks>
        /// <exception cref="InvalidOperationException">The binding is stale or a native group count, status or name list is invalid or inconsistent.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">Native transport failed. The original exception propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native Geometry operation is unavailable.</exception>
        /// <example><code>
        /// foreach (string name in wrapper.Geometry.GetAllGroupNames())
        ///     System.Console.WriteLine(name);
        /// </code></example>
        IEnumerable<string> GetAllGroupNames();

        /// <summary>Reads the native entity IDs assigned to one named group.</summary>
        /// <param name="groupName">The exact group name supplied by OpenSTAAD, such as <c>_COLUMNS</c>.</param>
        /// <returns>A detached, read-only sequence in native member order. An observed count of zero produces an empty sequence.</returns>
        /// <remarks>
        /// <para>OpenSTAAD reports numbers without their entity types. For a mixed group, interpret the IDs using the model's group definition. The method compares the count before and after filling the array.</para>
        /// <para>Use the current Geometry adapter on its owning COM thread. Calls complete before the result is returned. Reacquire Geometry after refreshing the wrapper. External edits can occur during the read.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The name is null.</exception>
        /// <exception cref="ArgumentException">The name is blank or contains whitespace or control characters.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, the native output is malformed, or the model changed during a checked read.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. Its exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native signature is unavailable.</exception>
        /// <example><code>
        /// foreach (int id in wrapper.Geometry.GetIdsOfEntitiesInGroup("_COLUMNS"))
        ///     Console.WriteLine(id);
        /// </code></example>
        IEnumerable<int> GetIdsOfEntitiesInGroup(string groupName);

        /// <summary>Reads and concatenates the native entity IDs of the named groups.</summary>
        /// <param name="groupNames">An ordered sequence of up to 1,000,000 exact native group names.</param>
        /// <param name="nThreads">A compatibility value from 1 through 512. Native calls execute sequentially.</param>
        /// <returns>A detached, read-only sequence in requested group order and native member order within each group. Repeated names and overlapping IDs retain their occurrences.</returns>
        /// <remarks>
        /// <para>Enumerates and validates the input once before reading any group. The combined result can contain up to 1,000,000 IDs. An empty name sequence requires no native reads.</para>
        /// <para>Use the current Geometry adapter on its owning COM thread. Calls complete before the result is returned. Reacquire Geometry after refreshing the wrapper. External edits can occur during the read.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The sequence or an entry is null.</exception>
        /// <exception cref="ArgumentException">A name is blank, contains whitespace or control characters, or the sequence exceeds the supported length.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, the native output is malformed, or the model changed during a checked read.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. Its exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native signature is unavailable.</exception>
        /// <example><code>
        /// foreach (int id in wrapper.Geometry.GetIdsOfEntitiesInGroups(new[] { "_COLUMNS", "_GIRDERS" }, nThreads: 1))
        ///     Console.WriteLine(id);
        /// </code></example>
        IEnumerable<int> GetIdsOfEntitiesInGroups(IEnumerable<string> groupNames, int nThreads);

        /// <summary>Distributes signed torque into global X and Z nodal forces for one analytical node group.</summary>
        /// <param name="nodeGroupName">The name of a node group in the active model. Matching is case-insensitive and accepts an optional leading underscore.</param>
        /// <param name="torqueToBeDistributed">Finite torque in consistent force-times-model-length units. A positive value produces a right-hand moment about global Y.</param>
        /// <param name="nThreads">Compatibility value from 1 through 512. Geometry is read on the wrapper's owning COM thread.</param>
        /// <returns>A new list of node IDs and their global Fx and Fz values. An empty group returns an empty list. Zero torque yields zero forces.</returns>
        /// <remarks>
        /// Qualifies the node group and its full membership, then distributes forces tangentially about the arithmetic
        /// center of the group in the global X-Z plane. The resultant X and Z forces balance, and the summed
        /// scalar <c>(z - cz) * Fx - (x - cx) * Fz</c> equals the requested torque within floating-point precision.
        /// The projection uses global X and Z for both model orientations. Use nodes at a common elevation for a
        /// force system that produces only a global Y moment. The returned forces are detached from the model.
        /// </remarks>
        /// <exception cref="ArgumentNullException">The group name is null.</exception>
        /// <exception cref="ArgumentException">The group name is blank or invalid.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The torque is nonfinite or the compatibility thread count is out of range.</exception>
        /// <exception cref="InvalidOperationException">The binding, group membership or coordinates cannot be qualified, a nonzero torque has no X-Z lever arm, or a result is outside the supported finite range.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A required native query failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native query is unavailable.</exception>
        /// <example><code>
        /// foreach (var force in wrapper.Geometry.DistributeTorque("_TORSION", 100.0, nThreads: 1))
        ///     Console.WriteLine($"{force.NodeId}: Fx={force.Fx}, Fz={force.Fz}");
        /// </code></example>
        List<TorqueNodalForce> DistributeTorque(string nodeGroupName, double torqueToBeDistributed, int nThreads);

        /// <summary>Distributes a signed global Y torque across an analytical node group and returns a settled task.</summary>
        /// <param name="nodeGroupName">The name of a node group in the active model. Comparison ignores case and an optional leading underscore.</param>
        /// <param name="torqueToBeDistributed">Finite force-times-model-length value. Positive torque uses the right-hand global Y convention.</param>
        /// <param name="nThreads">Compatibility value from 1 through 512. The read and calculation finish on the wrapper's owning COM thread.</param>
        /// <returns>A task containing detached nodal forces, with the node ID and global Fx and Fz for each member. An empty group yields an empty list. Zero torque yields zero forces.</returns>
        /// <remarks>
        /// Use this method when composing a task-based Geometry workflow. The caller must be on the wrapper's
        /// owning COM thread. The method completes the native read and computation before returning.
        /// It uses the same centroid, sign convention and equilibrium checks as <see cref="IOSGeometry.DistributeTorque(string, double, int)"/>.
        /// Await the result to observe failures. Use a planar group at a common elevation when you need only
        /// a global Y moment, and reacquire Geometry after refreshing the wrapper.
        /// </remarks>
        /// <exception cref="ArgumentNullException">The group name is null. The task faults.</exception>
        /// <exception cref="ArgumentException">The group name is blank or invalid. The task faults.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The torque is nonfinite or the compatibility thread count is out of range. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The calling thread, binding, group membership or coordinates are invalid, a nonzero torque has no X-Z lever arm, or a result is outside the supported finite range. The task faults.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A required native call failed. The task faults with its original exception.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The Geometry binding lacks a required query. The task faults.</exception>
        /// <example><code>
        /// var forces = wrapper.Geometry.DistributeTorqueAsync("_TORSION", 100.0, nThreads: 1).GetAwaiter().GetResult();
        /// foreach (var force in forces)
        ///     Console.WriteLine($"{force.NodeId}: Fx={force.Fx}, Fz={force.Fz}");
        /// </code></example>
        Task<List<TorqueNodalForce>> DistributeTorqueAsync(string nodeGroupName, double torqueToBeDistributed, int nThreads);

        /// <summary>Hydrates entities from one node, beam or plate group in the active model.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="groupName">The name of a group in the requested analytical entity family.</param>
        /// <param name="nThreads">A compatibility value from 1 through 512. Native calls execute sequentially.</param>
        /// <returns>A fresh set of detached entities with coordinates in the native length unit. An empty group produces an empty set.</returns>
        /// <remarks>
        /// <para>Checks the group's family before interpreting its IDs. Group names are compared case-insensitively with an optional leading underscore. Hydrates only members present in the current analytical inventory. Beams and plates share incident node objects within the result. Keep IDs unchanged while objects belong to the set.</para>
        /// <para>Use the current Geometry adapter on its owning COM thread. Calls complete before the result is returned. Reacquire Geometry after refreshing the wrapper. External edits can occur during the read.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The name is null.</exception>
        /// <exception cref="ArgumentException">The name is blank or contains whitespace or control characters.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="NotSupportedException">The requested type is unsupported.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, the native output is malformed, or the model changed during a checked read.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. Its exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native signature is unavailable.</exception>
        /// <example><code>
        /// foreach (var beam in wrapper.Geometry.GetEntitiesInGroup&lt;StaadPro.Interop.Core.Entities.Beam&gt;("_COLUMNS", nThreads: 1))
        ///     Console.WriteLine(beam.StartNode.Id);
        /// </code></example>
        HashSet<T> GetEntitiesInGroup<T>(string groupName, int nThreads) where T : class, IEntity;

        /// <summary>Matches one group's native IDs against caller-supplied entities.</summary>
        /// <typeparam name="T">An entity type implementing <see cref="IEntity"/>.</typeparam>
        /// <param name="groupName">The exact group name supplied by OpenSTAAD.</param>
        /// <param name="allEntities">A non-null set of up to 1,000,000 entities from the group's model and entity family, with positive IDs.</param>
        /// <param name="nThreads">A compatibility value from 1 through 512. Native calls execute sequentially.</param>
        /// <returns>A new set with the supplied comparer and matching entity instances. IDs absent from the supplied set are omitted.</returns>
        /// <remarks>
        /// <para>Uses the supplied objects and reads only group membership from OpenSTAAD. Group membership supplies IDs without entity types. Ensure that the supplied objects belong to the intended family before matching, especially when different families reuse IDs.</para>
        /// <para>Use the current Geometry adapter on its owning COM thread. Calls complete before the result is returned. Reacquire Geometry after refreshing the wrapper. External edits can occur during the read.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The name or set is null.</exception>
        /// <exception cref="ArgumentException">The name is invalid, the set is too large, or an entity is null or has a nonpositive ID.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling context is invalid, the native output is malformed, or the model changed during a checked read.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. Its exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native signature is unavailable.</exception>
        /// <example><code>
        /// var available = wrapper.Geometry.GetAllEntities&lt;StaadPro.Interop.Core.Entities.Beam&gt;(nThreads: 1);
        /// foreach (var beam in wrapper.Geometry.GetEntitiesInGroup("_COLUMNS", available, nThreads: 1))
        ///     Console.WriteLine(beam.Id);
        /// </code></example>
        HashSet<T> GetEntitiesInGroup<T>(string groupName, HashSet<T> allEntities, int nThreads) where T : IEntity;

        /// <summary>Hydrates the union of analytical entities assigned to the requested named groups.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="groupNames">An ordered sequence of up to 1,000,000 names from the requested analytical family.</param>
        /// <param name="nThreads">A compatibility value from 1 through 512. Native calls execute sequentially.</param>
        /// <returns>A new set of detached matching entities with one entity per ID. Empty input produces an empty set.</returns>
        /// <remarks>
        /// <para>Checks all requested names against the selected family before reading membership. Matches names case-insensitively with an optional leading underscore. Repeated names and overlapping IDs load each entity once. IDs absent from the current analytical inventory are omitted.</para>
        /// <para>Runs to completion on the current Geometry adapter's owning COM thread and accepts up to 1,000,000 membership entries across the requested groups. Reacquire Geometry after refreshing the wrapper. External edits can occur between native reads.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The sequence or one of its names is null.</exception>
        /// <exception cref="ArgumentException">The sequence exceeds the supported length or includes a blank name, whitespace or control characters.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">A group, binding or native output is invalid, or a checked native inventory changes.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native call fails. Its exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native signature is unavailable.</exception>
        /// <example><code>
        /// foreach (var member in wrapper.Geometry.GetEntitiesInGroups&lt;StaadPro.Interop.Core.Entities.Beam&gt;(new[] { "_COLUMNS", "_GIRDERS" }, nThreads: 1))
        ///     Console.WriteLine(member.Id);
        /// </code></example>
        HashSet<T> GetEntitiesInGroups<T>(IEnumerable<string> groupNames, int nThreads) where T : class, IEntity;

        /// <summary>Reads every group in the requested analytical family and hydrates its model entities.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="nThreads">A compatibility value from 1 through 512. Native calls execute sequentially.</param>
        /// <returns>A new set of named groups containing detached model entities. An existing empty group is included.</returns>
        /// <remarks>
        /// <para>Reads the family inventory and handles overlapping memberships in one guarded operation. The same entity object is shared across groups within the result. Member and plate incidence retain native node order. Coordinates use the current native length units. IDs absent from the analytical inventory are omitted.</para>
        /// <para>Runs to completion on the current Geometry adapter's owning COM thread and accepts up to 1,000,000 membership entries across the requested groups. Reacquire Geometry after refreshing the wrapper. External edits can occur between native reads.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">A group, binding or native output is invalid, or a checked native inventory changes.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native call fails. Its exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native signature is unavailable.</exception>
        /// <example><code>
        /// foreach (var group in wrapper.Geometry.GetEntityGroups&lt;StaadPro.Interop.Core.Entities.Node&gt;(nThreads: 1))
        ///     Console.WriteLine($"{group.GroupName} has {group.Entities.Count} nodes");
        /// </code></example>
        HashSet<EntityGroup<T>> GetEntityGroups<T>(int nThreads) where T : class, IEntity;

        /// <summary>Matches every group in the requested analytical family against supplied entities.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="allEntities">Up to 1,000,000 non-null entities from the same model, each with a positive ID.</param>
        /// <param name="nThreads">A compatibility value from 1 through 512. Native calls execute sequentially.</param>
        /// <returns>A new set of named groups. Each member set uses the supplied comparer and retains the matching caller-owned instances.</returns>
        /// <remarks>
        /// <para>Reads group names and membership without hydrating coordinates or incidence. IDs without a supplied match are omitted. A group with no matches is still included. Keep IDs unchanged while operating on the sets.</para>
        /// <para>Runs to completion on the current Geometry adapter's owning COM thread and accepts up to 1,000,000 membership entries across the requested groups. Reacquire Geometry after refreshing the wrapper. External edits can occur between native reads.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The supplied set is null.</exception>
        /// <exception cref="ArgumentException">The set exceeds the supported size or contains a null entity or nonpositive ID.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">A group, binding or native output is invalid, or a checked native inventory changes.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native call fails. Its exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native signature is unavailable.</exception>
        /// <example><code>
        /// var beams = wrapper.Geometry.GetAllEntities&lt;StaadPro.Interop.Core.Entities.Beam&gt;(nThreads: 1);
        /// foreach (var group in wrapper.Geometry.GetEntityGroups(beams, nThreads: 1))
        ///     Console.WriteLine(group.GroupName);
        /// </code></example>
        HashSet<EntityGroup<T>> GetEntityGroups<T>(HashSet<T> allEntities, int nThreads) where T : IEntity;

        /// <summary>Reads groups whose native names contain the supplied text and returns their analytical member IDs.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="groupNameContaining">The literal case-sensitive substring. An empty string matches every name in the family.</param>
        /// <param name="nThreads">A compatibility value from 1 through 512. Native calls execute sequentially.</param>
        /// <returns>A new set of editable group definitions with native names, entity family and matching analytical IDs.</returns>
        /// <remarks>
        /// <para>Uses ordinal matching against native group names. Reads memberships only for matching names and checks their IDs against the requested analytical inventory. An empty match result requires no membership or entity-inventory calls. The reader does not retrieve member coordinates.</para>
        /// <para>Runs to completion on the current Geometry adapter's owning COM thread and accepts up to 1,000,000 membership entries across the requested groups. Reacquire Geometry after refreshing the wrapper. External edits can occur between native reads.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The substring is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="NotSupportedException">The requested entity type is unsupported.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">A group, binding or native output is invalid, or a checked native inventory changes.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native call fails. Its exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native signature is unavailable.</exception>
        /// <example><code>
        /// foreach (var group in wrapper.Geometry.GetEntityGroups&lt;StaadPro.Interop.Core.Entities.Plate&gt;("DECK", nThreads: 1))
        ///     Console.WriteLine($"{group.GroupName} has {group.Entities.Count} plates");
        /// </code></example>
        HashSet<EntityGroup> GetEntityGroups<T>(string groupNameContaining, int nThreads) where T : class, IEntity;

        /// <summary>Reads and hydrates the groups whose native names start with the supplied prefix.</summary>
        /// <typeparam name="T">Exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="groupNameStartsWith">Case-sensitive prefix matched ordinally against the name reported by OpenSTAAD, including its leading underscore. An empty prefix matches the entire analytical family.</param>
        /// <param name="nThreads">Compatibility value from 1 through 512. COM calls execute sequentially.</param>
        /// <returns>A new set with one named group for each match. Empty groups are included and groups sharing a member share that detached entity instance.</returns>
        /// <remarks>
        /// <para>Filters names before obtaining membership or hydrating entities. Use GetEntityGroups with a substring to read matching groups as analytical IDs instead. This method reads coordinates and incidence as needed for the requested entity family.</para>
        /// <para>Runs on the wrapper's owning COM thread. Reacquire Geometry after refreshing the wrapper. External model edits can occur between reads.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">A required name or input collection is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="NotSupportedException">The entity type is unsupported.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper has been disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding, thread, or native inventory is invalid.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native route is unavailable.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native failure preserves the original exception and HRESULT.</exception>
        /// <example><code>
        /// var groups = wrapper.Geometry.GetEntityGroupsStartingWith&lt;StaadPro.Interop.Core.Entities.Node&gt;("_FRAME", nThreads: 1);
        /// Console.WriteLine(groups.Count);
        /// </code></example>
        HashSet<EntityGroup<T>> GetEntityGroupsStartingWith<T>(string groupNameStartsWith, int nThreads) where T : class, IEntity;

        /// <summary>Matches the members of a named group to a supplied entity set and returns a task.</summary>
        /// <typeparam name="T">Exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="groupName">Existing group name in the selected analytical family.</param>
        /// <param name="allEntities">Set of up to 1,000,000 non-null entities with positive IDs from the same model. Keep the IDs stable during the call.</param>
        /// <param name="nThreads">Compatibility value from 1 through 512. COM calls execute sequentially.</param>
        /// <returns>A settled task with a new set preserving the supplied comparer and the matching entity references. Validation and native errors fault the task.</returns>
        /// <remarks>
        /// <para>Use this overload when coordinates and incidence are already available. It matches by analytical ID and omits IDs absent from the supplied set. It neither reads model coordinates nor modifies supplied entities.</para>
        /// <para>The native work finishes on the wrapper's owning COM thread before the task is returned. Calling this method can block. Reacquire Geometry after refreshing the wrapper. External model edits can occur between reads.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">A required name or input collection is null. The task faults.</exception>
        /// <exception cref="ArgumentException">A name or input collection contains invalid data or exceeds the supported limits. The task faults.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range. The task faults.</exception>
        /// <exception cref="NotSupportedException">The entity type is unsupported. The task faults.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper has been disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding, thread, or native inventory is invalid. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native route is unavailable. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native failure preserves the original exception and HRESULT. The task faults.</exception>
        /// <example><code>
        /// var beams = new System.Collections.Generic.HashSet&lt;StaadPro.Interop.Core.Entities.Beam&gt;();
        /// var task = wrapper.Geometry.GetEntitiesInGroupAsync("_COLUMNS", beams, nThreads: 1);
        /// Console.WriteLine(task.GetAwaiter().GetResult().Count);
        /// </code></example>
        Task<HashSet<T>> GetEntitiesInGroupAsync<T>(string groupName, HashSet<T> allEntities, int nThreads) where T : IEntity;

        /// <summary>Reads and hydrates the members of one named analytical group and returns a task.</summary>
        /// <typeparam name="T">Exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="groupName">Existing group name in the selected analytical family.</param>
        /// <param name="nThreads">Compatibility value from 1 through 512. COM calls execute sequentially.</param>
        /// <returns>A settled task with a new set of detached entities in the group. Validation and native errors fault the task.</returns>
        /// <remarks>
        /// <para>Use this overload to hydrate coordinates and incidence from the model. Choose the supplied-set overload to retain existing references and skip hydration. IDs outside the analytical family inventory are omitted.</para>
        /// <para>The native work finishes on the wrapper's owning COM thread before the task is returned. Calling this method can block. Reacquire Geometry after refreshing the wrapper. External model edits can occur between reads.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">A required name or input collection is null. The task faults.</exception>
        /// <exception cref="ArgumentException">A name or input collection contains invalid data or exceeds the supported limits. The task faults.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range. The task faults.</exception>
        /// <exception cref="NotSupportedException">The entity type is unsupported. The task faults.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper has been disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding, thread, or native inventory is invalid. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native route is unavailable. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native failure preserves the original exception and HRESULT. The task faults.</exception>
        /// <example><code>
        /// var task = wrapper.Geometry.GetEntitiesInGroupAsync&lt;StaadPro.Interop.Core.Entities.Beam&gt;("_COLUMNS", nThreads: 1);
        /// Console.WriteLine(task.GetAwaiter().GetResult().Count);
        /// </code></example>
        Task<HashSet<T>> GetEntitiesInGroupAsync<T>(string groupName, int nThreads) where T : class, IEntity;

        /// <summary>Hydrates the union of the members of the named analytical groups and returns a task.</summary>
        /// <typeparam name="T">Exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="groupNames">Names to enumerate once. Each name must belong to the requested family. Repeated names and overlapping IDs are unified.</param>
        /// <param name="nThreads">Compatibility value from 1 through 512. COM calls execute sequentially.</param>
        /// <returns>A settled task with one detached entity per matched analytical ID. An empty request yields an empty set. Validation and native errors fault the task.</returns>
        /// <remarks>
        /// <para>Use this form when the result should contain a single set across several groups. Use GetEntityGroups to retain separate named memberships. The same synchronous implementation verifies membership and hydrates each matching ID once.</para>
        /// <para>The native work finishes on the wrapper's owning COM thread before the task is returned. Calling this method can block. Reacquire Geometry after refreshing the wrapper. External model edits can occur between reads.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">A required name or input collection is null. The task faults.</exception>
        /// <exception cref="ArgumentException">A name or input collection contains invalid data or exceeds the supported limits. The task faults.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range. The task faults.</exception>
        /// <exception cref="NotSupportedException">The entity type is unsupported. The task faults.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper has been disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding, thread, or native inventory is invalid. The task faults.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native route is unavailable. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native failure preserves the original exception and HRESULT. The task faults.</exception>
        /// <example><code>
        /// var task = wrapper.Geometry.GetEntitiesInGroupsAsync&lt;StaadPro.Interop.Core.Entities.Node&gt;(new[] { "_FRAME", "_BASE" }, nThreads: 1);
        /// Console.WriteLine(task.GetAwaiter().GetResult().Count);
        /// </code></example>
        Task<HashSet<T>> GetEntitiesInGroupsAsync<T>(IEnumerable<string> groupNames, int nThreads) where T : class, IEntity;

        /// <summary>Matches all groups in an analytical family against supplied entities and returns a task.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="allEntities">Up to 1,000,000 non-null entities with positive IDs from the same model and family.</param>
        /// <param name="nThreads">Compatibility value from 1 through 512. Native dispatch is sequential.</param>
        /// <returns>A settled task containing each native group with its matching supplied objects and original comparer. Empty groups are included.</returns>
        /// <remarks>
        /// <para>Reads group membership without using native coordinates or incidence. Members absent from the supplied set are omitted. Keep entity IDs stable during the call. The combined membership limit is 1,000,000 entries.</para>
        /// <para>Work finishes before the task is returned and can block the wrapper's owning COM thread. Validation and native failures fault the task. Reacquire Geometry after a wrapper refresh. External model edits can occur during the read.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The required input is null. The task faults.</exception>
        /// <exception cref="ArgumentException">The supplied set exceeds the limit or contains an invalid entity. The task faults.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range. The task faults.</exception>
        /// <exception cref="NotSupportedException">The entity type is unsupported. The task faults.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding, native inventory or calling thread is invalid. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. The task preserves its exception and HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native route is unavailable. The task faults.</exception>
        /// <example><code>
        /// var supplied = wrapper.Geometry.GetAllEntities&lt;StaadPro.Interop.Core.Entities.Node&gt;(nThreads: 1);
        /// var groups = wrapper.Geometry.GetEntityGroupsAsync(supplied, nThreads: 1).GetAwaiter().GetResult();
        /// Console.WriteLine(groups.Count);
        /// </code></example>
        Task<HashSet<EntityGroup<T>>> GetEntityGroupsAsync<T>(HashSet<T> allEntities, int nThreads) where T : IEntity;

        /// <summary>Hydrates every model group in an analytical family and returns a task.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="nThreads">Compatibility value from 1 through 512. Native dispatch is sequential.</param>
        /// <returns>A settled task containing separate named groups of detached model entities, including empty groups.</returns>
        /// <remarks>
        /// <para>Hydrates current analytical IDs once per entity. An entity appearing in multiple groups shares one detached object. Incidence remains in native order and coordinates use model length units. The combined membership limit is 1,000,000 entries.</para>
        /// <para>Work finishes before the task is returned and can block the wrapper's owning COM thread. Validation and native failures fault the task. Reacquire Geometry after a wrapper refresh. External model edits can occur during the read.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range. The task faults.</exception>
        /// <exception cref="NotSupportedException">The entity type is unsupported. The task faults.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding, native inventory or calling thread is invalid. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. The task preserves its exception and HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native route is unavailable. The task faults.</exception>
        /// <example><code>
        /// var groups = wrapper.Geometry.GetEntityGroupsAsync&lt;StaadPro.Interop.Core.Entities.Beam&gt;(nThreads: 1).GetAwaiter().GetResult();
        /// Console.WriteLine(groups.Count);
        /// </code></example>
        Task<HashSet<EntityGroup<T>>> GetEntityGroupsAsync<T>(int nThreads) where T : class, IEntity;

        /// <summary>Reads the analytical ID sets of groups matching a name substring and returns a task.</summary>
        /// <typeparam name="T">The exact <see cref="Node"/>, <see cref="Beam"/> or <see cref="Plate"/> type.</typeparam>
        /// <param name="groupNameContaining">The case-sensitive ordinal substring. An empty string matches all group names in the requested family.</param>
        /// <param name="nThreads">Compatibility value from 1 through 512. Native dispatch is sequential.</param>
        /// <returns>A settled task containing editable group definitions with native names, entity family and IDs present in the analytical inventory.</returns>
        /// <remarks>
        /// <para>Reads only groups selected by the name filter. The result contains IDs and does not require coordinate or incidence reads. The combined membership limit is 1,000,000 entries.</para>
        /// <para>Work finishes before the task is returned and can block the wrapper's owning COM thread. Validation and native failures fault the task. Reacquire Geometry after a wrapper refresh. External model edits can occur during the read.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">The required input is null. The task faults.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range. The task faults.</exception>
        /// <exception cref="NotSupportedException">The entity type is unsupported. The task faults.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed. The task faults.</exception>
        /// <exception cref="InvalidOperationException">The binding, native inventory or calling thread is invalid. The task faults.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. The task preserves its exception and HRESULT.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native route is unavailable. The task faults.</exception>
        /// <example><code>
        /// var groups = wrapper.Geometry.GetEntityGroupsAsync&lt;StaadPro.Interop.Core.Entities.Plate&gt;("DECK", nThreads: 1).GetAwaiter().GetResult();
        /// Console.WriteLine(groups.Count);
        /// </code></example>
        Task<HashSet<EntityGroup>> GetEntityGroupsAsync<T>(string groupNameContaining, int nThreads) where T : class, IEntity;

        /// <summary>Reads the distinct incident nodes of a named analytical plate group.</summary>
        /// <param name="platesGroupName">The name of an existing plate group. Comparison is case-insensitive and permits an optional leading underscore.</param>
        /// <param name="nThreads">Compatibility value from 1 through 512. Native dispatch is sequential.</param>
        /// <returns>A read-only sequence of detached nodes in first-seen plate and corner order. Empty groups produce an empty sequence.</returns>
        /// <remarks>Verifies the group family and each member plate's incidence. A zero fourth ID is omitted. Shared or repeated corner IDs are loaded once. Coordinates use native model length units. The query allows up to 1,000,000 unique nodes and completes on the current Geometry binding's owning COM thread. External model edits can occur between reads.</remarks>
        /// <exception cref="ArgumentNullException">The group name is null.</exception>
        /// <exception cref="ArgumentException">The group name is blank or contains whitespace or control characters.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The group, incidence, coordinates, binding or calling context is invalid, or the node limit is exceeded.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. Its exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native route is unavailable.</exception>
        /// <example><code>
        /// foreach (var node in wrapper.Geometry.GetUniqueNodesFromPlateGroup("_DECK", nThreads: 1))
        ///     Console.WriteLine($"{node.Id}: {node.X}, {node.Y}, {node.Z}");
        /// </code></example>
        IEnumerable<Node> GetUniqueNodesFromPlateGroup(string platesGroupName, int nThreads);

        /// <summary>Hydrates the analytical beam members outside the model's beam-member group inventory.</summary>
        /// <param name="nThreads">Compatibility value from 1 through 512. Native calls execute sequentially.</param>
        /// <returns>A read-only snapshot of detached beams with their incident nodes. Empty models or entirely grouped inventories produce an empty snapshot.</returns>
        /// <remarks>
        /// <para>Subtracts IDs in the single-family beam-member groups from the analytical inventory before reading incidence. Overlapping group definitions contribute one exclusion per ID. Mixed geometry and floor groups are outside this family check.</para>
        /// <para>Runs on the active Geometry adapter's owning COM thread. Incidence uses native corner or endpoint order and finite coordinates in model length units. Reacquire the adapter after a wrapper refresh. External edits can occur between native reads.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding, calling thread or qualified inventory is invalid, or an inventory changes during a checked read.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. Its exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native route is unavailable.</exception>
        /// <example><code>
        /// foreach (var beam in wrapper.Geometry.GetBeamsWithNoGroupAssignment(nThreads: 1))
        ///     Console.WriteLine(beam.Id);
        /// </code></example>
        IEnumerable<Beam> GetBeamsWithNoGroupAssignment(int nThreads);

        /// <summary>Hydrates the analytical plates outside the model's plate group inventory.</summary>
        /// <param name="nThreads">Compatibility value from 1 through 512. Native calls execute sequentially.</param>
        /// <returns>A read-only snapshot of detached plates with their incident nodes. Empty models or entirely grouped inventories produce an empty snapshot.</returns>
        /// <remarks>
        /// <para>Subtracts IDs in the single-family plate groups from the analytical inventory before reading incidence. Overlapping group definitions contribute one exclusion per ID. Mixed geometry and floor groups are outside this family check.</para>
        /// <para>Runs on the active Geometry adapter's owning COM thread. Incidence uses native corner or endpoint order and finite coordinates in model length units. Reacquire the adapter after a wrapper refresh. External edits can occur between native reads.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding, calling thread or qualified inventory is invalid, or an inventory changes during a checked read.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation fails. Its exception and HRESULT propagate.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native route is unavailable.</exception>
        /// <example><code>
        /// foreach (var plate in wrapper.Geometry.GetPlatesWithNoGroupAssignment(nThreads: 1))
        ///     Console.WriteLine(plate.Id);
        /// </code></example>
        IEnumerable<Plate> GetPlatesWithNoGroupAssignment(int nThreads);

        /// <summary>Clears the current node selection and verifies the reported selection count.</summary>
        /// <returns>The same active Geometry adapter so another operation can be chained.</returns>
        /// <remarks>Invokes the connected server's ClearNodeSelection through runtime dispatch and uses the node selection count to verify zero remaining items. This supports servers that return either no result or an integer. Runs on the owning COM thread. A failed verification can follow a selection change. Reacquire the adapter after a wrapper refresh.</remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling thread is invalid, runtime dispatch fails, or the follow-up count cannot verify that the selection is empty. Dispatch failures retain their original cause.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The follow-up selection count call failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The required count route is unavailable.</exception>
        /// <example><code>
        /// wrapper.Geometry.ClearNodeSelection();
        /// </code></example>
        IOSGeometry ClearNodeSelection();

        /// <summary>Clears the current analytical member selection and verifies the reported selection count.</summary>
        /// <returns>The same active Geometry adapter so another operation can be chained.</returns>
        /// <remarks>Invokes the connected server's ClearMemberSelection through runtime dispatch and uses the analytical member selection count to verify zero remaining items. This supports servers that return either no result or an integer. Runs on the owning COM thread. A failed verification can follow a selection change. Reacquire the adapter after a wrapper refresh.</remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or calling thread is invalid, runtime dispatch fails, or the follow-up count cannot verify that the selection is empty. Dispatch failures retain their original cause.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The follow-up selection count call failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The required count route is unavailable.</exception>
        /// <example><code>
        /// wrapper.Geometry.ClearMemberSelection();
        /// </code></example>
        IOSGeometry ClearMemberSelection();

        /// <summary>Clears the active model's plate selection and verifies the resulting count.</summary>
        /// <returns>The same Geometry adapter, so further operations can be chained.</returns>
        /// <remarks>Dispatches the native command once on the owning COM thread. Uses the plate selection count to verify that no items remain. The count must be an integer, and the runtime dispatch accepts both void and integer clear signatures. A failure during verification can occur after the selection changes. Reacquire the adapter after refreshing the wrapper.</remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or caller thread is invalid, the clear cannot be dispatched, or the follow-up count cannot verify an empty selection.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The native count query fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native count signature is unavailable.</exception>
        /// <example><code>
        /// wrapper.Geometry.ClearPlateSelection();
        /// </code></example>
        IOSGeometry ClearPlateSelection();

        /// <summary>Clears the active model's solid selection and verifies the resulting count.</summary>
        /// <returns>The same Geometry adapter, so further operations can be chained.</returns>
        /// <remarks>Dispatches the native command once on the owning COM thread. Uses the solid selection count to verify that no items remain. The count must be an integer, and the runtime dispatch accepts both void and integer clear signatures. A failure during verification can occur after the selection changes. Reacquire the adapter after refreshing the wrapper.</remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or caller thread is invalid, the clear cannot be dispatched, or the follow-up count cannot verify an empty selection.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The native count query fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native count signature is unavailable.</exception>
        /// <example><code>
        /// wrapper.Geometry.ClearSolidSelection();
        /// </code></example>
        IOSGeometry ClearSolidSelection();

        /// <summary>Clears the active model's physical member selection and verifies the resulting count.</summary>
        /// <returns>The same Geometry adapter, so further operations can be chained.</returns>
        /// <remarks>Dispatches the native command once on the owning COM thread. Uses the physical member selection count to verify that no items remain. The count must be an integer, and the runtime dispatch accepts both void and integer clear signatures. A failure during verification can occur after the selection changes. Reacquire the adapter after refreshing the wrapper.</remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or caller thread is invalid, the clear cannot be dispatched, or the follow-up count cannot verify an empty selection.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The native count query fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native count signature is unavailable.</exception>
        /// <example><code>
        /// wrapper.Geometry.ClearPhysicalMemberSelection();
        /// </code></example>
        IOSGeometry ClearPhysicalMemberSelection();

        /// <summary>Clears the active model's surface selection and verifies the resulting count.</summary>
        /// <returns>The same Geometry adapter, so further operations can be chained.</returns>
        /// <remarks>Dispatches the native command once on the owning COM thread. Uses the surface selection count to verify that no items remain. The count must be an integer, and the runtime dispatch accepts both void and integer clear signatures. A failure during verification can occur after the selection changes. Reacquire the adapter after refreshing the wrapper.</remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or caller thread is invalid, the clear cannot be dispatched, or the follow-up count cannot verify an empty selection.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The native count query fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native count signature is unavailable.</exception>
        /// <example><code>
        /// wrapper.Geometry.ClearSurfaceSelection();
        /// </code></example>
        IOSGeometry ClearSurfaceSelection();

        /// <summary>Checks whether any supported analytical or physical entity family has a selection.</summary>
        /// <returns>True as soon as one checked family reports a positive selected count. False when all six report zero.</returns>
        /// <remarks>Checks nodes, analytical members, plates, solids, surfaces and physical members, in that order, on the wrapper's owning COM thread. The query reads counts only. It does not change selection or load entities. External selection changes can occur between reads.</remarks>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, or OpenSTAAD returned an invalid count.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native count failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required count method is unavailable.</exception>
        /// <example><code>Console.WriteLine(wrapper.Geometry.AnyItemsSelected());</code></example>
        bool AnyItemsSelected();

        /// <summary>Selects the specified analytical nodes in the active model.</summary>
        /// <param name="nodeIds">A sequence of up to 1,000,000 positive analytical node IDs. The sequence is read once and repeated IDs are sent once.</param>
        /// <returns>True when OpenSTAAD acknowledges the request and its selection contains every requested ID. False when OpenSTAAD rejects the request. An empty sequence succeeds without dispatch.</returns>
        /// <remarks>Uses the native batch command on the wrapper's owning COM thread and does not clear selections as a separate operation. Other selected IDs may remain. A rejected command or read-back failure can follow a partial selection change. Reacquire Geometry after refreshing the wrapper.</remarks>
        /// <exception cref="ArgumentNullException">The sequence is null.</exception>
        /// <exception cref="ArgumentException">The sequence exceeds the supported size.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A node ID is nonpositive.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, a native result is malformed, or the selection is incomplete after an acknowledged command.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native command or read failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native method is unavailable.</exception>
        /// <example><code>Console.WriteLine(wrapper.Geometry.SelectMultipleNodes(new[] { 11, 12 }));</code></example>
        bool SelectMultipleNodes(IEnumerable<int> nodeIds);

        /// <summary>Selects the specified analytical members in the active model.</summary>
        /// <param name="beamIds">A sequence of up to 1,000,000 positive analytical beam IDs. The sequence is read once and repeated IDs are sent once.</param>
        /// <returns>True when OpenSTAAD acknowledges the request and its selection contains every requested ID. False when OpenSTAAD rejects the request. An empty sequence succeeds without dispatch.</returns>
        /// <remarks>Uses the native batch command on the wrapper's owning COM thread and does not clear selections as a separate operation. Other selected IDs may remain. A rejected command or read-back failure can follow a partial selection change. Reacquire Geometry after refreshing the wrapper.</remarks>
        /// <exception cref="ArgumentNullException">The sequence is null.</exception>
        /// <exception cref="ArgumentException">The sequence exceeds the supported size.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A beam ID is nonpositive.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, a native result is malformed, or the selection is incomplete after an acknowledged command.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native command or read failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native method is unavailable.</exception>
        /// <example><code>Console.WriteLine(wrapper.Geometry.SelectMultipleBeams(new[] { 11, 12 }));</code></example>
        bool SelectMultipleBeams(IEnumerable<int> beamIds);

        /// <summary>Selects the specified plate elements in the active model.</summary>
        /// <param name="plateIds">A sequence of up to 1,000,000 positive analytical plate IDs. The sequence is read once and repeated IDs are sent once.</param>
        /// <returns>True when OpenSTAAD acknowledges the request and its selection contains every requested ID. False when OpenSTAAD rejects the request. An empty sequence succeeds without dispatch.</returns>
        /// <remarks>Uses the native batch command on the wrapper's owning COM thread and does not clear selections as a separate operation. Other selected IDs may remain. A rejected command or read-back failure can follow a partial selection change. Reacquire Geometry after refreshing the wrapper.</remarks>
        /// <exception cref="ArgumentNullException">The sequence is null.</exception>
        /// <exception cref="ArgumentException">The sequence exceeds the supported size.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A plate ID is nonpositive.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, a native result is malformed, or the selection is incomplete after an acknowledged command.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native command or read failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native method is unavailable.</exception>
        /// <example><code>Console.WriteLine(wrapper.Geometry.SelectMultiplePlates(new[] { 11, 12 }));</code></example>
        bool SelectMultiplePlates(IEnumerable<int> plateIds);

        /// <summary>Selects the supplied solid IDs in the active model.</summary>
        /// <param name="solidIds">A sequence of up to 1,000,000 solid IDs with positive IDs. The sequence is read once and duplicate IDs are sent once.</param>
        /// <returns>The native status, 1 for accepted and verified or 0 for rejected. An empty request returns 1 without dispatch.</returns>
        /// <remarks>Requires an integral native status. After status 1, verifies that every requested ID occurs in the solid selection. Dispatches on the owning COM thread without issuing a separate clear. A failure can follow a partial selection change. Reacquire Geometry after refreshing the wrapper.</remarks>
        /// <exception cref="ArgumentNullException">The sequence is null.</exception>
        /// <exception cref="ArgumentException">The sequence exceeds the supported size.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A supplied ID is nonpositive.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, a native result is malformed, or the selected IDs cannot be verified.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native command or read fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native method is unavailable.</exception>
        /// <example><code>Console.WriteLine(wrapper.Geometry.SelectMultipleSolids(new[] { 17, 18 }));</code></example>
        int SelectMultipleSolids(IEnumerable<int> solidIds);

        /// <summary>Selects the supplied physical member IDs in the active model.</summary>
        /// <param name="memberIds">A sequence of up to 1,000,000 physical member IDs with positive IDs. The sequence is read once and duplicate IDs are sent once.</param>
        /// <returns>The same Geometry adapter after verification. An empty request returns the adapter without dispatch.</returns>
        /// <remarks>Uses the native physical-member array command and verifies all requested physical member IDs by reading back that selection. Dispatches on the owning COM thread without issuing a separate clear. A failure can follow a partial selection change. Reacquire Geometry after refreshing the wrapper.</remarks>
        /// <exception cref="ArgumentNullException">The sequence is null.</exception>
        /// <exception cref="ArgumentException">The sequence exceeds the supported size.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A supplied ID is nonpositive.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, a native result is malformed, or the selected IDs cannot be verified.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native command or read fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native method is unavailable.</exception>
        /// <example><code>wrapper.Geometry.SelectMultiplePhysicalMembers(new[] { 17, 18 });</code></example>
        IOSGeometry SelectMultiplePhysicalMembers(IEnumerable<int> memberIds);

        /// <summary>Selects the supplied node objects in the active model.</summary>
        /// <param name="nodes">A sequence of up to 1,000,000 node objects with positive IDs. The sequence is read once and duplicate IDs are sent once.</param>
        /// <returns>True when OpenSTAAD acknowledges the selection and every requested ID is present. False when OpenSTAAD rejects it. An empty request succeeds without dispatch.</returns>
        /// <remarks>Uses each node's ID and the same checked native command and read-back as the ID overload. Dispatches on the owning COM thread without issuing a separate clear. A failure can follow a partial selection change. Reacquire Geometry after refreshing the wrapper.</remarks>
        /// <exception cref="ArgumentNullException">The sequence is null.</exception>
        /// <exception cref="ArgumentException">The sequence exceeds the supported size or contains a null object.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A supplied ID is nonpositive.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, a native result is malformed, or the selected IDs cannot be verified.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native command or read fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native method is unavailable.</exception>
        /// <example><code>Console.WriteLine(wrapper.Geometry.SelectMultipleNodes(new[] { new StaadPro.Interop.Core.Entities.Node { Id = 17 } }));</code></example>
        bool SelectMultipleNodes(IEnumerable<Node> nodes);

        /// <summary>Selects the supplied analytical plate objects in the active model.</summary>
        /// <param name="plates">A sequence of up to 1,000,000 analytical plate objects with positive IDs. The sequence is read once and duplicate IDs are sent once.</param>
        /// <returns>True when OpenSTAAD acknowledges the selection and every requested ID is present. False when OpenSTAAD rejects it. An empty request succeeds without dispatch.</returns>
        /// <remarks>Uses each plate's ID and the same checked native command and read-back as the ID overload. Dispatches on the owning COM thread without issuing a separate clear. A failure can follow a partial selection change. Reacquire Geometry after refreshing the wrapper.</remarks>
        /// <exception cref="ArgumentNullException">The sequence is null.</exception>
        /// <exception cref="ArgumentException">The sequence exceeds the supported size or contains a null object.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A supplied ID is nonpositive.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, a native result is malformed, or the selected IDs cannot be verified.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native command or read fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native method is unavailable.</exception>
        /// <example><code>Console.WriteLine(wrapper.Geometry.SelectMultiplePlates(new[] { new StaadPro.Interop.Core.Entities.Plate { Id = 17 } }));</code></example>
        bool SelectMultiplePlates(IEnumerable<Plate> plates);

        /// <summary>Selects the supplied analytical beam objects in the active model.</summary>
        /// <param name="beams">A sequence of up to 1,000,000 analytical beam objects with positive IDs. The sequence is read once and duplicate IDs are sent once.</param>
        /// <returns>True when OpenSTAAD acknowledges the selection and every requested ID is present. False when OpenSTAAD rejects it. An empty request succeeds without dispatch.</returns>
        /// <remarks>Uses each beam's ID and the same checked native command and read-back as the ID overload. Dispatches on the owning COM thread without issuing a separate clear. A failure can follow a partial selection change. Reacquire Geometry after refreshing the wrapper.</remarks>
        /// <exception cref="ArgumentNullException">The sequence is null.</exception>
        /// <exception cref="ArgumentException">The sequence exceeds the supported size or contains a null object.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A supplied ID is nonpositive.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, a native result is malformed, or the selected IDs cannot be verified.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native command or read fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native method is unavailable.</exception>
        /// <example><code>Console.WriteLine(wrapper.Geometry.SelectMultipleBeams(new[] { new StaadPro.Interop.Core.Entities.Beam { Id = 17 } }));</code></example>
        bool SelectMultipleBeams(IEnumerable<Beam> beams);

        /// <summary>Selects the supplied physical members in the active analytical model.</summary>
        /// <param name="members">Up to 1,000,000 physical member objects with positive IDs from the active model. The sequence is read once and repeated IDs are sent once.</param>
        /// <returns>The current Geometry adapter after the requested selection is verified. An empty sequence returns the adapter without native dispatch.</returns>
        /// <remarks>Reads only each supplied member's ID. Dispatches on the wrapper's owning COM thread. Existing selections may remain. If dispatch or verification fails, some selection changes may already have occurred. Reacquire Geometry after refreshing the wrapper.</remarks>
        /// <exception cref="ArgumentNullException">The sequence is null.</exception>
        /// <exception cref="ArgumentException">The sequence contains a null member or exceeds the supported size.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A member ID is nonpositive.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, a native result is malformed, or the selected IDs cannot be verified.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native command or verification read fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native method is unavailable.</exception>
        /// <example><code>
        /// var members = new[] { new StaadPro.Interop.Core.Entities.Member(17, null, null) };
        /// wrapper.Geometry.SelectMultiplePhysicalMembers(members);
        /// </code></example>
        IOSGeometry SelectMultiplePhysicalMembers(IEnumerable<Member> members);

        /// <summary>Deletes all analytical members from the active model.</summary>
        /// <param name="nThreads">Compatibility value from 1 through 512. Deletion runs sequentially on the owning COM thread.</param>
        /// <returns>The current Geometry adapter after the native family count is verified as zero.</returns>
        /// <remarks>Targets the entire analytical member inventory, independently of the current selection. Captures the native IDs before deleting. OpenSTAAD delete commands return no status, so completion is verified with a count. An empty inventory dispatches no deletes. Partial changes can remain if a call fails. Review the edited model and save explicitly.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, the native inventory cannot be qualified, or entities remain after deletion.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native delete or verification read fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired binding lacks a required native method.</exception>
        /// <example><code>wrapper.Geometry.DeleteAllBeams(nThreads: 1);</code></example>
        IOSGeometry DeleteAllBeams(int nThreads);

        /// <summary>Deletes all plate elements from the active model.</summary>
        /// <param name="nThreads">Compatibility value from 1 through 512. Deletion runs sequentially on the owning COM thread.</param>
        /// <returns>The current Geometry adapter after the native family count is verified as zero.</returns>
        /// <remarks>Targets the entire plate inventory, independently of the current selection. Captures the native IDs before deleting. OpenSTAAD delete commands return no status, so completion is verified with a count. An empty inventory dispatches no deletes. Partial changes can remain if a call fails. Review the edited model and save explicitly.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, the native inventory cannot be qualified, or entities remain after deletion.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native delete or verification read fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired binding lacks a required native method.</exception>
        /// <example><code>wrapper.Geometry.DeleteAllPlates(nThreads: 1);</code></example>
        IOSGeometry DeleteAllPlates(int nThreads);

        /// <summary>Deletes all solid elements from the active model.</summary>
        /// <param name="nThreads">Compatibility value from 1 through 512. Deletion runs sequentially on the owning COM thread.</param>
        /// <returns>The current Geometry adapter after the native family count is verified as zero.</returns>
        /// <remarks>Targets the entire solid inventory, independently of the current selection. Captures the native IDs before deleting. OpenSTAAD delete commands return no status, so completion is verified with a count. An empty inventory dispatches no deletes. Partial changes can remain if a call fails. Review the edited model and save explicitly.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, the native inventory cannot be qualified, or entities remain after deletion.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native delete or verification read fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired binding lacks a required native method.</exception>
        /// <example><code>wrapper.Geometry.DeleteAllSolids(nThreads: 1);</code></example>
        IOSGeometry DeleteAllSolids(int nThreads);

        /// <summary>Deletes all analytical nodes from the active model.</summary>
        /// <param name="nThreads">Compatibility value from 1 through 512. Deletion runs sequentially on the owning COM thread.</param>
        /// <returns>The current Geometry adapter after the native family count is verified as zero.</returns>
        /// <remarks>Targets the entire node inventory, independently of the current selection. Captures the native IDs before deleting. OpenSTAAD delete commands return no status, so completion is verified with a count. An empty inventory dispatches no deletes. Partial changes can remain if a call fails. Remove dependent analytical elements before deleting their nodes. OpenSTAAD controls the effects on connected entities. Review the edited model and save explicitly.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, the native inventory cannot be qualified, or entities remain after deletion.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native delete or verification read fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired binding lacks a required native method.</exception>
        /// <example><code>wrapper.Geometry.DeleteAllNodes(nThreads: 1);</code></example>
        IOSGeometry DeleteAllNodes(int nThreads);

        /// <summary>Deletes the active model's solids, plates, analytical members and nodes in dependency order.</summary>
        /// <param name="nThreads">Compatibility value from 1 through 512. All native calls run sequentially on the owning COM thread.</param>
        /// <returns>The current Geometry adapter after all four native counts are verified as zero.</returns>
        /// <remarks>Removes solids, plate elements and analytical members before their nodes. Each stage captures its IDs and verifies completion before the next stage. The method checks all four counts again before returning. This operation can leave partial model changes if a stage fails. Inspect the model before saving explicitly.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The thread count is outside the supported range.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding or thread is invalid, a native inventory is malformed, or geometry remains.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native delete or count request fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The acquired binding lacks a required native method.</exception>
        /// <example><code>wrapper.Geometry.DeleteExistingGeometry();</code></example>
        IOSGeometry DeleteExistingGeometry(int nThreads = 1);
    }
}
