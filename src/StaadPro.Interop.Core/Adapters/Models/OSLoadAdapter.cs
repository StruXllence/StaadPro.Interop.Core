using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Services.Load;
using StaadPro.Interop.Core.Services.Interop;
using System;
using System.Collections.Generic;
using System.Linq;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models.Root;
using StaadPro.Interop.Core.Models.Loads.Seismic;
using StaadPro.Interop.Core.Models.Loads.Wind;
using StaadPro.Interop.Core.Services.Output;
using StaadPro.Interop.Core.Adapters.Interfaces;
using StaadPro.Interop.Core.Models;
namespace StaadPro.Interop.Core.Adapters.Models
{
    /// <summary>Provides guarded load-case metadata and activation, load queries and assignments, and prescribed support displacement.</summary>
    public sealed class OSLoadAdapter : OSBaseAdapter, IOSLoad
    {
        /// <summary>Captures the native Load object from the supplied wrapper.</summary>
        /// <param name="wrapper">The wrapper exposing the required native binding.</param>
        /// <exception cref="ArgumentNullException">The wrapper is null.</exception>
        /// <exception cref="ArgumentException">The native Load binding is unavailable.</exception>
        public OSLoadAdapter(OpenStaadWrapper wrapper) : base(wrapper)
        {
            ComObject = (object)wrapper.RawLoad ?? throw new ArgumentException("The Load binding is unavailable.", nameof(wrapper));
        }
        /// <summary>Gets the native object captured when this adapter was constructed.</summary>
        public dynamic ComObject { get; }

