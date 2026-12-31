using System;
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Models.Loads.Seismic;

namespace StaadPro.Interop.Core.Tests.Adapters;

[TestFixture, Apartment(ApartmentState.STA)]
public sealed class SpectrumArraysAndDirectAnalysisTests
{
    [Test]
    public void NativePacketsPreserveArraySpectrumAndDirectAnalysisContracts() =>
        SingleLoadAssignmentFixture.VerifySpectrumArraysAndDirectAnalysis();

    [Test]
    public void BeamAndFlexRequestsShareTheDirectAnalysisDispatch() =>
        SingleLoadAssignmentFixture.VerifyDirectAnalysisBeamsAndFlex();

    [Test]
    public void BeamAndFlexRequestsValidateInputsBeforeWriting()
    {
        var native = new SingleLoadAssignmentNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        var load = wrapper.Load;

        Assert.That(Assert.Throws<ArgumentNullException>(() =>
            load.AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType.Axial, members: null)).ParamName,
            Is.EqualTo("members"));
        Assert.That(Assert.Throws<ArgumentException>(() =>
            load.AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType.Axial, members: new Beam[] { null })).ParamName,
            Is.EqualTo("members"));
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            load.AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType.Axial, [new Beam()])).ParamName,
            Is.EqualTo("members"));
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            load.AddDirectAnalysisFlexParameter(double.PositiveInfinity, [21])).ParamName,
            Is.EqualTo("flexFactor"));
        Assert.That(native.Writes, Is.Zero);
    }

    [Test]
    public void AxialAndTypedRequestsPreserveNativePacketsAndAcknowledgements() =>
        SingleLoadAssignmentFixture.VerifyDirectAnalysisAxialAndTypedRequests();

    [Test]
    public void TypedRequestRequiresAValidNonemptySelection()
    {
        var native = new SingleLoadAssignmentNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        var load = wrapper.Load;
        var request = new DirectAnalysisParameters();
        Assert.That(request.ParameterType, Is.EqualTo(DirectAnalysisParameterType.Flex));
        Assert.That(request.ParameterValue, Is.EqualTo(0.8));
        Assert.Throws<InvalidOperationException>(() => request.Validate());
        Assert.Throws<InvalidOperationException>(() => load.AddDirectAnalysisDefinitionParameter(request));
        Assert.Throws<InvalidOperationException>(() =>
            load.AddDirectAnalysisDefinitionParameter(new DirectAnalysisParameters { MemberIds = null }));
        Assert.That(Assert.Throws<ArgumentNullException>(() =>
            load.AddDirectAnalysisDefinitionParameter(null)).ParamName, Is.EqualTo("parameters"));

        request.MemberIds.Add(0);
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => request.Validate()).ParamName, Is.EqualTo("MemberIds"));
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            load.AddDirectAnalysisDefinitionParameter(request)).ParamName, Is.EqualTo("MemberIds"));

        request.MemberIds[0] = 21;
        request.ParameterType = DirectAnalysisParameterType.Axial;
        Assert.That(Assert.Throws<ArgumentException>(() =>
            load.AddDirectAnalysisDefinitionParameter(request)).ParamName, Is.EqualTo("ParameterValue"));
        request.ParameterValue = 0;
        Assert.DoesNotThrow(() => request.Validate());
        Assert.That(native.Writes, Is.Zero);
    }

    [Test]
    public void DeletesOneParameterFamilyOrTheWholeDefinition() =>
        SingleLoadAssignmentFixture.VerifyDirectAnalysisDeletion();

    [Test]
    public void RejectsUnknownDeletionParameterBeforeNativeDispatch()
    {
        var native = new SingleLoadAssignmentNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            wrapper.Load.DeleteDirectAnalysisDefinitionParameter((DirectAnalysisParameterType)1)).ParamName,
            Is.EqualTo("paramType"));
        Assert.That(native.Writes, Is.Zero);
    }

    [Test]
    public void ChecksDeletionAcknowledgementsAndRequiresTheCurrentBinding()
    {
        var native = new SingleLoadAssignmentNative { Reply = 7 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        var load = wrapper.Load;
        Assert.Throws<InvalidOperationException>(() => load.DeleteDirectAnalysisDefinition());
        native.Reply = 0;
        Assert.That(load.DeleteDirectAnalysisDefinition(), Is.False);
        wrapper.RefreshComObjects();
        Assert.Throws<InvalidOperationException>(() => load.DeleteDirectAnalysisDefinition());
        Assert.That(native.Writes, Is.EqualTo(2));
    }

    [Test]
    public void SpectrumGenerationUsesPairedArraysAndOmitsEmptyCurve()
    {
        var native = new SingleLoadAssignmentNative { Reply = (short)-1 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        Assert.That(wrapper.Load.AddResponseSpectrumLoadEx(2, 2, ["X"], [1], ["soi", "RF"], [2, 5], []), Is.True);
        Assert.That(native.SpectrumGenerationNames, Is.EqualTo(new[] { "SOI", "RF" }));
        Assert.That(native.SpectrumGenerationValues, Is.EqualTo(new[] { 2.0, 5.0 }));
        Assert.That(native.SpectrumPairs, Is.Null);

        Assert.That(wrapper.Load.AddResponseSpectrumLoadEx(0, 2, ["X"], [1], [], []), Is.True);
        Assert.That(native.SpectrumGenerationNames, Is.Null);
        Assert.That(native.SpectrumGenerationValues, Is.Null);
    }

    [Test]
    public void RejectsInvalidSpectrumArraysBeforeCallingNative()
    {
        var native = new SingleLoadAssignmentNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        var load = wrapper.Load;
        Assert.That(Assert.Throws<ArgumentNullException>(() =>
            load.AddResponseSpectrumLoadEx(0, 2, ["X"], null)).ParamName, Is.EqualTo("set1Vals"));
        Assert.That(Assert.Throws<ArgumentException>(() =>
            load.AddResponseSpectrumLoadEx(0, 2, ["X"], [1, 2])).ParamName, Is.EqualTo("set1Vals"));
        Assert.That(Assert.Throws<ArgumentException>(() =>
            load.AddResponseSpectrumLoadEx(0, 2, ["X", "x"], [1, 2])).ParamName, Is.EqualTo("set1Names"));
        Assert.That(Assert.Throws<ArgumentException>(() =>
            load.AddResponseSpectrumLoadEx(0, 2, ["X"], [1], ["SOI"])).ParamName, Is.EqualTo("set2Vals"));
        Assert.That(Assert.Throws<ArgumentException>(() =>
            load.AddResponseSpectrumLoadEx(0, 2, ["X"], [1], ["SOI"], [2], [0.1, 0.2])).ParamName, Is.EqualTo("customDataPairs"));
        Assert.That(Assert.Throws<ArgumentException>(() =>
            load.AddResponseSpectrumLoadEx(0, 2, ["X"], [1], customDataPairs: [0.1])).ParamName, Is.EqualTo("customDataPairs"));
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            load.AddResponseSpectrumLoadEx(0, 2, ["X"], [1], customDataPairs: [-0.1, 0.2])).ParamName, Is.EqualTo("customDataPairs"));
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            load.AddResponseSpectrumLoadEx(0, 7, ["X"], [1])).ParamName, Is.EqualTo("rsaCombination"));
        Assert.That(native.Writes, Is.Zero);
    }

    [Test]
    public void DirectAnalysisCapturesTheSelectionOnceAndSkipsAnEmptySelection()
    {
        var native = new SingleLoadAssignmentNative { Reply = true };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        var load = wrapper.Load;
        int iterations = 0;
        IEnumerable<int> Members()
        {
            iterations++;
            yield return 14;
            yield return 12;
        }
        Assert.That(load.AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType.Axial, Array.Empty<int>()), Is.True);
        Assert.That(native.Writes, Is.Zero);
        Assert.That(load.AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType.Axial, Members()), Is.True);
        Assert.That(iterations, Is.EqualTo(1));
        Assert.That(native.Ids, Is.EqualTo(new[] { 14, 12 }));
    }

    [Test]
    public void RejectsMalformedDirectAnalysisRequestsBeforeCallingNative()
    {
        var native = new SingleLoadAssignmentNative();
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        var load = wrapper.Load;
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            load.AddDirectAnalysisDefinitionParameter((DirectAnalysisParameterType)1, [21])).ParamName, Is.EqualTo("paramType"));
        Assert.That(Assert.Throws<ArgumentException>(() =>
            load.AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType.Axial, [21], 0.8)).ParamName, Is.EqualTo("param"));
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            load.AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType.Flex, [21], double.NaN)).ParamName, Is.EqualTo("param"));
        Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
            load.AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType.Flex, [0], 0.8)).ParamName, Is.EqualTo("memberIds"));
        Assert.That(native.Writes, Is.Zero);
    }

    [Test]
    public void RejectsANonBooleanDirectAnalysisResult()
    {
        var native = new SingleLoadAssignmentNative { Reply = 2 };
        using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
        Assert.Throws<InvalidOperationException>(() =>
            wrapper.Load.AddDirectAnalysisDefinitionParameter(DirectAnalysisParameterType.Axial, [21]));
        Assert.That(native.Writes, Is.EqualTo(1));
    }
}