        /// <summary>Adds a prescribed global translation at an enforced support in an existing primary load case.</summary>
        /// <param name="node">Positive analytical node number with an Enforced or Enforced But support.</param>
        /// <param name="primaryLoadCase">Positive number of an existing primary case to activate for the load item.</param>
        /// <param name="axis">Global X, Y or Z translation that is enforced at the support.</param>
        /// <param name="displacement">Finite signed translation in the current model's input length units. Zero is allowed.</param>
        /// <remarks>
        /// Use this method when the imposed support movement belongs to an existing primary load case.
        /// Verifies the support type and the selected axis for Enforced But, then checks the primary load-case inventory.
        /// Activates the requested case and checks its active number before and after adding the displacement.
        /// The requested case remains active after an accepted activation. Call on the wrapper's owning COM thread and reacquire Load after refresh.
        /// Save and analyze explicitly. An error after dispatch can leave a load item in the model. Inspect the active model before retrying.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">An ID is nonpositive, the global axis is undefined, or the displacement is nonfinite.</exception>
        /// <exception cref="InvalidOperationException">The binding, support, selected degree or primary case cannot be qualified, activation failed, or OpenSTAAD did not confirm the write and active case.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native operation failed.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A required native operation is unavailable.</exception>
        /// <example><code>
        /// wrapper.Load.AddDisplacementToEnforcedSupport(node: 11, primaryLoadCase: 17,
        ///     axis: StaadPro.Interop.Core.Enums.GlobalAxis.X, displacement: -0.002);
        /// </code></example>
        public void AddDisplacementToEnforcedSupport(int node, int primaryLoadCase, GlobalAxis axis, double displacement)
        {
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                EnforcedSupportDisplacement.Add((object)wrapper.RawLoad, (object)wrapper.RawSupport, node, primaryLoadCase, axis, displacement);
                return true;
            });
        }

        /// <summary>Activates an existing primary or reference load case in the current STAAD model.</summary>
        /// <param name="lc">Load case with a positive ID and a primary or reference classification. The adapter uses the ID and case family.</param>
        /// <returns>The current <see cref="IOSLoad"/> adapter for fluent calls.</returns>
        /// <remarks>
        /// Checks membership in the requested family, dispatches the matching native activation and verifies the
        /// reported active number. Primary activation uses a Boolean acknowledgement. Reference activation must
        /// return the requested ID. The family-specific call sets the family. The read-back confirms the number.
        /// Use the owning COM thread and reacquire Load after refreshing the wrapper. Activation changes
        /// shared session state, including when a later verification fails. Coordinate with other callers and the STAAD UI.
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="lc"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The case ID is nonpositive.</exception>
        /// <exception cref="NotSupportedException">The supplied case family is neither primary nor reference.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding, thread, case inventory, acknowledgement or active number cannot be qualified.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native call fails with its original exception.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native Load binding lacks a required method.</exception>
        /// <example><code>
        /// var lc = wrapper.Load.GetPrimaryLoadCaseFromId(7);
        /// wrapper.Load.SetLoadCaseActive(lc);
        /// </code></example>
        public IOSLoad SetLoadCaseActive(ILoadCase lc)
        {
            return Wrapper.UseLoadBinding<IOSLoad>(this, wrapper =>
            {
                LoadCaseActivation.Activate((object)wrapper.RawLoad, lc);
                return this;
            });
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='CreateNewLoadCase']/*" />
        public IOSLoad CreateNewLoadCase(ILoadCase lc) =>
            Wrapper.UseLoadBinding<IOSLoad>(this, wrapper =>
            {
                LoadCaseCreation.Create((object)wrapper.RawLoad, lc);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='CreatePrimaryLoadCases']/*" />
        public IOSLoad CreatePrimaryLoadCases(HashSet<ILoadCase> primaryLoads) =>
            Wrapper.UseLoadBinding<IOSLoad>(this, wrapper =>
            {
                LoadCaseCreation.CreatePrimaryBatch((object)wrapper.RawLoad, primaryLoads);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='CreateReferenceLoadCases']/*" />
        public IOSLoad CreateReferenceLoadCases(HashSet<ILoadCase> referenceLoads) =>
            Wrapper.UseLoadBinding<IOSLoad>(this, wrapper =>
            {
                LoadCaseCreation.CreateReferenceBatch((object)wrapper.RawLoad, referenceLoads);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='CreateLoadCombinations']/*" />
        public IOSLoad CreateLoadCombinations(IEnumerable<EditorLoadCombination> loadCombinations) =>
            Wrapper.UseLoadBinding<IOSLoad>(this, wrapper =>
            {
                LoadCombinationCreation.Create((object)wrapper.RawLoad, loadCombinations);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='CreateNewPrimaryLoadById']/*" />
        public int CreateNewPrimaryLoad(int lcId, string lcTitle, LoadType loadType) =>
            Wrapper.UseLoadBinding(this, wrapper =>
                LoadCaseCreation.Create((object)wrapper.RawLoad, lcId, lcTitle, loadType, LoadCaseType.PrimaryLoad));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='CreateNewPrimaryLoadAutomatic']/*" />
        public int CreateNewPrimaryLoad(string lcTitle, LoadType loadType) =>
            Wrapper.UseLoadBinding(this, wrapper =>
                LoadCaseCreation.CreatePrimary((object)wrapper.RawLoad, lcTitle, loadType));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='CreateNewPrimaryLoadFromCase']/*" />
        public int CreateNewPrimaryLoadEx(LoadCase lc)
        {
            ArgumentNullException.ThrowIfNull(lc);
            return CreateNewPrimaryLoad(lc.Title, lc.Type);
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='CreateNewPrimaryLoadByCaseId']/*" />
        public int CreateNewPrimaryLoadEx2(LoadCase lc)
        {
            ArgumentNullException.ThrowIfNull(lc);
            return CreateNewPrimaryLoad(lc.Id, lc.Title, lc.Type);
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='CreateNewReferenceLoadById']/*" />
        public int CreateNewReferenceLoad(int lcId, string lcTitle, LoadType loadType) =>
            Wrapper.UseLoadBinding(this, wrapper =>
                LoadCaseCreation.Create((object)wrapper.RawLoad, lcId, lcTitle, loadType, LoadCaseType.ReferenceLoad));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='CreateNewReferenceLoadFromCase']/*" />
        public int CreateNewReferenceLoad(LoadCase lc)
        {
            ArgumentNullException.ThrowIfNull(lc);
            return CreateNewReferenceLoad(lc.Id, lc.Title, lc.Type);
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ClearPrimaryLoadCasesPrimaryOnly']/*" />
        public bool ClearPrimaryLoadCases(IEnumerable<int> lcIds) =>
            ClearPrimaryLoadCases(lcIds, isReferenceLoad: false);

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ClearPrimaryLoadCasesFromCases']/*" />
        public bool ClearPrimaryLoadCases(IEnumerable<ILoadCase> loadCases) =>
            ClearPrimaryLoadCases(LoadCaseClearing.SelectIds(loadCases, LoadCaseType.PrimaryLoad, nameof(loadCases)));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ClearPrimaryLoadCaseFromCase']/*" />
        public bool ClearPrimaryLoadCase(ILoadCase loadCase)
        {
            ArgumentNullException.ThrowIfNull(loadCase);
            return ClearPrimaryLoadCases(LoadCaseClearing.SelectIds([loadCase], LoadCaseType.PrimaryLoad, nameof(loadCase)));
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ClearPrimaryLoadCaseByFamily']/*" />
        public bool ClearPrimaryLoadCase(ILoadCase loadCase, bool isReferenceLoad)
        {
            ArgumentNullException.ThrowIfNull(loadCase);
            LoadCaseType family = isReferenceLoad ? LoadCaseType.ReferenceLoad : LoadCaseType.PrimaryLoad;
            return ClearPrimaryLoadCases(LoadCaseClearing.SelectIds([loadCase], family, nameof(loadCase)), isReferenceLoad);
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ClearPrimaryLoadCasesById']/*" />
        public bool ClearPrimaryLoadCases(IEnumerable<int> lcIds, bool isReferenceLoad) =>
            Wrapper.UseLoadBinding(this, wrapper =>
                LoadCaseClearing.Clear((object)wrapper.RawLoad, lcIds, isReferenceLoad));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ClearPrimaryLoadCasesByRecordFamily']/*[not(self::param[@name='lcs'])]" />
        public bool ClearPrimaryLoadCases(IEnumerable<ILoadCase> loadCases, bool isReferenceLoad)
        {
            LoadCaseType family = isReferenceLoad ? LoadCaseType.ReferenceLoad : LoadCaseType.PrimaryLoad;
            return ClearPrimaryLoadCases(LoadCaseClearing.SelectIds(loadCases, family, nameof(loadCases)), isReferenceLoad);
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ClearReferenceLoadCasesById']/*" />
        public bool ClearReferenceLoadCases(IEnumerable<int> lcIds) =>
            Wrapper.UseLoadBinding(this, wrapper =>
                LoadCaseClearing.ClearReference((object)wrapper.RawLoad, lcIds));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ClearReferenceLoadCasesFromCases']/*" />
        public bool ClearReferenceLoadCases(IEnumerable<ILoadCase> loadCases) =>
            ClearReferenceLoadCases(LoadCaseClearing.SelectIds(loadCases, LoadCaseType.ReferenceLoad, nameof(loadCases)));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ClearReferenceLoadCaseFromCase']/*" />
        public bool ClearReferenceLoadCase(ILoadCase loadCase)
        {
            ArgumentNullException.ThrowIfNull(loadCase);
            return ClearReferenceLoadCases(LoadCaseClearing.SelectIds([loadCase], LoadCaseType.ReferenceLoad, nameof(loadCase)));
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='CreateLoadList']/*" />
        public dynamic CreateLoadList(LoadListType loadListType, IEnumerable<int> loadCaseIds) =>
            Wrapper.UseLoadBinding(this, wrapper =>
                LoadListCreation.Create((object)wrapper.RawLoad, loadListType, loadCaseIds));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSelfweightInXYZTo']/*" />
        public IOSLoad AddSelfweightInXYZTo(int loadCaseId, LoadCaseType lcType, IEnumerable<int> entities,
            SelfWeightDirection loadDirection = SelfWeightDirection.GlobalY, double factor = -1) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                SelfWeightAssignment.Add((object)wrapper.RawLoad, loadCaseId, lcType, entities, loadDirection, factor);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSelfweightInXYZToThreadCount']/*" />
        public IOSLoad AddSelfweightInXYZTo(int loadCaseId, IEnumerable<int> entities, int nThreads,
            SelfWeightDirection loadDirection = SelfWeightDirection.GlobalY, double factor = -1) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nThreads);
                if (entities is not null)
                    SelfWeightAssignment.Add((object)wrapper.RawLoad, loadCaseId, LoadCaseType.PrimaryLoad, entities, loadDirection, factor);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddAxialThermalGradientToPrimary']/*" />
        public IOSLoad AddAxialThermalGradientTo(int loadCaseId, IEnumerable<int> entities, double axialThermalGradient) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                AxialTemperatureAssignment.Add((object)wrapper.RawLoad, loadCaseId, LoadCaseType.PrimaryLoad, entities, axialThermalGradient);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddAxialThermalGradientToCase']/*" />
        public IOSLoad AddAxialThermalGradientTo(ILoadCase loadCase, IEnumerable<int> entities, double axialThermalGradient) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                var (id, family) = LoadCaseActivation.Capture(loadCase, nameof(loadCase));
                AxialTemperatureAssignment.Add((object)wrapper.RawLoad, id, family, entities, axialThermalGradient);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddAxialThermalGradientToThreadCount']/*" />
        public IOSLoad AddAxialThermalGradientTo(int loadCaseId, IEnumerable<int> entities, double axialThermalGradient, int nThreads)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nThreads);
            return AddAxialThermalGradientTo(loadCaseId, entities, axialThermalGradient);
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSupportSettlementByNodeId']/*" />
        public IOSLoad AddSupportSettlement(ILoadCase lc, int nodeId, SettlementDirection direction, double mmSettlement) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                SupportSettlementAssignment.Add((object)wrapper.RawLoad, lc, nodeId, direction, mmSettlement, nameof(nodeId));
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSupportSettlementByNode']/*" />
        public IOSLoad AddSupportSettlement(ILoadCase lc, Node node, SettlementDirection direction, double mmSettlement) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentNullException.ThrowIfNull(node);
                SupportSettlementAssignment.Add((object)wrapper.RawLoad, lc, node.Id, direction, mmSettlement, nameof(node));
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSupportSettlementByNodeIds']/*" />
        public IOSLoad AddSupportSettlement(ILoadCase lc, IEnumerable<int> nodeIds, SettlementDirection direction, double mmSettlement) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                SupportSettlementAssignment.Add((object)wrapper.RawLoad, lc, nodeIds, direction, mmSettlement, nameof(nodeIds));
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSupportSettlementByNodes']/*" />
        public IOSLoad AddSupportSettlement(ILoadCase lc, IEnumerable<Node> nodes, SettlementDirection direction, double mmSettlement) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentNullException.ThrowIfNull(nodes);
                var nodeIds = nodes.Select(node => node?.Id ??
                    throw new ArgumentException("The selection contains a null node.", nameof(nodes)));
                SupportSettlementAssignment.Add((object)wrapper.RawLoad, lc, nodeIds, direction, mmSettlement, nameof(nodes));
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddWindDefinition']/*" />
        public int AddWindDefinition(int windDefinitionId, string definitionName) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(windDefinitionId);
                ArgumentNullException.ThrowIfNull(definitionName);
                if (string.IsNullOrWhiteSpace(definitionName) || definitionName.Contains('\0'))
                    throw new ArgumentException("A wind definition requires nonblank text without a NUL character.", nameof(definitionName));

                object status = wrapper.RawLoad.AddWindDefinition(windDefinitionId, definitionName);
                return NativeValues.ReadInt32(status, "AddWindDefinition status");
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddWindExposureByNodeIds']/*" />
        public int AddWindExposure(int typeNo, double exposureFactor, IEnumerable<int> nodeIds) =>
            Wrapper.UseLoadBinding(this, wrapper =>
                WindExposureAssignment.Add((object)wrapper.RawLoad, typeNo, exposureFactor, nodeIds, nameof(nodeIds)));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddWindExposureByNodes']/*" />
        public int AddWindExposure(int typeNo, double exposureFactor, IEnumerable<Node> nodes) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentNullException.ThrowIfNull(nodes);
                var nodeIds = nodes.Select(node => node?.Id ??
                    throw new ArgumentException("The selection contains a null node.", nameof(nodes)));
                return WindExposureAssignment.Add((object)wrapper.RawLoad, typeNo, exposureFactor, nodeIds, nameof(nodes));
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddWindExposureByNodeId']/*" />
        public int AddWindExposure(int typeNo, double exposureFactor, int nodeId) =>
            Wrapper.UseLoadBinding(this, wrapper =>
                WindExposureAssignment.Add((object)wrapper.RawLoad, typeNo, exposureFactor, [nodeId], nameof(nodeId)));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddWindIntensityAtHeight']/*" />
        public int AddWindIntensity(int typeNo, double intensity, double height) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(typeNo);
                if (!double.IsFinite(intensity))
                    throw new ArgumentOutOfRangeException(nameof(intensity), "The wind pressure intensity must be finite.");
                if (!double.IsFinite(height) || height < 0)
                    throw new ArgumentOutOfRangeException(nameof(height), "The height must be finite and nonnegative.");

                object status = wrapper.RawLoad.AddWindIntensity(typeNo, intensity, height);
                return NativeValues.ReadInt32(status, "AddWindIntensity status");
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddWindIntensityAtHeights']/*" />
        public int AddWindIntensity(int typeNo, IEnumerable<double> intensities, IEnumerable<double> heights) =>
            Wrapper.UseLoadBinding(this, wrapper =>
                WindIntensityAssignment.Add((object)wrapper.RawLoad, typeNo, intensities, heights));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddWindIntensityPairs']/*" />
        public int AddWindIntensity(int typeNo, IEnumerable<WindIntensityPair> pairs) =>
            Wrapper.UseLoadBinding(this, wrapper =>
                WindIntensityAssignment.Add((object)wrapper.RawLoad, typeNo, pairs));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='DeleteWindDefinition']/*" />
        public int DeleteWindDefinition(int typeNo = 0) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentOutOfRangeException.ThrowIfNegative(typeNo);

                object status = wrapper.RawLoad.DeleteWindDefinition(typeNo);
                return status switch
                {
                    true => 0,
                    false => throw new InvalidOperationException("OpenSTAAD reported that wind definition deletion failed."),
                    _ => NativeValues.ReadInt32(status, "DeleteWindDefinition status")
                };
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='DeleteAllWindDefinitions']/*" />
        public int DeleteAllWindDefinitions() => DeleteWindDefinition(0);

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddWindDefinitionASCE7Parameters']/*" />
        public int AddWindDefinitionASCE7Parameters(ASCE7WindDefinitionParameters parameters) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentNullException.ThrowIfNull(parameters);
                parameters.Validate();
                var structure = WindStructure.ForDefinition(parameters);
                object status = wrapper.RawLoad.AddWindDefinitionASCE7Parameters(
                    parameters.TypeNumber, (int)parameters.Publication, parameters.WindSpeed, parameters.HeightAboveSeaLevel,
                    (int)parameters.BuildingClassification, structure.TypeCode, (int)parameters.ExposureCategory,
                    parameters.ConsiderEscarpment ? 1 : 0, (int)parameters.WallType, parameters.IsFlexible ? 1 : 0,
                    parameters.EscarpmentData.ToDoubleArray(), structure.Values, parameters.Units.ToIntArray(),
                    parameters.Factors.ToUserInputFlagsArray(), parameters.Factors.ToFactorValuesArray());
                return status switch
                {
                    true => 0,
                    false => throw new InvalidOperationException("OpenSTAAD rejected the ASCE 7 wind definition."),
                    _ => NativeValues.ReadInt32(status, "AddWindDefinitionASCE7Parameters status")
                };
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ComputeWallWindPressureProfile']/*" />
        public int ComputeWallWindPressureProfile(WallWindPressureProfileParameters parameters) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentNullException.ThrowIfNull(parameters);
                parameters.Validate();
                var structure = WindStructure.ForProfile(parameters.StructureData);
                object count = wrapper.RawLoad.ComputeWallWindPressureProfile(
                    (int)parameters.LoadingCode, parameters.WindSpeed, (int)parameters.BuildingClassification,
                    structure.TypeCode, (int)parameters.ExposureCategory, parameters.ConsiderEscarpment ? 1 : 0,
                    parameters.Units.ToIntArray(), parameters.EscarpmentData.ToDoubleArray(), structure.Values,
                    (int)parameters.WallType);
                return NativeValues.ReadInt32(count, "ComputeWallWindPressureProfile point count");
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ComputeWallWindPressureProfileASCE72016']/*" />
        public int ComputeWallWindPressureProfileASCE72016(ASCE72016WallWindPressureProfileParameters parameters) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentNullException.ThrowIfNull(parameters);
                parameters.Validate();
                var structure = WindStructure.ForProfile(parameters.StructureData);
                object count = wrapper.RawLoad.ComputeWallWindPressureProfileASCE72016(
                    parameters.WindSpeed, parameters.HeightAboveSeaLevel, (int)parameters.BuildingClassification,
                    structure.TypeCode, (int)parameters.ExposureCategory, parameters.ConsiderEscarpment ? 1 : 0,
                    parameters.Units.ToIntArray(), parameters.EscarpmentData.ToDoubleArray(), structure.Values,
                    (int)parameters.WallType);
                return NativeValues.ReadInt32(count, "ComputeWallWindPressureProfileASCE72016 point count");
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSeismicDefinition']/*" />
        public bool AddSeismicDefinition(SeismicCode code, bool considerAccidentalTorsion = false) =>
            AddSeismicDefinition((int)code, considerAccidentalTorsion ? 1 : 0);

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSeismicDefinitionByCode']/*" />
        public bool AddSeismicDefinition(int code, int accidentalTorsion = 0) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                if (!Enum.IsDefined((SeismicCode)code))
                    throw new ArgumentOutOfRangeException(nameof(code), "Supply a defined seismic definition code.");
                if (accidentalTorsion is not (0 or 1))
                    throw new ArgumentOutOfRangeException(nameof(accidentalTorsion), "Supply zero or one.");

                if (code == (int)SeismicCode.NRC2020 &&
                    wrapper.StaadVersion is not ({ Major: 25, Update: 0, Revision: 1, Build: 424 } or
                                                { Major: 26, Update: 0, Revision: 0, Build: 340 }))
                    throw new NotSupportedException("NRC 2020 requires the reviewed STAAD.Pro 25.00.01.424 or 26.00.00.340 definition contract.");

                object status = wrapper.RawLoad.AddSeismicDefinition(code, accidentalTorsion);
                if (status is bool success)
                    return success;

                return NativeValues.ReadInt32(status, "AddSeismicDefinition status") switch
                {
                    0 => false,
                    1 or -1 => true,
                    _ => throw new InvalidOperationException("OpenSTAAD returned an invalid seismic definition acknowledgement.")
                };
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ModifySeismicDefinitionParam']/*" />
        public int ModifySeismicDefinitionParam(string parameterName, double value) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ValidateSeismicParameter(parameterName, value);
                return WriteSeismicParameter((object)wrapper.RawLoad, parameterName, value);
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ModifySeismicDefinitionParams']/*" />
        public int ModifySeismicDefinitionParams(IDictionary<string, double> parameters) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentNullException.ThrowIfNull(parameters);

                var updates = new List<KeyValuePair<string, double>>(parameters.Count);
                foreach (var parameter in parameters)
                {
                    ValidateSeismicParameter(parameter.Key, parameter.Value, nameof(parameters));
                    updates.Add(parameter);
                }

                object load = wrapper.RawLoad;
                foreach (var parameter in updates)
                {
                    int status = WriteSeismicParameter(load, parameter.Key, parameter.Value);
                    if (status != 0)
                        return status;
                }

                return 0;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ModifySeismicDefinitionParamsIS1893_2016']/*" />
        public int ModifySeismicDefinitionParams(IS1893_2016SeismicParameters parameters)
        {
            ArgumentNullException.ThrowIfNull(parameters);
            return ModifySeismicDefinitionParams(parameters.ToParameterDictionary());
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ModifySeismicDefinitionParamsIS1893_2002']/*" />
        public int ModifySeismicDefinitionParams(IS1893_2002SeismicParameters parameters)
        {
            ArgumentNullException.ThrowIfNull(parameters);
            return ModifySeismicDefinitionParams(parameters.ToParameterDictionary());
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='ModifySeismicDefinitionParamsIBC']/*" />
        public int ModifySeismicDefinitionParams(IBCSeismicParameters parameters)
        {
            ArgumentNullException.ThrowIfNull(parameters);
            return ModifySeismicDefinitionParams(parameters.ToParameterDictionary());
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSeismicDefSelfWeight']/*" />
        public bool AddSeismicDefSelfWeight(double weightFactor = 1.0) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                if (!double.IsFinite(weightFactor))
                    throw new ArgumentOutOfRangeException(nameof(weightFactor), "Supply a finite self-weight factor.");

                object acknowledgement = wrapper.RawLoad.AddSeismicDefSelfWeight(weightFactor);
                if (acknowledgement is bool accepted)
                    return accepted;

                return NativeValues.ReadInt32(acknowledgement, "AddSeismicDefSelfWeight acknowledgement") switch
                {
                    0 => false,
                    1 or -1 => true,
                    _ => throw new InvalidOperationException("OpenSTAAD returned an invalid seismic self-weight acknowledgement.")
                };
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSeismicDefJointWeightByNodeIds']/*" />
        public int AddSeismicDefJointWeight(double weight, IEnumerable<int> nodeIds) =>
            Wrapper.UseLoadBinding(this, wrapper => WriteSeismicJointWeight(
                (object)wrapper.RawLoad, weight, nodeIds, nameof(nodeIds)));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSeismicDefJointWeightByNodes']/*" />
        public int AddSeismicDefJointWeight(double weight, IEnumerable<Node> nodes) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentNullException.ThrowIfNull(nodes);
                var nodeIds = nodes.Select(node => node?.Id ??
                    throw new ArgumentException("The selection contains a null node.", nameof(nodes)));
                return WriteSeismicJointWeight((object)wrapper.RawLoad, weight, nodeIds, nameof(nodes));
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSeismicDefJointWeightByNodeId']/*" />
        public int AddSeismicDefJointWeight(double weight, int nodeId) =>
            Wrapper.UseLoadBinding(this, wrapper => WriteSeismicJointWeight(
                (object)wrapper.RawLoad, weight, [nodeId], nameof(nodeId)));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSeismicDefMemberWeightByMemberIds']/*" />
        public bool AddSeismicDefMemberWeight(int seismicCode, SeismicMemberLoadType loadType, double weight, double startDistance, double endDistance, IEnumerable<int> memberIds) =>
            Wrapper.UseLoadBinding(this, wrapper => WriteSeismicMemberWeight((object)wrapper.RawLoad,
                seismicCode, loadType, weight, startDistance, endDistance, memberIds, nameof(memberIds)));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSeismicDefMemberWeightByBeams']/*" />
        public bool AddSeismicDefMemberWeight(int seismicCode, SeismicMemberLoadType loadType, double weight, double startDistance, double endDistance, IEnumerable<Beam> members) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentNullException.ThrowIfNull(members);
                var memberIds = members.Select(member => member?.Id ??
                    throw new ArgumentException("The selection contains a null beam.", nameof(members)));
                return WriteSeismicMemberWeight((object)wrapper.RawLoad, seismicCode, loadType,
                    weight, startDistance, endDistance, memberIds, nameof(members));
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSeismicDefMemberUniformWeight']/*" />
        public bool AddSeismicDefMemberUniformWeight(double weight, IEnumerable<int> memberIds, double startDistance = 0, double endDistance = 0, int seismicCode = 0) =>
            AddSeismicDefMemberWeight(seismicCode, SeismicMemberLoadType.Uniform, weight, startDistance, endDistance, memberIds);

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSeismicDefMemberConcentratedWeight']/*" />
        public bool AddSeismicDefMemberConcentratedWeight(double weight, double distance, IEnumerable<int> memberIds, int seismicCode = 0) =>
            Wrapper.UseLoadBinding(this, wrapper => WriteSeismicMemberWeight((object)wrapper.RawLoad, seismicCode,
                SeismicMemberLoadType.Concentrated, weight, distance, 0.0, memberIds, nameof(memberIds), nameof(distance)));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSeismicDefWallAreaByDirection']/*" />
        public int AddSeismicDefWallArea(int typeNo, string direction, IEnumerable<double> dimensions) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                if (string.IsNullOrWhiteSpace(direction))
                    throw new ArgumentNullException(nameof(direction), "Supply a wall direction.");
                if (direction.Contains('\0'))
                    throw new ArgumentException("The wall direction must be plain text without a NUL character.", nameof(direction));
                return WriteSeismicWallArea((object)wrapper.RawLoad, typeNo, direction.Trim().ToUpperInvariant(),
                    dimensions, nameof(dimensions));
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddSeismicDefWallAreaByWalls']/*" />
        public int AddSeismicDefWallArea(int typeNo, SeismicWallDirection direction, IEnumerable<SeismicWallDimension> walls) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentNullException.ThrowIfNull(walls);
                string axis = direction switch
                {
                    SeismicWallDirection.X => "X",
                    SeismicWallDirection.Z => "Z",
                    _ => throw new ArgumentOutOfRangeException(nameof(direction), "Supply global X or Z.")
                };

                var pairs = new List<double>();
                foreach (SeismicWallDimension wall in walls)
                {
                    if (wall == null)
                        throw new ArgumentException("The wall selection must not contain null.", nameof(walls));
                    pairs.Add(wall.Length);
                    pairs.Add(wall.Thickness);
                }
                return WriteSeismicWallArea((object)wrapper.RawLoad, typeNo, axis, pairs, nameof(walls));
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddResponseSpectrumLoadEx']/*" />
        public bool AddResponseSpectrumLoadEx(ResponseSpectrumLoadExParameters parameters) =>
            Wrapper.UseLoadBinding(this, wrapper => SubmitResponseSpectrum((object)wrapper.RawLoad,
                ResponseSpectrumPacket.Capture(parameters)));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddResponseSpectrumLoadExByArrays']/*" />
        public bool AddResponseSpectrumLoadEx(int rsaCode, int rsaCombination, string[] set1Names, double[] set1Vals,
            string[] set2Names = null, double[] set2Vals = null, double[] customDataPairs = null) =>
            Wrapper.UseLoadBinding(this, wrapper => SubmitResponseSpectrum((object)wrapper.RawLoad,
                ResponseSpectrumPacket.Capture(rsaCode, rsaCombination, set1Names, set1Vals, set2Names, set2Vals, customDataPairs)));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddDirectAnalysisDefinitionParameterByIds']/*" />
        public bool AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType paramType, IEnumerable<int> memberIds,
            double param = 0.0) =>
            Wrapper.UseLoadBinding(this, wrapper => WriteDirectAnalysisParameter((object)wrapper.RawLoad,
                paramType, memberIds, param, nameof(memberIds), nameof(param)));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddDirectAnalysisDefinitionParameterByBeams']/*" />
        public bool AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType paramType, IEnumerable<Beam> members,
            double param = 0.0) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentNullException.ThrowIfNull(members);
                var ids = members.Select(member => member?.Id ??
                    throw new ArgumentException("The selection contains a null beam.", nameof(members)));
                return WriteDirectAnalysisParameter((object)wrapper.RawLoad, paramType, ids, param, nameof(members), nameof(param));
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddDirectAnalysisFlexParameter']/*" />
        public bool AddDirectAnalysisFlexParameter(double flexFactor, IEnumerable<int> memberIds) =>
            Wrapper.UseLoadBinding(this, wrapper => WriteDirectAnalysisParameter((object)wrapper.RawLoad,
                DirectAnalysisParameterType.Flex, memberIds, flexFactor, nameof(memberIds), nameof(flexFactor)));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddDirectAnalysisAxialParameter']/*" />
        public bool AddDirectAnalysisAxialParameter(IEnumerable<int> memberIds) =>
            AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType.Axial, memberIds);

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddDirectAnalysisDefinitionParameterByRequest']/*" />
        public bool AddDirectAnalysisDefinitionParameter(DirectAnalysisParameters parameters) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                ArgumentNullException.ThrowIfNull(parameters);
                var type = parameters.ParameterType;
                double value = parameters.ParameterValue;
                int[] ids = parameters.MemberIds?.ToArray();
                DirectAnalysisParameters.ValidateRequest(type, ids, value);
                return SubmitDirectAnalysisParameter((object)wrapper.RawLoad, type, ids, value);
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='DeleteDirectAnalysisDefinitionParameter']/*" />
        public bool DeleteDirectAnalysisDefinitionParameter(DirectAnalysisParameterType paramType) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                if (!Enum.IsDefined(paramType))
                    throw new ArgumentOutOfRangeException(nameof(paramType), "Supply FLEX or AXIAL.");

                object reply = wrapper.RawLoad.DeleteDirectAnalysisDefinitionParameter((int)paramType);
                return ReadDefinitionAcknowledgement(reply, nameof(DeleteDirectAnalysisDefinitionParameter));
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='DeleteDirectAnalysisDefinition']/*" />
        public bool DeleteDirectAnalysisDefinition() =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                object reply = wrapper.RawLoad.DeleteDirectAnalysisDefinition();
                return ReadDefinitionAcknowledgement(reply, nameof(DeleteDirectAnalysisDefinition));
            });

        private static bool WriteDirectAnalysisParameter(object load, DirectAnalysisParameterType paramType,
            IEnumerable<int> memberIds, double param, string selectionParameter, string valueParameter)
        {
            ArgumentNullException.ThrowIfNull(memberIds, selectionParameter);
            int[] ids = memberIds.ToArray();
            if (ids.Length == 0)
                return true;

            DirectAnalysisParameters.ValidateValues(paramType, ids, param, nameof(paramType), selectionParameter, valueParameter);
            return SubmitDirectAnalysisParameter(load, paramType, ids, param);
        }

        private static bool SubmitDirectAnalysisParameter(object load, DirectAnalysisParameterType type, int[] ids, double value)
        {
            object reply = ((dynamic)load).AddDirectAnalysisDefinitionParameter((int)type, ids, value);
            return ReadDefinitionAcknowledgement(reply, "AddDirectAnalysisDefinitionParameter");
        }

        private static bool SubmitResponseSpectrum(object load, ResponseSpectrumPacket packet)
        {
            object reply = ((dynamic)load).AddResponseSpectrumLoadEx(
                packet.Code, packet.Combination, packet.PrimaryNames, packet.PrimaryValues,
                (object)packet.GenerationNames, (object)packet.GenerationValues, (object)packet.CustomPairs);
            return ReadDefinitionAcknowledgement(reply, "AddResponseSpectrumLoadEx");
        }

        private static bool ReadDefinitionAcknowledgement(object reply, string operation)
        {
            if (reply is bool accepted)
                return accepted;
            return NativeValues.ReadInt32(reply, operation + " acknowledgement") switch
            {
                0 => false,
                1 or -1 => true,
                _ => throw new InvalidOperationException($"OpenSTAAD returned an invalid {operation} acknowledgement.")
            };
        }

        private static int WriteSeismicWallArea(object load, int typeNo, string direction,
            IEnumerable<double> dimensions, string argument)
        {
            ArgumentNullException.ThrowIfNull(dimensions, argument);
            double[] pairs = dimensions.ToArray();
            if (pairs.Length == 0)
                return 0;
            if (pairs.Length % 2 != 0)
                throw new ArgumentException("Supply a length and thickness for each wall.", argument);
            if (Array.Exists(pairs, value => !double.IsFinite(value) || value <= 0))
                throw new ArgumentOutOfRangeException(argument, "Supply finite, positive wall dimensions.");

            object status = ((dynamic)load).AddSeismicDefWallArea(typeNo, direction, pairs);
            return status switch
            {
                true => 0,
                false => -1,
                _ => NativeValues.ReadInt32(status, "AddSeismicDefWallArea status")
            };
        }

        private static bool WriteSeismicMemberWeight(object load, int seismicCode, SeismicMemberLoadType loadType,
            double weight, double startDistance, double endDistance, IEnumerable<int> memberIds, string selectionParameter,
            string startDistanceParameter = "startDistance")
        {
            ArgumentNullException.ThrowIfNull(memberIds, selectionParameter);
            int[] selection = memberIds.ToArray();
            if (selection.Length == 0)
                return true;

            ArgumentOutOfRangeException.ThrowIfNegative(seismicCode);
            if (loadType is not (SeismicMemberLoadType.Uniform or SeismicMemberLoadType.Concentrated))
                throw new ArgumentOutOfRangeException(nameof(loadType), "Supply a supported seismic member weight distribution.");
            if (!double.IsFinite(weight))
                throw new ArgumentOutOfRangeException(nameof(weight), "Supply a finite member weight.");
            if (!double.IsFinite(startDistance))
                throw new ArgumentOutOfRangeException(startDistanceParameter, "Supply a finite start distance.");
            if (!double.IsFinite(endDistance))
                throw new ArgumentOutOfRangeException(nameof(endDistance), "Supply a finite end distance.");
            if (Array.Exists(selection, memberId => memberId <= 0))
                throw new ArgumentOutOfRangeException(selectionParameter, "Supply positive analytical member numbers.");

            object acknowledgement = ((dynamic)load).AddSeismicDefMemberWeight(
                seismicCode, (int)loadType, weight, startDistance, endDistance, selection);
            if (acknowledgement is bool accepted)
                return accepted;

            return NativeValues.ReadInt32(acknowledgement, "AddSeismicDefMemberWeight acknowledgement") switch
            {
                0 => false,
                1 or -1 => true,
                _ => throw new InvalidOperationException("OpenSTAAD returned an invalid seismic member weight acknowledgement.")
            };
        }

        private static int WriteSeismicJointWeight(object load, double weight, IEnumerable<int> nodeIds, string selectionParameter)
        {
            ArgumentNullException.ThrowIfNull(nodeIds, selectionParameter);
            if (!double.IsFinite(weight))
                throw new ArgumentOutOfRangeException(nameof(weight), "Supply a finite seismic joint weight.");

            int[] selection = nodeIds.ToArray();
            if (Array.Exists(selection, nodeId => nodeId <= 0))
                throw new ArgumentOutOfRangeException(selectionParameter, "Supply positive analytical node numbers.");
            if (selection.Length == 0)
                return 0;

            object status = ((dynamic)load).AddSeismicDefJointWeight(weight, selection);
            return status switch
            {
                true => 0,
                false => -1,
                _ => NativeValues.ReadInt32(status, "AddSeismicDefJointWeight status")
            };
        }

        private static void ValidateSeismicParameter(string parameterName, double value, string collectionName = null)
        {
            ArgumentNullException.ThrowIfNull(parameterName, collectionName ?? nameof(parameterName));
            if (parameterName.Length == 0 || !char.IsAsciiLetterUpper(parameterName[0]) ||
                parameterName.Any(character => !char.IsAsciiLetterUpper(character) && !char.IsAsciiDigit(character)))
                throw new ArgumentException("Supply an uppercase STAAD parameter keyword such as ZONE or SA1.", collectionName ?? nameof(parameterName));
            if (!double.IsFinite(value))
                throw new ArgumentOutOfRangeException(collectionName ?? nameof(value), "Supply a finite seismic parameter value.");
        }

        private static int WriteSeismicParameter(object load, string parameterName, double value)
        {
            object status = ((dynamic)load).ModifySeismicDefinitionParams(parameterName, value);
            return status switch
            {
                true => 0,
                false => -1,
                _ => NativeValues.ReadInt32(status, "ModifySeismicDefinitionParams status")
            };
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='CreateLoadEnvelopeFromIds']/*" />
        public IOSLoad CreateLoadEnvelopExt(int envelopId, LoadEnvelopType envelopType, IEnumerable<int> loadCaseList) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                LoadEnvelopeCreation.Create((object)wrapper.RawLoad, envelopId, envelopType, loadCaseList);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='CreateLoadEnvelopeFromCombinations']/*" />
        public IOSLoad CreateLoadEnvelopExt(int envelopId, LoadEnvelopType envelopType, IEnumerable<EditorLoadCombination> loadCombinations) =>
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                LoadEnvelopeCreation.Create((object)wrapper.RawLoad, envelopId, envelopType, loadCombinations);
                return this;
            });

        /// <summary>Reads the assigned global forces and moments for one node in an existing load case.</summary>
        /// <param name="lc">Positive-ID primary or reference case from the current model. Every returned record retains this case object.</param>
        /// <param name="nId">Positive analytical node number in the current model.</param>
        /// <returns>An independent list with one <see cref="NodalLoad"/> for each native assignment in its reported order. A verified count of zero yields an empty list.</returns>
        /// <remarks>
        /// Activates the case and reads the bounded load count and six parallel Double arrays in Fx, Fy, Fz, Mx, My
        /// and Mz order. Copies finite values, including their signs and repeated records, in the server's read-back units.
        /// For solved support reactions use the Output adapter.
        /// The wrapper checks the active number
        /// before fetching components and rechecks both observations after the fetch. A recheck cannot detect all
        /// external edits. Call on the owning COM thread and reacquire Load after refresh. The selected case stays
        /// active after a successful switch, even if the remaining read fails.
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="lc"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The case or node ID is nonpositive.</exception>
        /// <exception cref="NotSupportedException">The supplied case family is neither primary nor reference.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding, thread, activation, native count or components cannot be qualified. The count must be between zero and 100,000.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">A native call fails with its original exception.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native Load binding lacks a required method.</exception>
        /// <example><code>
        /// var lc = wrapper.Load.GetPrimaryLoadCaseFromId(7);
        /// foreach (var item in wrapper.Load.GetNodalLoads(lc, nId: 11))
        ///     Console.WriteLine(item.Forces.Fy);
        /// </code></example>
        public List<NodalLoad> GetNodalLoads(ILoadCase lc, int nId) =>
            Wrapper.UseLoadBinding(this, wrapper => NodalLoadReader.Read((object)wrapper.RawLoad, lc, nId));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='GetMemberConcentratedLoads']/*" />
        public List<MemberConcentratedLoad> GetMemberConcentratedLoads(ILoadCase lc, int mId) =>
            Wrapper.UseLoadBinding(this, wrapper => ConcentratedMemberLoadReader.ReadForces((object)wrapper.RawLoad, lc, mId));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='GetMemberConcentratedMoments']/*" />
        public List<MemberConcentratedMoment> GetMemberConcentratedMoments(ILoadCase lc, int mId) =>
            Wrapper.UseLoadBinding(this, wrapper => ConcentratedMemberLoadReader.ReadMoments((object)wrapper.RawLoad, lc, mId));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='GetMemberLinearVaryingLoads']/*" />
        public List<MemberLinearVaryingLoad> GetMemberLinearVaryingLoads(ILoadCase lc, int mId) =>
            Wrapper.UseLoadBinding(this, wrapper => DistributedMemberLoadReader.ReadLinearVarying((object)wrapper.RawLoad, lc, mId));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='GetMemberTrapezoidalLoads']/*" />
        public List<MemberTrapezoidalLoad> GetMemberTrapezoidalLoads(ILoadCase lc, int mId) =>
            Wrapper.UseLoadBinding(this, wrapper => DistributedMemberLoadReader.ReadTrapezoidal((object)wrapper.RawLoad, lc, mId));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='GetMemberUniformlyDistributedLoads']/*" />
        public List<MemberUniformlyDistributedLoad> GetMemberUniformlyDistributedLoads(ILoadCase lc, int mId) =>
            Wrapper.UseLoadBinding(this, wrapper => DistributedMemberLoadReader.ReadUniformForces((object)wrapper.RawLoad, lc, mId));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='GetMemberUniformMoments']/*" />
        public List<MemberUniformMoment> GetMemberUniformMoments(ILoadCase lc, int mId) =>
            Wrapper.UseLoadBinding(this, wrapper => DistributedMemberLoadReader.ReadUniformMoments((object)wrapper.RawLoad, lc, mId));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='PopulateMemberConcentratedLoads']/*" />
        public void PopulateMemberConcentratedLoads(IEnumerable<Beam> forBeams, IEnumerable<ILoadCase> fromLoadCases)
        {
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                MemberLoadPopulation.Append((object)wrapper.RawLoad, forBeams, fromLoadCases, ConcentratedMemberLoadReader.ReadForces);
                return true;
            });
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='PopulateMemberConcentratedMoments']/*" />
        public void PopulateMemberConcentratedMoments(IEnumerable<Beam> forBeams, IEnumerable<ILoadCase> fromLoadCases)
        {
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                MemberLoadPopulation.Append((object)wrapper.RawLoad, forBeams, fromLoadCases, ConcentratedMemberLoadReader.ReadMoments);
                return true;
            });
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='PopulateMemberLinearVaryingLoads']/*" />
        public void PopulateMemberLinearVaryingLoads(IEnumerable<Beam> forBeams, IEnumerable<ILoadCase> fromLoadCases)
        {
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                MemberLoadPopulation.Append((object)wrapper.RawLoad, forBeams, fromLoadCases, DistributedMemberLoadReader.ReadLinearVarying);
                return true;
            });
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='PopulateMemberTrapezoidalLoads']/*" />
        public void PopulateMemberTrapezoidalLoads(IEnumerable<Beam> forBeams, IEnumerable<ILoadCase> fromLoadCases)
        {
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                MemberLoadPopulation.Append((object)wrapper.RawLoad, forBeams, fromLoadCases, DistributedMemberLoadReader.ReadTrapezoidal);
                return true;
            });
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='PopulateMemberUniformlyDistributedLoads']/*" />
        public void PopulateMemberUniformlyDistributedLoads(IEnumerable<Beam> forBeams, IEnumerable<ILoadCase> fromLoadCases)
        {
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                MemberLoadPopulation.Append((object)wrapper.RawLoad, forBeams, fromLoadCases, DistributedMemberLoadReader.ReadUniformForces);
                return true;
            });
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='PopulateMemberUniformMoments']/*" />
        public void PopulateMemberUniformMoments(IEnumerable<Beam> forBeams, IEnumerable<ILoadCase> fromLoadCases)
        {
            Wrapper.UseLoadBinding(this, wrapper =>
            {
                MemberLoadPopulation.Append((object)wrapper.RawLoad, forBeams, fromLoadCases, DistributedMemberLoadReader.ReadUniformMoments);
                return true;
            });
        }

        /// <summary>Appends the same global joint force and moment components to the selected nodes.</summary>
        /// <param name="loadCase">An existing primary or reference load case with a positive number.</param>
        /// <param name="nodes">A nonempty sequence of up to 100,000 nodes with positive analytical IDs. Repeated IDs receive one assignment.</param>
        /// <param name="forces">The six finite global components in the active model's input units.</param>
        /// <returns>The current Load adapter after native status zero and the active case number have been verified.</returns>
        /// <remarks>
        /// Enumerates the node selection once, keeps IDs in first-occurrence order and submits one batch after activation.
        /// The target case remains active. The method changes the STAAD model and leaves managed node load lists alone.
        /// Use <c>PopulateNodalLoads</c> to refresh those lists. Saving is a separate operation.
        /// After a native failure or failed active-case check, inspect the model before retrying. Repeated successful calls append another assignment.
        /// Call on the owning COM thread and reacquire Load after refreshing the wrapper.
        /// </remarks>
        /// <exception cref="ArgumentNullException">An input is null.</exception>
        /// <exception cref="ArgumentException">The node selection is empty, contains null, or exceeds the supported size.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A node or case number is nonpositive or a component is nonfinite.</exception>
        /// <exception cref="NotSupportedException">The case family is neither primary nor reference.</exception>
        /// <exception cref="InvalidOperationException">The binding, activation, native acknowledgement or active case number cannot be verified.</exception>
        /// <exception cref="ObjectDisposedException">The wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">OpenSTAAD raises a COM error.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native Load binding lacks a required method.</exception>
        /// <example><code>
        /// var loadCase = wrapper.Load.GetPrimaryLoadCaseFromId(7);
        /// var nodes = new[] { new StaadPro.Interop.Core.Entities.Node { Id = 11 }, new StaadPro.Interop.Core.Entities.Node { Id = 12 } };
        /// var load = new StaadPro.Interop.Core.Models.Forces(0, -5, 0, 0, 0, 0);
        /// wrapper.Load.AddNodalLoad(loadCase, nodes, load);
        /// </code></example>
        public IOSLoad AddNodalLoad(ILoadCase loadCase, IEnumerable<Node> nodes, Forces forces) =>
            Wrapper.UseLoadBinding<IOSLoad>(this, wrapper =>
            {
                NodalLoadAssignment.Add((object)wrapper.RawLoad, loadCase, nodes, forces);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddNodalLoadSingle']/*" />
        public IOSLoad AddNodalLoad(ILoadCase loadCase, Node node, Forces forces)
        {
            ArgumentNullException.ThrowIfNull(node);
            return AddNodalLoad(loadCase, new[] { node }, forces);
        }

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddNodalLoadsFromGroupsByLoadCase']/*" />
        public IOSLoad AddNodalLoadsFromGroupsByLoadCase(IEnumerable<LoadCaseAssignmentGroups<NodalLoad, Node>> grouped) =>
            Wrapper.UseLoadBinding<IOSLoad>(this, wrapper =>
            {
                NodalLoadAssignment.AddGroups((object)wrapper.RawLoad, grouped);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddReferenceLoadsTo']/*" />
        public IOSLoad AddReferenceLoadsTo(int loadCaseId, Dictionary<int, double> loadCaseNumberFactorPairs) =>
            Wrapper.UseLoadBinding<IOSLoad>(this, wrapper =>
            {
                ReferenceLoadAssignment.Add((object)wrapper.RawLoad, loadCaseId, loadCaseNumberFactorPairs);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddRepeatLoadsTo']/*" />
        public IOSLoad AddRepeatLoadsTo(int loadCaseId, IDictionary<int, double> loadCaseNumberFactorPairs) =>
            Wrapper.UseLoadBinding<IOSLoad>(this, wrapper =>
            {
                RepeatLoadAssignment.Add((object)wrapper.RawLoad, loadCaseId, loadCaseNumberFactorPairs);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddMemberLoadSingle']/*" />
        public IOSLoad AddMemberLoad(ILoadCase lc, Beam beam, MemberLoad ml) =>
            Wrapper.UseLoadBinding<IOSLoad>(this, wrapper =>
            {
                MemberLoadAssignment.Add((object)wrapper.RawLoad, lc, beam, ml);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddMemberLoadBatch']/*" />
        public IOSLoad AddMemberLoad(ILoadCase lc, IEnumerable<Beam> beams, MemberLoad ml) =>
            Wrapper.UseLoadBinding<IOSLoad>(this, wrapper =>
            {
                MemberLoadAssignment.Add((object)wrapper.RawLoad, lc, beams, ml);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='AddMemberLoadsFromGroupsByLoadCase']/*" />
        public IOSLoad AddMemberLoadsFromGroupsByLoadCase(IEnumerable<LoadCaseAssignmentGroups<MemberLoad, Beam>> grouped) =>
            Wrapper.UseLoadBinding<IOSLoad>(this, wrapper =>
            {
                MemberLoadAssignment.AddGroups((object)wrapper.RawLoad, grouped);
                return this;
            });

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='PopulateMemberLoads']/*" />
        public IEnumerable<Beam> PopulateMemberLoads(IEnumerable<Beam> forBeams, IEnumerable<ILoadCase> fromLoadCases) =>
            Wrapper.UseLoadBinding(this, wrapper => LoadAssignmentPopulation.PopulateMembers((object)wrapper.RawLoad, forBeams, fromLoadCases));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='PopulateNodalLoads']/*" />
        public IEnumerable<Node> PopulateNodalLoads(IEnumerable<Node> forNodes, IEnumerable<ILoadCase> fromLoadCases) =>
            Wrapper.UseLoadBinding(this, wrapper => LoadAssignmentPopulation.PopulateNodes((object)wrapper.RawLoad, forNodes, fromLoadCases));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='GetMemberLoadsGroupedByLoadCase']/*" />
        public IReadOnlyList<LoadCaseAssignmentGroups<MemberLoad, Beam>> GetMemberLoadsGroupedByLoadCase(IEnumerable<Beam> forBeams, IEnumerable<ILoadCase> fromLoadCases) =>
            Wrapper.UseLoadBinding(this, wrapper => LoadAssignmentPopulation.GroupMembers((object)wrapper.RawLoad, forBeams, fromLoadCases));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='GetNodalLoadsGroupedByLoadCase']/*" />
        public IReadOnlyList<LoadCaseAssignmentGroups<NodalLoad, Node>> GetNodalLoadsGroupedByLoadCase(IEnumerable<Node> forNodes, IEnumerable<ILoadCase> fromLoadCases) =>
            Wrapper.UseLoadBinding(this, wrapper => LoadAssignmentPopulation.GroupNodes((object)wrapper.RawLoad, forNodes, fromLoadCases));

        /// <include file="../../Documentation/LoadAssignments.xml" path="doc/members/member[@name='GetRepeatLoadCases']/*" />
        public HashSet<ILoadCase> GetRepeatLoadCases() =>
            Wrapper.UseLoadBinding(this, wrapper => RepeatLoadCaseReader.Read((object)wrapper.RawLoad));

        /// <summary>Reads the title of one native load case without activating it.</summary>
        /// <param name="lcId">Positive native load-case ID; not a collection index.</param>
        /// <returns>The exact native string, including an explicitly empty title. Non-string/null outputs throw.</returns>
        /// <remarks>Calls GetLoadCaseTitle once. Preserves Unicode, whitespace and line breaks; does not infer case family
        /// or whether results exist. Native errors and missing cases are not converted to an empty title.<para>Runs on the wrapper's constructing COM thread under one current-binding operation lease, including
        /// validation, enumeration, native dispatch and output qualification. RefreshComObjects invalidates captured
        /// adapters; reacquire them. Disposed, stale/manual-noncurrent, other-thread and reentrant Root/Load/Output,
        /// refresh or disposal calls are rejected before native access. The guard cannot coordinate raw calls,
        /// other wrappers or external UI. No implicit analysis, case activation, selection, save, unit conversion,
        /// background COM, retry or rollback is added. Native failures preserve original exceptions/HRESULTs.
        /// Calls can block. Snapshots do not guarantee result freshness or engineering validity.</para></remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding is stale, another thread/reentrant operation is active,
        /// a native flag/title is malformed or successful outputs are unwritten, nonfinite or incorrectly shaped.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native failure propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">A compatible native member is unavailable.</exception>

        /// <exception cref="ArgumentOutOfRangeException">lcId is not positive; no native call is made.</exception>
        /// <example><code>Console.WriteLine(wrapper.Load.GetLoadCaseTitle(1));</code></example>
        public string GetLoadCaseTitle(int lcId) => Wrapper.UseLoadBinding(this, wrapper => MemberForceReader.GetLoadCaseTitle(wrapper.RawLoad, lcId));

        /// <summary>Reads all existing primary load cases and their titles and engineering load types.</summary>
        /// <returns>A newly allocated, non-null set of new <see cref="LoadCase"/> objects with positive
        /// IDs, preserved titles, CaseType of PrimaryLoad, and validated Type values.
        /// A successful zero count returns a fresh empty set. Set iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads GetPrimaryLoadCaseCount, GetPrimaryLoadCaseNumbers, GetLoadCaseTitle
        /// and GetLoadType on the currently open model. Primary number retrieval accepts Boolean
        /// true (observed on STAAD.Pro 2025) or an integral count matching the preceding count.
        /// Boolean false fails. A Boolean success requires a valid ID array and a matching count
        /// read again before metadata retrieval. True is never converted to integer one; a numeric
        /// zero is not success for a nonempty inventory. Reference enumeration retains its integral-count contract.
        /// Titles (including empty strings, whitespace and Unicode) are preserved without trimming.
        /// Engineering types include None (23); unknown codes are rejected.</para>
        /// <para>No case is activated and no active-case state or assignments are changed.
        /// Each call creates independent case objects; they contain metadata, not load assignments.
        /// Primary and reference IDs can overlap; metadata is read from the corresponding family.</para>
        /// <para>Negative/malformed counts, changed counts, invalid ID arrays, nonpositive or duplicate
        /// IDs, non-string titles and invalid type results throw instead of returning a partial set.
        /// The read is not an atomic model snapshot: serialize model edits and shared-session operations
        /// on the appropriate COM thread. Use a connected, undisposed wrapper.</para>
        /// <para>LoadCase equality and hashing use Id, CaseType and Type. Do not mutate those fields
        /// while a case belongs to a HashSet; remove it first or rebuild the set afterward.</para>
        /// <para>Runs on the wrapper constructing thread under one current Load operation lease spanning input
        /// enumeration, validation, count/ID qualification and metadata calls. RefreshComObjects invalidates this
        /// adapter; reacquire wrapper.Load. Disposed, stale/manual-noncurrent, other-thread and reentrant
        /// Root/Load/Output/refresh/disposal calls are rejected before native work. Raw access, another wrapper
        /// and external UI are not coordinated. Each operation is bounded to 100,000 cases; larger native
        /// inventories or input lists are rejected before allocation/metadata retrieval. Native arrays are
        /// one-dimensional Int32 buffers with every slot written; replacement arrays/nonzero bounds are accepted.
        /// No unit conversion, assignment hydration, retries, analysis, activation, save or native mutation is added.
        /// Concurrent model changes can still invalidate sequential observations.</para></remarks>
        /// <exception cref="InvalidOperationException">OpenSTAAD reports failure or returns inconsistent or malformed metadata.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The underlying COM operation fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The installed Load interface does not expose a required signature.</exception>
        /// <example>
        /// With a connected IOSLoad named load:
        /// <code>
        /// var load = wrapper.Load;
        /// var cases = wrapper.Load.GetAllPrimaryLoadCases();
        /// foreach (var lc in cases) Console.WriteLine(lc.Id + ": " + lc.Title + " (" + lc.Type + ")");
        /// </code>
        /// </example>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding/thread/operation is invalid, a native response is malformed,
        /// or the managed case limit is exceeded.</exception>
        public HashSet<ILoadCase> GetAllPrimaryLoadCases() => Wrapper.UseLoadBinding(this, wrapper => LoadCaseMetadataReader.ReadAll(wrapper.RawLoad, true));

        /// <summary>Reads all existing reference load cases and their titles and engineering load types.</summary>
        /// <returns>A newly allocated, non-null set of new <see cref="LoadCase"/> objects with positive
        /// IDs, preserved titles, CaseType of ReferenceLoad, and validated Type values.
        /// A successful zero count returns a fresh empty set. Set iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads GetReferenceLoadCaseCount, GetReferenceLoadCaseNumbers, GetReferenceLoadCaseTitle
        /// and GetReferenceLoadType on the currently open model. The case-number method returns a count,
        /// which must match the preceding count; it does not use zero as a success status.
        /// Titles (including empty strings, whitespace and Unicode) are preserved without trimming.
        /// Engineering types include None (23); unknown codes are rejected.</para>
        /// <para>No case is activated and no active-case state or assignments are changed.
        /// Each call creates independent case objects; they contain metadata, not load assignments.
        /// Primary and reference IDs can overlap; metadata is read from the corresponding family.</para>
        /// <para>Negative/malformed counts, changed counts, invalid ID arrays, nonpositive or duplicate
        /// IDs, non-string titles and invalid type results throw instead of returning a partial set.
        /// The read is not an atomic model snapshot: serialize model edits and shared-session operations
        /// on the appropriate COM thread. Use a connected, undisposed wrapper.</para>
        /// <para>LoadCase equality and hashing use Id, CaseType and Type. Do not mutate those fields
        /// while a case belongs to a HashSet; remove it first or rebuild the set afterward.</para>
        /// <para>Runs on the wrapper constructing thread under one current Load operation lease spanning input
        /// enumeration, validation, count/ID qualification and metadata calls. RefreshComObjects invalidates this
        /// adapter; reacquire wrapper.Load. Disposed, stale/manual-noncurrent, other-thread and reentrant
        /// Root/Load/Output/refresh/disposal calls are rejected before native work. Raw access, another wrapper
        /// and external UI are not coordinated. Each operation is bounded to 100,000 cases; larger native
        /// inventories or input lists are rejected before allocation/metadata retrieval. Native arrays are
        /// one-dimensional Int32 buffers with every slot written; replacement arrays/nonzero bounds are accepted.
        /// No unit conversion, assignment hydration, retries, analysis, activation, save or native mutation is added.
        /// Concurrent model changes can still invalidate sequential observations.</para></remarks>
        /// <exception cref="InvalidOperationException">OpenSTAAD reports failure or returns inconsistent or malformed metadata.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The underlying COM operation fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The installed Load interface does not expose a required signature.</exception>
        /// <example>
        /// With a connected IOSLoad named load:
        /// <code>
        /// var load = wrapper.Load;
        /// var cases = wrapper.Load.GetAllReferenceLoadCases();
        /// foreach (var lc in cases) Console.WriteLine(lc.Id + ": " + lc.Title + " (" + lc.Type + ")");
        /// </code>
        /// </example>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding/thread/operation is invalid, a native response is malformed,
        /// or the managed case limit is exceeded.</exception>
        public HashSet<ILoadCase> GetAllReferenceLoadCases() => Wrapper.UseLoadBinding(this, wrapper => LoadCaseMetadataReader.ReadAll(wrapper.RawLoad, false));

        /// <summary>Reads the title and engineering type of one existing primary load case by ID.</summary>
        /// <param name="lcId">Positive STAAD primary case number in the connected model, not a
        /// zero-based index. Zero (the native active-case shortcut) and negative numbers are rejected.</param>
        /// <returns>A newly allocated, non-null <see cref="LoadCase"/> containing the requested Id,
        /// preserved Title, CaseType of PrimaryLoad, and validated engineering Type.
        /// Each call creates an independent metadata object; no assignments are loaded.</returns>
        /// <remarks>
        /// <para>Calls GetLoadCaseTitle(lcId), then GetLoadType(lcId), without activating a case
        /// or enumerating case numbers. Reference and primary IDs may overlap; metadata is read
        /// exclusively from the requested family. The active case and model assignments are unchanged.</para>
        /// <para>Titles retain whitespace, Unicode and empty text. A literal title "NONE" is preserved;
        /// it is not interpreted as absence. Non-string titles, native type errors and undefined
        /// LoadType codes throw. Valid type codes are 0 through 23, including None.
        /// A missing ID is reported through the native metadata error contract and is not returned as null.</para>
        /// <para>This is a metadata read, not an atomic model snapshot. Use a connected, undisposed
        /// wrapper and serialize shared-session operations/model edits on the appropriate COM thread.
        /// Changing the returned object does not write to STAAD. Before changing Id, CaseType or Type
        /// on an object stored in a HashSet, remove it or rebuild the set to preserve hash consistency.</para>
        /// <para>Runs on the wrapper constructing thread under one current Load operation lease spanning input
        /// enumeration, validation, count/ID qualification and metadata calls. RefreshComObjects invalidates this
        /// adapter; reacquire wrapper.Load. Disposed, stale/manual-noncurrent, other-thread and reentrant
        /// Root/Load/Output/refresh/disposal calls are rejected before native work. Raw access, another wrapper
        /// and external UI are not coordinated. Each operation is bounded to 100,000 cases; larger native
        /// inventories or input lists are rejected before allocation/metadata retrieval. Native arrays are
        /// one-dimensional Int32 buffers with every slot written; replacement arrays/nonzero bounds are accepted.
        /// No unit conversion, assignment hydration, retries, analysis, activation, save or native mutation is added.
        /// Concurrent model changes can still invalidate sequential observations.</para></remarks>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="lcId"/> is not positive.</exception>
        /// <exception cref="InvalidOperationException">OpenSTAAD returns malformed metadata or reports a type lookup failure.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The underlying COM operation fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The installed Load interface lacks a required signature.</exception>
        /// <example>
        /// With a connected IOSLoad named load and an existing primary case:
        /// <code>
        /// var load = wrapper.Load;
        /// var lc = wrapper.Load.GetPrimaryLoadCaseFromId(lcId: 17);
        /// Console.WriteLine(lc.Id + ": " + lc.Title + " (" + lc.Type + ")");
        /// </code>
        /// </example>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding/thread/operation is invalid, a native response is malformed,
        /// or the managed case limit is exceeded.</exception>
        public ILoadCase GetPrimaryLoadCaseFromId(int lcId) => Wrapper.UseLoadBinding(this, wrapper => LoadCaseMetadataReader.Read(wrapper.RawLoad, lcId, true));

        /// <summary>Reads the title and engineering type of one existing reference load case by ID.</summary>
        /// <param name="lcId">Positive STAAD reference case number in the connected model, not a
        /// zero-based index. Zero (the native active-case shortcut) and negative numbers are rejected.</param>
        /// <returns>A newly allocated, non-null <see cref="LoadCase"/> containing the requested Id,
        /// preserved Title, CaseType of ReferenceLoad, and validated engineering Type.
        /// Each call creates an independent metadata object; no assignments are loaded.</returns>
        /// <remarks>
        /// <para>Calls GetReferenceLoadCaseTitle(lcId), then GetReferenceLoadType(lcId), without activating a case
        /// or enumerating case numbers. Reference and primary IDs may overlap; metadata is read
        /// exclusively from the requested family. The active case and model assignments are unchanged.</para>
        /// <para>Titles retain whitespace, Unicode and empty text. A literal title "NONE" is preserved;
        /// it is not interpreted as absence. Non-string titles, native type errors and undefined
        /// LoadType codes throw. Valid type codes are 0 through 23, including None.
        /// A missing ID is reported through the native metadata error contract and is not returned as null.</para>
        /// <para>This is a metadata read, not an atomic model snapshot. Use a connected, undisposed
        /// wrapper and serialize shared-session operations/model edits on the appropriate COM thread.
        /// Changing the returned object does not write to STAAD. Before changing Id, CaseType or Type
        /// on an object stored in a HashSet, remove it or rebuild the set to preserve hash consistency.</para>
        /// <para>Runs on the wrapper constructing thread under one current Load operation lease spanning input
        /// enumeration, validation, count/ID qualification and metadata calls. RefreshComObjects invalidates this
        /// adapter; reacquire wrapper.Load. Disposed, stale/manual-noncurrent, other-thread and reentrant
        /// Root/Load/Output/refresh/disposal calls are rejected before native work. Raw access, another wrapper
        /// and external UI are not coordinated. Each operation is bounded to 100,000 cases; larger native
        /// inventories or input lists are rejected before allocation/metadata retrieval. Native arrays are
        /// one-dimensional Int32 buffers with every slot written; replacement arrays/nonzero bounds are accepted.
        /// No unit conversion, assignment hydration, retries, analysis, activation, save or native mutation is added.
        /// Concurrent model changes can still invalidate sequential observations.</para></remarks>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="lcId"/> is not positive.</exception>
        /// <exception cref="InvalidOperationException">OpenSTAAD returns malformed metadata or reports a type lookup failure.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The underlying COM operation fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The installed Load interface lacks a required signature.</exception>
        /// <example>
        /// With a connected IOSLoad named load and an existing reference case:
        /// <code>
        /// var load = wrapper.Load;
        /// var lc = wrapper.Load.GetReferenceLoadCaseFromId(lcId: 17);
        /// Console.WriteLine(lc.Id + ": " + lc.Title + " (" + lc.Type + ")");
        /// </code>
        /// </example>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding/thread/operation is invalid, a native response is malformed,
        /// or the managed case limit is exceeded.</exception>
        public ILoadCase GetReferenceLoadCaseFromId(int lcId) => Wrapper.UseLoadBinding(this, wrapper => LoadCaseMetadataReader.Read(wrapper.RawLoad, lcId, false));

        /// <summary>Reads existing primary load case metadata for an ordered sequence of case IDs.</summary>
        /// <param name="loadCasesIds">Non-null sequence of positive STAAD primary case numbers.
        /// The sequence is enumerated once and all IDs are validated before any COM metadata access.</param>
        /// <returns>A newly allocated, non-null list of new <see cref="LoadCase"/> objects, one per
        /// supplied ID, in input order. Duplicate IDs are preserved as distinct objects. Every CaseType
        /// is PrimaryLoad. An empty input returns a fresh empty list without contacting OpenSTAAD.</returns>
        /// <remarks>
        /// <para>The operation is eager: input enumeration, validation and all metadata reads complete
        /// before returning. Each ID uses GetLoadCaseTitle followed by GetLoadType; no case is activated
        /// and no case-number enumeration is performed. The active case and assignments are unchanged.</para>
        /// <para>Titles preserve whitespace, Unicode, empty strings and literal "NONE". Types must be
        /// defined LoadType codes (0 through 23, including None). Malformed/native-error metadata throws
        /// and no partial list is returned. Exceptions from the input enumerator propagate unchanged;
        /// enumeration and argument failures occur before any COM metadata call.</para>
        /// <para>List entries are independent metadata objects, including repeated IDs. Editing them
        /// does not write to STAAD. Input IDs are snapshotted, but metadata reads are not an atomic model
        /// snapshot. Use a connected, undisposed wrapper and serialize shared-session operations and
        /// model edits on the appropriate COM thread. No assignments are loaded.</para>
        /// <para>Runs on the wrapper constructing thread under one current Load operation lease spanning input
        /// enumeration, validation, count/ID qualification and metadata calls. RefreshComObjects invalidates this
        /// adapter; reacquire wrapper.Load. Disposed, stale/manual-noncurrent, other-thread and reentrant
        /// Root/Load/Output/refresh/disposal calls are rejected before native work. Raw access, another wrapper
        /// and external UI are not coordinated. Each operation is bounded to 100,000 cases; larger native
        /// inventories or input lists are rejected before allocation/metadata retrieval. Native arrays are
        /// one-dimensional Int32 buffers with every slot written; replacement arrays/nonzero bounds are accepted.
        /// No unit conversion, assignment hydration, retries, analysis, activation, save or native mutation is added.
        /// Concurrent model changes can still invalidate sequential observations.</para></remarks>
        /// <exception cref="ArgumentNullException"><paramref name="loadCasesIds"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Any element of <paramref name="loadCasesIds"/> is not positive.</exception>
        /// <exception cref="InvalidOperationException">OpenSTAAD returns malformed metadata or reports a type lookup failure.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The underlying COM operation fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The installed Load interface lacks a required signature.</exception>
        /// <example>
        /// With a connected IOSLoad named load and existing primary cases:
        /// <code>
        /// var load = wrapper.Load;
        /// var cases = wrapper.Load.GetPrimaryLoadCasesFromIds(new[] { 17, 41, 17 });
        /// foreach (var lc in cases) Console.WriteLine(lc.Id + ": " + lc.Title);
        /// </code>
        /// </example>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding/thread/operation is invalid, a native response is malformed,
        /// or the managed case limit is exceeded.</exception>
        public List<ILoadCase> GetPrimaryLoadCasesFromIds(IEnumerable<int> loadCasesIds) => Wrapper.UseLoadBinding(this, wrapper => LoadCaseMetadataReader.ReadPrimary(wrapper.RawLoad, loadCasesIds));
        /// <summary>Reads existing reference load case metadata for an ordered sequence of case IDs.</summary>
        /// <param name="loadCasesIds">Non-null sequence of positive STAAD reference case numbers.
        /// The sequence is enumerated once and all IDs are validated before any COM metadata access.</param>
        /// <returns>A newly allocated, non-null list of new <see cref="LoadCase"/> objects, one per
        /// supplied ID, in input order. Duplicate IDs are preserved as distinct objects. Every CaseType
        /// is ReferenceLoad. An empty input returns a fresh empty list without contacting OpenSTAAD.</returns>
        /// <remarks>
        /// <para>The operation is eager: input enumeration, validation and all metadata reads complete
        /// before returning. Each ID uses GetReferenceLoadCaseTitle followed by GetReferenceLoadType; no case is activated
        /// and no case-number enumeration is performed. The active case and assignments are unchanged.</para>
        /// <para>Titles preserve whitespace, Unicode, empty strings and literal "NONE". Types must be
        /// defined LoadType codes (0 through 23, including None). Malformed/native-error metadata throws
        /// and no partial list is returned. Exceptions from the input enumerator propagate unchanged;
        /// enumeration and argument failures occur before any COM metadata call.</para>
        /// <para>List entries are independent metadata objects, including repeated IDs. Editing them
        /// does not write to STAAD. Input IDs are snapshotted, but metadata reads are not an atomic model
        /// snapshot. Use a connected, undisposed wrapper and serialize shared-session operations and
        /// model edits on the appropriate COM thread. No assignments are loaded.</para>
        /// <para>Runs on the wrapper's constructing COM thread under one current Load operation lease spanning
        /// input enumeration, validation, native inventory/membership checks and metadata qualification.
        /// Reacquire wrapper.Load after RefreshComObjects. Disposed, stale/manual-noncurrent, other-thread
        /// and reentrant Root/Load/Output/refresh/disposal calls are rejected before native access.
        /// Raw calls, other wrappers and external UI are not coordinated. Each native inventory and supplied
        /// sequence is limited to 100,000 entries, including duplicate inputs before deduplication.
        /// No worker-thread COM, automatic hydration, activation, analysis, unit conversion, save, retry
        /// or rollback is introduced. Synchronous native calls may block; failures preserve their original
        /// exception/HRESULT. Sequential metadata observations are not an atomic model snapshot.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="loadCasesIds"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Any element of <paramref name="loadCasesIds"/> is not positive.</exception>
        /// <exception cref="InvalidOperationException">OpenSTAAD returns malformed metadata or reports a type lookup failure.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The underlying COM operation fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The installed Load interface lacks a required signature.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The captured binding/thread/operation is invalid or a native inventory exceeds 100,000 cases.</exception>
        /// <exception cref="ArgumentException">A requested ID sequence contains more than 100,000 entries, including duplicates.</exception>
        /// <example>
        /// With a connected IOSLoad named load and existing reference cases:
        /// <code>
        /// var cases = wrapper.Load.GetReferenceLoadCasesFromIds(new[] { 17, 41, 17 });
        /// foreach (var lc in cases) Console.WriteLine(lc.Id + ": " + lc.Title);
        /// </code>
        /// </example>
        public List<ILoadCase> GetReferenceLoadCasesFromIds(IEnumerable<int> loadCasesIds) => Wrapper.UseLoadBinding(this, wrapper => LoadCaseMetadataReader.ReadReference(wrapper.RawLoad, loadCasesIds));

        /// <summary>Reads metadata for one existing load combination, after verifying its membership.</summary>
        /// <param name="lcId">Positive STAAD load combination number in the connected model.
        /// Zero (the native active-case shortcut) and negative IDs are rejected before COM access.</param>
        /// <returns>A new, non-null <see cref="LoadCase"/> with the requested Id, preserved Title,
        /// CaseType of LoadCombination and Type of None. No factors or assignments are loaded.</returns>
        /// <remarks>
        /// <para>Reads and validates GetLoadCombinationCaseCount and GetLoadCombinationCaseNumbers
        /// before calling GetLoadCaseTitle only for the requested combination. An ID absent from the
        /// combination list throws, including an ID belonging only to a primary or reference case.
        /// An empty combination list throws without reading a title. This method enumerates combination
        /// IDs on each call; use GetAllLoadCombinationCases when reading many combinations.</para>
        /// <para>Combinations have no engineering LoadType category: Type is always None (23) and
        /// GetLoadType is not called. The title must be a string; whitespace, Unicode, empty strings
        /// and literal "NONE" are preserved. Nonpositive/duplicate IDs, malformed arrays or counts,
        /// native errors and non-string titles throw. Missing combinations are not returned as null.</para>
        /// <para>No case is activated and the active case/model assignments are unchanged. Each call
        /// returns an independent metadata object. Use a connected, undisposed wrapper and serialize
        /// shared-session access/model edits on the appropriate COM thread. Membership and title reads
        /// are not an atomic snapshot. Editing the result does not write to STAAD; remove it from any
        /// HashSet before changing Id, CaseType or Type, or rebuild the set afterward.</para>
        /// <para>Runs on the wrapper's constructing COM thread under one current Load operation lease spanning
        /// input enumeration, validation, native inventory/membership checks and metadata qualification.
        /// Reacquire wrapper.Load after RefreshComObjects. Disposed, stale/manual-noncurrent, other-thread
        /// and reentrant Root/Load/Output/refresh/disposal calls are rejected before native access.
        /// Raw calls, other wrappers and external UI are not coordinated. Each native inventory and supplied
        /// sequence is limited to 100,000 entries, including duplicate inputs before deduplication.
        /// No worker-thread COM, automatic hydration, activation, analysis, unit conversion, save, retry
        /// or rollback is introduced. Synchronous native calls may block; failures preserve their original
        /// exception/HRESULT. Sequential metadata observations are not an atomic model snapshot.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="lcId"/> is not positive.</exception>
        /// <exception cref="InvalidOperationException">The ID is absent from the combination list, or OpenSTAAD reports failure or malformed metadata.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The underlying COM operation fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The installed Load interface lacks a required signature.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The captured binding/thread/operation is invalid or a native inventory exceeds 100,000 cases.</exception>
        /// <example>
        /// With a connected IOSLoad named load and an existing combination:
        /// <code>
        /// var lc = wrapper.Load.GetLoadCombinationCaseFromId(lcId: 201);
        /// Console.WriteLine(lc.Id + ": " + lc.Title);
        /// </code>
        /// </example>
        public ILoadCase GetLoadCombinationCaseFromId(int lcId) => Wrapper.UseLoadBinding(this, wrapper => LoadCaseMetadataReader.ReadCombination(wrapper.RawLoad, lcId));

        /// <summary>Reads metadata for a distinct set of existing load combination IDs.</summary>
        /// <param name="lcIds">Non-null sequence of positive STAAD combination numbers.
        /// Input is enumerated once and every ID is validated before any COM access. Duplicate IDs
        /// are collapsed; output order is unspecified.</param>
        /// <returns>A fresh, non-null HashSet exposed as IEnumerable, containing one new
        /// <see cref="LoadCase"/> per distinct requested ID. CaseType is LoadCombination and Type
        /// is None. An empty input returns a fresh empty set without contacting OpenSTAAD.</returns>
        /// <remarks>
        /// <para>This operation is eager. It snapshots input, reads and validates the combination
        /// ID list once, and checks every requested ID for membership before reading any title.
        /// A missing or primary-only ID throws; no entries are silently skipped and no partial
        /// set is returned. Titles are read once per distinct requested ID. No factors,
        /// constituent cases, assignments or engineering type categories are loaded.</para>
        /// <para>Native counts, number returns and arrays use the same strict validation as
        /// GetAllLoadCombinationCases. Titles retain whitespace, Unicode, empty text and literal
        /// "NONE"; non-string results throw. Input-enumerator, COM and binding failures propagate.
        /// Re-enumerating the returned set performs no COM reads; call again to refresh metadata.</para>
        /// <para>No case is activated or model data changed. Use a connected, undisposed wrapper
        /// and serialize shared-session operations/model edits on the appropriate COM thread.
        /// Membership and titles are not an atomic snapshot. Results are independent of input,
        /// native buffers and previous calls. Remove an object from any HashSet before changing
        /// its Id, CaseType or Type, or rebuild the set afterward to preserve hash consistency.</para>
        /// <para>Runs on the wrapper's constructing COM thread under one current Load operation lease spanning
        /// input enumeration, validation, native inventory/membership checks and metadata qualification.
        /// Reacquire wrapper.Load after RefreshComObjects. Disposed, stale/manual-noncurrent, other-thread
        /// and reentrant Root/Load/Output/refresh/disposal calls are rejected before native access.
        /// Raw calls, other wrappers and external UI are not coordinated. Each native inventory and supplied
        /// sequence is limited to 100,000 entries, including duplicate inputs before deduplication.
        /// No worker-thread COM, automatic hydration, activation, analysis, unit conversion, save, retry
        /// or rollback is introduced. Synchronous native calls may block; failures preserve their original
        /// exception/HRESULT. Sequential metadata observations are not an atomic model snapshot.</para>
        /// </remarks>
        /// <exception cref="ArgumentNullException"><paramref name="lcIds"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Any element of <paramref name="lcIds"/> is not positive.</exception>
        /// <exception cref="InvalidOperationException">A requested ID is absent or native data is malformed/inconsistent.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The underlying COM operation fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The installed Load interface lacks a required signature.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The captured binding/thread/operation is invalid or a native inventory exceeds 100,000 cases.</exception>
        /// <exception cref="ArgumentException">A requested ID sequence contains more than 100,000 entries, including duplicates.</exception>
        /// <example>
        /// With a connected IOSLoad named load and existing combinations:
        /// <code>
        /// var combinations = wrapper.Load.GetLoadCombinationCasesFromIds(new[] { 201, 301, 201 });
        /// foreach (var lc in combinations) Console.WriteLine(lc.Id + ": " + lc.Title);
        /// </code>
        /// </example>
        public IEnumerable<ILoadCase> GetLoadCombinationCasesFromIds(IEnumerable<int> lcIds) => Wrapper.UseLoadBinding(this, wrapper => LoadCaseMetadataReader.ReadCombinations(wrapper.RawLoad, lcIds));

        /// <summary>Reads metadata for every existing load combination in the connected model.</summary>
        /// <returns>A fresh, non-null HashSet of new <see cref="LoadCase"/> metadata objects, with
        /// positive Id, preserved Title, CaseType of LoadCombination and Type of None.
        /// A successful zero count returns a fresh empty set. Iteration order is unspecified.</returns>
        /// <remarks>
        /// <para>Reads GetLoadCombinationCaseCount and GetLoadCombinationCaseNumbers, then
        /// GetLoadCaseTitle for each validated ID. Number retrieval accepts Boolean true or an
        /// integral return matching the separate count; false and mismatched integral counts fail.
        /// A Boolean success requires a matching count read again before titles are retrieved.
        /// True is never converted to integer one. Numeric zero is not success for a nonempty inventory.
        /// IDs must be positive and unique
        /// in a one-dimensional Int32 array of exactly the expected length. Nonzero bounds are supported.</para>
        /// <para>Combinations have no engineering LoadType classification, so Type is always None (23);
        /// GetLoadType is not called. Titles preserve whitespace, Unicode, empty text and literal "NONE".
        /// No combination factors, constituent cases, assignments or analysis results are loaded.</para>
        /// <para>No case is activated and no model data is changed. Negative/malformed counts, native
        /// errors, inconsistent counts, invalid ID arrays and non-string titles throw instead of returning
        /// partial results. Returned objects are independent of native arrays and previous calls.</para>
        /// <para>Use a connected, undisposed wrapper and serialize shared-session operations/model edits
        /// on the appropriate COM thread. This is not an atomic snapshot. LoadCase hashing uses Id,
        /// CaseType and Type; remove objects from a HashSet before changing those fields or rebuild it.</para>
        /// <para>Runs on the wrapper's constructing COM thread under one current Load operation lease spanning
        /// input enumeration, validation, native inventory/membership checks and metadata qualification.
        /// Reacquire wrapper.Load after RefreshComObjects. Disposed, stale/manual-noncurrent, other-thread
        /// and reentrant Root/Load/Output/refresh/disposal calls are rejected before native access.
        /// Raw calls, other wrappers and external UI are not coordinated. Each native inventory and supplied
        /// sequence is limited to 100,000 entries, including duplicate inputs before deduplication.
        /// No worker-thread COM, automatic hydration, activation, analysis, unit conversion, save, retry
        /// or rollback is introduced. Synchronous native calls may block; failures preserve their original
        /// exception/HRESULT. Sequential metadata observations are not an atomic model snapshot.</para>
        /// </remarks>
        /// <exception cref="InvalidOperationException">OpenSTAAD reports failure or returns inconsistent or malformed metadata.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The underlying COM operation fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The installed Load interface lacks a required signature.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The captured binding/thread/operation is invalid or a native inventory exceeds 100,000 cases.</exception>
        /// <example>
        /// With a connected IOSLoad named load:
        /// <code>
        /// var combinations = wrapper.Load.GetAllLoadCombinationCases();
        /// foreach (var lc in combinations) Console.WriteLine(lc.Id + ": " + lc.Title);
        /// </code>
        /// </example>
        public HashSet<ILoadCase> GetAllLoadCombinationCases() => Wrapper.UseLoadBinding(this, wrapper => LoadCaseMetadataReader.ReadAllCombinations(wrapper.RawLoad));

        /// <summary>Reads all case metadata for one supported load case family.</summary>
        /// <param name="loadCaseType">PrimaryLoad (the default), ReferenceLoad or LoadCombination.
        /// RepeatLoad and undefined enum values are rejected before COM access.</param>
        /// <returns>A fresh, non-null HashSet exposed as IEnumerable, with new <see cref="LoadCase"/>
        /// metadata objects for the selected family. Zero native count returns a fresh empty set.
        /// Iteration order is unspecified; combination Type is None and other types are validated.</returns>
        /// <remarks>
        /// <para>Delegates to GetAllPrimaryLoadCases, GetAllReferenceLoadCases or
        /// GetAllLoadCombinationCases. Each family retains its strict count, number, array and
        /// title validation; primary/reference engineering types use their own native APIs.
        /// No families are merged. Repeat-load discovery is not implemented.</para>
        /// <para>The read is eager: all native metadata calls finish before returning, and
        /// re-enumerating the result makes no COM calls. Failures throw instead of returning a
        /// partial set. No case is activated and no assignments or model data are changed.
        /// Factors, constituent cases and analysis results are not loaded.</para>
        /// <para>Use a connected, undisposed wrapper and serialize shared-session operations
        /// and model edits on the appropriate COM thread. This is not an atomic snapshot.
        /// Returned objects are independent of earlier calls; editing them does not write to
        /// STAAD. Remove objects from HashSets before changing Id, CaseType or Type, or rebuild
        /// the set afterward because those fields determine LoadCase equality and hashing.</para>
        /// <para>Runs on the wrapper's constructing COM thread under one current Load operation lease spanning
        /// input enumeration, validation, native inventory/membership checks and metadata qualification.
        /// Reacquire wrapper.Load after RefreshComObjects. Disposed, stale/manual-noncurrent, other-thread
        /// and reentrant Root/Load/Output/refresh/disposal calls are rejected before native access.
        /// Raw calls, other wrappers and external UI are not coordinated. Each native inventory and supplied
        /// sequence is limited to 100,000 entries, including duplicate inputs before deduplication.
        /// No worker-thread COM, automatic hydration, activation, analysis, unit conversion, save, retry
        /// or rollback is introduced. Synchronous native calls may block; failures preserve their original
        /// exception/HRESULT. Sequential metadata observations are not an atomic model snapshot.</para>
        /// </remarks>
        /// <exception cref="NotSupportedException"><paramref name="loadCaseType"/> is RepeatLoad or undefined.</exception>
        /// <exception cref="InvalidOperationException">OpenSTAAD reports failure or returns malformed/inconsistent metadata.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The underlying COM operation fails.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The installed Load interface lacks a required signature.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The captured binding/thread/operation is invalid or a native inventory exceeds 100,000 cases.</exception>
        /// <example>
        /// With a connected IOSLoad named load:
        /// <code>
        /// var primaryCases = wrapper.Load.GetAllLoadCasesOfType();
        /// var referenceCases = wrapper.Load.GetAllLoadCasesOfType(StaadPro.Interop.Core.Enums.LoadCaseType.ReferenceLoad);
        /// foreach (var lc in referenceCases) Console.WriteLine(lc.Id + ": " + lc.Title);
        /// </code>
        /// </example>
        public IEnumerable<ILoadCase> GetAllLoadCasesOfType(LoadCaseType loadCaseType = LoadCaseType.PrimaryLoad) => Wrapper.UseLoadBinding(this, wrapper => LoadCaseMetadataReader.ReadAllOfType(wrapper.RawLoad, loadCaseType));

        /// <summary>Finds one case by ID within a fully read load-case family.</summary>
        /// <param name="lcId">Positive case number. A positive number may be absent from the selected family.</param>
        /// <param name="loadCaseType">PrimaryLoad, ReferenceLoad or LoadCombination. RepeatLoad and undefined values throw NotSupportedException before native access. No optional default is supplied.</param>
        /// <returns>A new LoadCase exposed as ILoadCase when the ID belongs to the selected family, otherwise null. An empty family returns null. Combination Type is None; primary/reference types are validated.</returns>
        /// <remarks><para>Reads the entire selected family through the shared inventory/metadata reader before looking for the ID, preserving family-wide validation. Malformed metadata for another case still throws. Primary/reference IDs may overlap, so only the requested family is searched. Use the existing family-specific single-ID methods when their direct-request behavior fits the operation.</para>
        /// <para>Runs eagerly on the wrapper's constructing COM thread under one current Load operation lease, including input enumeration, validation, native dispatch and result qualification. Reacquire wrapper.Load after RefreshComObjects. Disposed wrappers throw ObjectDisposedException; stale/manual-noncurrent bindings, other threads and reentrant Root/Load/Output/refresh/disposal calls are rejected before native access. Raw calls, other wrappers and external UI are not coordinated. Calls can block and native exceptions/HRESULTs propagate without a partial result. Sequential observations do not form an atomic model snapshot.</para>
        /// <para>Reads metadata only. Editing returned objects does not update STAAD. No case activation, selection, assignment/factor hydration, analysis, save, conversion or retry occurs. Native inventories and supplied ID sequences are bounded to 100,000 entries. Results own their storage and contain independent detached metadata objects. Coordinate model edits with the owning COM thread.</para></remarks>
        /// <exception cref="ArgumentOutOfRangeException">lcId is not positive.</exception>
        /// <exception cref="InvalidOperationException">The binding/thread/operation is invalid, native status/count/arrays/metadata are malformed, or a supported inventory exceeds the managed bound.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">An original native failure propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected native Load lacks a required signature.</exception>
        /// <exception cref="NotSupportedException">loadCaseType is RepeatLoad or undefined.</exception>
        /// <example><code>
        /// var item = wrapper.Load.GetLoadCase(7, StaadPro.Interop.Core.Enums.LoadCaseType.PrimaryLoad);
        /// if (item != null) Console.WriteLine(item.Title);
        /// </code></example>
        public ILoadCase GetLoadCase(int lcId, LoadCaseType loadCaseType) => Wrapper.UseLoadBinding(this, wrapper => LoadCaseMetadataReader.Find(wrapper.RawLoad, lcId, loadCaseType));

        /// <summary>Reads existing cases within an inclusive ID range in one load-case family.</summary>
        /// <param name="fromId">Positive lower case number, included in the range.</param>
        /// <param name="toId">Positive upper case number, included in the range and at least fromId.</param>
        /// <param name="loadCaseType">PrimaryLoad, ReferenceLoad or LoadCombination. RepeatLoad and undefined values throw NotSupportedException before native access. No optional default is supplied.</param>
        /// <returns>A fresh List exposed as IEnumerable containing one new metadata record per matching existing ID. No matches returns an empty list. Result order is unspecified.</returns>
        /// <remarks><para>Validates both bounds, reads the entire family eagerly and then filters. Equal bounds select at most one case. Reversed bounds throw. Does not enumerate the integers between bounds, synthesize absent IDs or sort records. Native/malformed metadata failures propagate even for cases outside the range. Re-enumerating the returned collection makes no native calls.</para>
        /// <para>Runs eagerly on the wrapper's constructing COM thread under one current Load operation lease, including input enumeration, validation, native dispatch and result qualification. Reacquire wrapper.Load after RefreshComObjects. Disposed wrappers throw ObjectDisposedException; stale/manual-noncurrent bindings, other threads and reentrant Root/Load/Output/refresh/disposal calls are rejected before native access. Raw calls, other wrappers and external UI are not coordinated. Calls can block and native exceptions/HRESULTs propagate without a partial result. Sequential observations do not form an atomic model snapshot.</para>
        /// <para>Reads metadata only. Editing returned objects does not update STAAD. No case activation, selection, assignment/factor hydration, analysis, save, conversion or retry occurs. Native inventories and supplied ID sequences are bounded to 100,000 entries. Results own their storage and contain independent detached metadata objects. Coordinate model edits with the owning COM thread.</para></remarks>
        /// <exception cref="ArgumentOutOfRangeException">fromId or toId is not positive.</exception>
        /// <exception cref="ArgumentException">toId is less than fromId.</exception>
        /// <exception cref="InvalidOperationException">The binding/thread/operation is invalid, native status/count/arrays/metadata are malformed, or a supported inventory exceeds the managed bound.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">An original native failure propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected native Load lacks a required signature.</exception>
        /// <exception cref="NotSupportedException">loadCaseType is RepeatLoad or undefined.</exception>
        /// <example><code>
        /// var cases = wrapper.Load.GetLoadCases(1, int.MaxValue, StaadPro.Interop.Core.Enums.LoadCaseType.PrimaryLoad);
        /// foreach (var item in cases) Console.WriteLine(item.Id);
        /// </code></example>
        public IEnumerable<ILoadCase> GetLoadCases(int fromId, int toId, LoadCaseType loadCaseType) => Wrapper.UseLoadBinding(this, wrapper => LoadCaseMetadataReader.ReadRange(wrapper.RawLoad, fromId, toId, loadCaseType));

        /// <summary>Filters one family's complete metadata by a supplied set of requested IDs.</summary>
        /// <param name="loadCasesIds">Non-null positive case numbers, enumerated once and fully validated before native access. At most 100,000 entries including duplicates. Repetitions collapse; input order does not determine result order. Missing IDs are omitted.</param>
        /// <param name="loadCaseType">PrimaryLoad, ReferenceLoad or LoadCombination. RepeatLoad and undefined values throw NotSupportedException before native access. No optional default is supplied. The family is validated even for empty input.</param>
        /// <returns>A fresh List exposed as IEnumerable containing one independent record for each existing matching ID in the selected family. Empty input or no matches returns an empty list. Iteration order is unspecified.</returns>
        /// <remarks><para>Captures the ID sequence once under the operation lease. Empty valid input returns without native calls. Otherwise reads the entire family before filtering, including metadata for unrequested cases. Such metadata failures propagate. Input/enumerator failures occur before native access. Unlike primary/reference direct-request lists, repetitions do not produce multiple records. Unlike combination direct requests, missing IDs are omitted after a successful inventory read.</para>
        /// <para>Runs eagerly on the wrapper's constructing COM thread under one current Load operation lease, including input enumeration, validation, native dispatch and result qualification. Reacquire wrapper.Load after RefreshComObjects. Disposed wrappers throw ObjectDisposedException; stale/manual-noncurrent bindings, other threads and reentrant Root/Load/Output/refresh/disposal calls are rejected before native access. Raw calls, other wrappers and external UI are not coordinated. Calls can block and native exceptions/HRESULTs propagate without a partial result. Sequential observations do not form an atomic model snapshot.</para>
        /// <para>Reads metadata only. Editing returned objects does not update STAAD. No case activation, selection, assignment/factor hydration, analysis, save, conversion or retry occurs. Native inventories and supplied ID sequences are bounded to 100,000 entries. Results own their storage and contain independent detached metadata objects. Coordinate model edits with the owning COM thread.</para></remarks>
        /// <exception cref="ArgumentNullException">loadCasesIds is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">A requested ID is not positive.</exception>
        /// <exception cref="ArgumentException">More than 100,000 input entries are supplied.</exception>
        /// <exception cref="InvalidOperationException">The binding/thread/operation is invalid, native status/count/arrays/metadata are malformed, or a supported inventory exceeds the managed bound.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">An original native failure propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected native Load lacks a required signature.</exception>
        /// <exception cref="NotSupportedException">loadCaseType is RepeatLoad or undefined.</exception>
        /// <example><code>
        /// var cases = wrapper.Load.GetLoadCasesFromIds(new[] { 7, 3, 7 }, StaadPro.Interop.Core.Enums.LoadCaseType.PrimaryLoad);
        /// foreach (var item in cases) Console.WriteLine(item.Id);
        /// </code></example>
        public IEnumerable<ILoadCase> GetLoadCasesFromIds(IEnumerable<int> loadCasesIds, LoadCaseType loadCaseType) => Wrapper.UseLoadBinding(this, wrapper => LoadCaseMetadataReader.Filter(wrapper.RawLoad, loadCasesIds, loadCaseType));

        /// <summary>Reads all metadata for a supported family into an owned editable list.</summary>
        /// <param name="loadCaseType">PrimaryLoad, ReferenceLoad or LoadCombination. RepeatLoad and undefined values throw NotSupportedException before native access. No optional default is supplied.</param>
        /// <returns>A fresh non-null List of new metadata records from exactly the requested family. Zero inventory count returns an empty list. Order is unspecified. Combination Type is None.</returns>
        /// <remarks><para>Uses the same qualified inventory and metadata path as GetAllLoadCasesOfType, then copies the set into a list. All reads finish before return; enumeration and subsequent list edits make no native calls. The list and records are independent of earlier queries. Primary/reference IDs and titles/types come from their own family APIs.</para>
        /// <para>Runs eagerly on the wrapper's constructing COM thread under one current Load operation lease, including input enumeration, validation, native dispatch and result qualification. Reacquire wrapper.Load after RefreshComObjects. Disposed wrappers throw ObjectDisposedException; stale/manual-noncurrent bindings, other threads and reentrant Root/Load/Output/refresh/disposal calls are rejected before native access. Raw calls, other wrappers and external UI are not coordinated. Calls can block and native exceptions/HRESULTs propagate without a partial result. Sequential observations do not form an atomic model snapshot.</para>
        /// <para>Reads metadata only. Editing returned objects does not update STAAD. No case activation, selection, assignment/factor hydration, analysis, save, conversion or retry occurs. Native inventories and supplied ID sequences are bounded to 100,000 entries. Results own their storage and contain independent detached metadata objects. Coordinate model edits with the owning COM thread.</para></remarks>
        /// <exception cref="InvalidOperationException">The binding/thread/operation is invalid, native status/count/arrays/metadata are malformed, or a supported inventory exceeds the managed bound.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">An original native failure propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected native Load lacks a required signature.</exception>
        /// <exception cref="NotSupportedException">loadCaseType is RepeatLoad or undefined.</exception>
        /// <example><code>
        /// var cases = wrapper.Load.GetLoadCasesOfType(StaadPro.Interop.Core.Enums.LoadCaseType.ReferenceLoad);
        /// Console.WriteLine(cases.Count);
        /// </code></example>
        public List<ILoadCase> GetLoadCasesOfType(LoadCaseType loadCaseType) => Wrapper.UseLoadBinding(this, wrapper => new List<ILoadCase>(LoadCaseMetadataReader.ReadAllOfType(wrapper.RawLoad, loadCaseType)));

        /// <summary>Reads the positive identifiers of all load envelopes in the connected model.</summary>
        /// <returns>A fresh HashSet of distinct positive envelope IDs. A successful zero count returns an empty set. Ordering is unspecified; these IDs identify envelopes, not load cases.</returns>
        /// <remarks><para>Calls GetEnvelopeCount and validates an integral count between zero and 100,000. Zero skips ID retrieval. Otherwise allocates an unwritten Int32 sentinel buffer and calls GetEnvelopeIDs once. Its documented long return must be integer 1 for success. Boolean true, an array count, zero, negative and unsupported scalar values fail. Every ID must be written, positive and unique in an exact-length rank-one Int32 array; replacements and nonzero lower bounds are accepted. Rechecks GetEnvelopeCount after buffer qualification and throws if it changed.</para>
        /// <para>The original source's empty-inventory null is represented by a fresh empty set. Native failures and malformed buffers throw. The returned set is independent of native buffers and earlier calls. Envelope types, member case IDs and factors are not retrieved. No new data model is required.</para>
        /// <para>Runs eagerly on the wrapper's constructing COM thread under one current Load operation lease, including input enumeration, validation, native dispatch and result qualification. Reacquire wrapper.Load after RefreshComObjects. Disposed wrappers throw ObjectDisposedException; stale/manual-noncurrent bindings, other threads and reentrant Root/Load/Output/refresh/disposal calls are rejected before native access. Raw calls, other wrappers and external UI are not coordinated. Calls can block and native exceptions/HRESULTs propagate without a partial result. Sequential observations do not form an atomic model snapshot.</para>
        /// <para>Reads metadata only. Editing returned objects does not update STAAD. No case activation, selection, assignment/factor hydration, analysis, save, conversion or retry occurs. Native inventories and supplied ID sequences are bounded to 100,000 entries. Results own their storage and contain independent detached metadata objects. Coordinate model edits with the owning COM thread.</para></remarks>
        /// <exception cref="InvalidOperationException">The binding/thread/operation is invalid, native status/count/arrays/metadata are malformed, or a supported inventory exceeds the managed bound.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">An original native failure propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The connected native Load lacks a required signature.</exception>
        /// <example><code>
        /// foreach (int id in wrapper.Load.GetEnvelopeIds()) Console.WriteLine("Envelope " + id);
        /// </code></example>
        public HashSet<int> GetEnvelopeIds() => Wrapper.UseLoadBinding(this, wrapper => LoadCaseMetadataReader.ReadEnvelopes(wrapper.RawLoad));

        /// <summary>Reads one load envelope's classification, reported membership count and member case IDs.</summary>
        /// <param name="envId">Positive native envelope ID. It is distinct from a load-case ID; no envelope enumeration is performed by this direct query.</param>
        /// <returns>A new editable LoadEnvelopeDetail with the requested identity, a validated LoadEnvelopType code 0 through 6, a bounded count and a newly owned non-null set of unique positive case IDs. A valid zero-member envelope returns an empty set.</returns>
        /// <remarks><para>Calls GetLoadEnvelopeDetails with unwritten Int32 type/count sentinels and requires integer 1 success. Count must be between zero and 100,000. Positive counts trigger GetLoadListfromLoadEnvelope with a sentinel buffer and integer 1 success. Arrays must have one dimension, exact length and Int32 elements; every ID must be written, positive and unique. Replaced buffers and nonzero lower bounds are accepted. Rechecks type/count after a positive membership fetch and throws if either changed. Zero skips membership retrieval and the recheck.</para>
        /// <para>Missing positive IDs and native failures throw. The method does not resolve case titles, factors, analysis results or envelope extrema. Editing returned metadata does not update STAAD. Set edits do not synchronize LoadCasesCount or raise notifications; membership order is unspecified.</para>
        /// <para>Runs on the wrapper constructing COM thread under one current-binding lease covering input validation, every native call and output qualification. Reacquire the adapter after RefreshComObjects. Disposed, stale/manual-noncurrent, other-thread and reentrant Root/Load/Output/refresh/disposal operations fail before native access. Calls may block and original native exceptions/HRESULTs propagate. Raw objects, other wrappers and external UI are outside the guard. Sequential observations are not atomic.</para>
        /// <para>No analysis, case activation, selection, save, unit conversion, retry or native mutation is performed. Coordinate model edits and shared-session access on the owning thread.</para></remarks>
        /// <exception cref="ArgumentOutOfRangeException">envId is not positive.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding/thread/operation is invalid or native data is malformed, unwritten, inconsistent or outside the documented bounds.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native failure propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// var envelope = wrapper.Load.GetLoadEnvelopeDetail(9);
        /// Console.WriteLine(envelope.EnvelopType + ": " + envelope.LoadCasesCount);
        /// foreach (int id in envelope.LoadCaseIds) Console.WriteLine(id);
        /// </code></example>
        public ILoadEnvelopeDetail GetLoadEnvelopeDetail(int envId) => Wrapper.UseLoadBinding(this, wrapper => LoadDefinitionReader.ReadEnvelope(wrapper.RawLoad, envId));

        /// <summary>Eagerly reads classification and membership metadata for all load envelopes.</summary>
        /// <returns>A fresh non-null HashSet of independent LoadEnvelopeDetail records and independently owned membership sets. An envelope-free inventory returns an empty set. Set order is unspecified.</returns>
        /// <remarks><para>Uses the qualified GetEnvelopeIds inventory path, then the same detail path as GetLoadEnvelopeDetail for every discovered ID. Zero envelope count skips details. Each count and the sum of memberships across this query are limited to 100,000. The remaining aggregate budget is checked after reading each detail count and before allocating or fetching its membership array. Empty envelopes are retained. Any invalid response or failure throws before a result is returned.</para>
        /// <para>Records and their sets are independent of native buffers and earlier calls. No partial set is returned. Classification/count rechecks can detect some concurrent edits but cannot make the sequence an atomic model snapshot. Model property edits raise managed notifications; changes within membership sets do not update stored counts or STAAD.</para>
        /// <para>Runs on the wrapper constructing COM thread under one current-binding lease covering input validation, every native call and output qualification. Reacquire the adapter after RefreshComObjects. Disposed, stale/manual-noncurrent, other-thread and reentrant Root/Load/Output/refresh/disposal operations fail before native access. Calls may block and original native exceptions/HRESULTs propagate. Raw objects, other wrappers and external UI are outside the guard. Sequential observations are not atomic.</para>
        /// <para>No analysis, case activation, selection, save, unit conversion, retry or native mutation is performed. Coordinate model edits and shared-session access on the owning thread.</para></remarks>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding/thread/operation is invalid or native data is malformed, unwritten, inconsistent or outside the documented bounds.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native failure propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// foreach (var envelope in wrapper.Load.GetAllLoadEnvelopeDetails())
        ///     Console.WriteLine(envelope.Id + ": " + envelope.LoadCasesCount);
        /// </code></example>
        public HashSet<ILoadEnvelopeDetail> GetAllLoadEnvelopeDetails() => Wrapper.UseLoadBinding(this, wrapper => LoadDefinitionReader.ReadAllEnvelopes(wrapper.RawLoad));

        /// <summary>Reads an ordinary load combination and its dimensionless primary-case coefficients.</summary>
        /// <param name="id">Positive native combination ID. Positive pair counts also require membership in the qualified combination inventory.</param>
        /// <returns>A fresh StaadLoadCombination with literal title and an independent dictionary of new primary-case metadata to finite signed coefficients. Returns null when the qualified pair count is zero, preserving the empty lookup behavior.</returns>
        /// <remarks><para>Reads GetNoOfLoadAndFactorPairsForCombination first and requires an integral count from zero to 100,000. Zero skips title, inventories and factor retrieval. Positive counts qualify combination identity/title, initialize ID and Double factor buffers, then call GetLoadAndFactorForCombination once. Its Boolean or integral zero/one success must be true/one. IDs must be written, positive and unique. Factors must be written finite Double values; negative and zero coefficients are preserved. Replacement/nonzero-bound arrays are supported.</para>
        /// <para>The factor buffer has one extra NaN sentinel slot because native SRSS retrieval may return an overall multiplier there. An exact pair-count replacement array is also accepted. A written overall slot throws NotSupportedException because StaadLoadCombination has no field for that multiplier. It is never silently discarded. This API returns ordinary coefficients and does not compute combinations or envelopes.</para>
        /// <para>After validating arrays, rechecks the pair count, reads the complete primary metadata inventory once and resolves every source ID. Missing primary IDs or malformed metadata for any primary case throw. The query does not infer reference/repeat or nested-combination semantics. Dictionary keys use LoadCase equality; remove/reinsert a key before editing Id, CaseType or Type. Title is excluded from key equality. Managed edits do not write to STAAD.</para>
        /// <para>Runs on the wrapper constructing COM thread under one current-binding lease covering input validation, every native call and output qualification. Reacquire the adapter after RefreshComObjects. Disposed, stale/manual-noncurrent, other-thread and reentrant Root/Load/Output/refresh/disposal operations fail before native access. Calls may block and original native exceptions/HRESULTs propagate. Raw objects, other wrappers and external UI are outside the guard. Sequential observations are not atomic.</para>
        /// <para>No analysis, case activation, selection, save, unit conversion, retry or native mutation is performed. Coordinate model edits and shared-session access on the owning thread.</para></remarks>
        /// <exception cref="ArgumentOutOfRangeException">id is not positive.</exception>
        /// <exception cref="NotSupportedException">The native factor array contains a written SRSS overall multiplier which the result model cannot represent.</exception>
        /// <exception cref="ObjectDisposedException">The owning wrapper is disposed.</exception>
        /// <exception cref="InvalidOperationException">The binding/thread/operation is invalid or native data is malformed, unwritten, inconsistent or outside the documented bounds.</exception>
        /// <exception cref="System.Runtime.InteropServices.COMException">The original native failure propagates.</exception>
        /// <exception cref="Microsoft.CSharp.RuntimeBinder.RuntimeBinderException">The native binding lacks a required signature.</exception>
        /// <example><code>
        /// var combination = wrapper.Load.GetLoadCombination(201);
        /// if (combination != null)
        ///     foreach (var pair in combination.Factors)
        ///         Console.WriteLine(pair.Key.Id + ": " + pair.Value);
        /// </code></example>
        public StaadLoadCombination GetLoadCombination(int id) => Wrapper.UseLoadBinding(this, wrapper => LoadDefinitionReader.ReadCombination(wrapper.RawLoad, id));

    }
}
