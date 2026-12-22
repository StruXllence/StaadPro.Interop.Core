using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Base;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Models.Loads.Wind;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class SingleLoadAssignmentTests
    {
        [Test]
        public void DeletesTheRequestedWindDefinitionScope() => SingleLoadAssignmentFixture.VerifyWindDeletion();

        [Test]
        public void RejectsNegativeWindDefinitionNumbersBeforeDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                wrapper.Load.DeleteWindDefinition(typeNo: -1)).ParamName, Is.EqualTo("typeNo"));
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(false)]
        [TestCase("0")]
        [TestCase(long.MaxValue)]
        public void RejectsFailedOrMalformedWindDeletionWithoutRetry(object status)
        {
            var native = new SingleLoadAssignmentNative { Reply = status };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.DeleteAllWindDefinitions());
            Assert.That(native.DeletedWindTypes, Is.EqualTo(new[] { 0 }));
            Assert.That(native.Calls, Is.EqualTo(new[] { "DeleteWindDefinition" }));
        }

        [Test]
        public void SendsWindIntensityRecordsAsOneOrderedArrayPair() =>
            SingleLoadAssignmentFixture.VerifyWindIntensityPairs();

        [Test]
        public void RejectsAnInvalidWindPairOrProfileBeforeDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;

            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => new WindIntensityPair(double.NaN, 0)).ParamName, Is.EqualTo("intensity"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => new WindIntensityPair(1, -1)).ParamName, Is.EqualTo("height"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => load.AddWindIntensity(typeNo: 0, pairs: new WindIntensityPair[1])).ParamName, Is.EqualTo("typeNo"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => load.AddWindIntensity(typeNo: 7, pairs: null)).ParamName, Is.EqualTo("pairs"));
            Assert.That(Assert.Throws<ArgumentException>(() => load.AddWindIntensity(7, Array.Empty<WindIntensityPair>())).ParamName, Is.EqualTo("pairs"));
            var tooMany = System.Linq.Enumerable.Repeat(new WindIntensityPair(1, 2), 100_001);
            Assert.That(Assert.Throws<ArgumentException>(() => load.AddWindIntensity(7, tooMany)).ParamName, Is.EqualTo("pairs"));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void SendsOneWindIntensityArrayPairAndPreservesItsStatus() =>
            SingleLoadAssignmentFixture.VerifyWindIntensityProfile();

        [Test]
        public void ValidatesTheCompleteWindIntensityProfileBeforeDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;

            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => load.AddWindIntensity(0, new[] { 1d }, new[] { 0d })).ParamName, Is.EqualTo("typeNo"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => load.AddWindIntensity(7, null, new[] { 0d })).ParamName, Is.EqualTo("intensities"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => load.AddWindIntensity(7, new[] { 1d }, null)).ParamName, Is.EqualTo("heights"));
            Assert.That(Assert.Throws<ArgumentException>(() => load.AddWindIntensity(7, Array.Empty<double>(), Array.Empty<double>())).ParamName, Is.EqualTo("intensities"));
            Assert.That(Assert.Throws<ArgumentException>(() => load.AddWindIntensity(7, new[] { 1d, 2d }, new[] { 0d })).ParamName, Is.EqualTo("heights"));
            Assert.That(Assert.Throws<ArgumentException>(() => load.AddWindIntensity(7, new[] { 1d }, new[] { 0d, 1d })).ParamName, Is.EqualTo("heights"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddWindIntensity(7, new[] { 1d, double.NaN }, new[] { 0d, 5d })).ParamName, Is.EqualTo("intensities"));
            foreach (double invalid in new[] { -1d, double.NaN, double.PositiveInfinity })
                Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                    load.AddWindIntensity(7, new[] { 1d, 2d }, new[] { 0d, invalid })).ParamName, Is.EqualTo("heights"));
            Assert.That(native.Calls, Is.Empty);

            native.Reply = true;
            Assert.Throws<InvalidOperationException>(() => load.AddWindIntensity(7, new[] { 1d }, new[] { 0d }));
            Assert.That(native.Calls, Is.EqualTo(new[] { "AddWindIntensity" }));
        }

        [Test]
        public void SendsOneNodeAndOneScalarPressureHeightPair() =>
            SingleLoadAssignmentFixture.VerifySingleWindInputs();

        [Test]
        public void RejectsInvalidSingleNodeExposureBeforeDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;

            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddWindExposure(0, 1, nodeId: 11)).ParamName, Is.EqualTo("typeNo"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddWindExposure(7, double.NaN, nodeId: 11)).ParamName, Is.EqualTo("exposureFactor"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddWindExposure(7, 1, nodeId: 0)).ParamName, Is.EqualTo("nodeId"));
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(0, 1d, 0d, "typeNo")]
        [TestCase(7, double.NaN, 0d, "intensity")]
        [TestCase(7, double.NegativeInfinity, 0d, "intensity")]
        [TestCase(7, 1d, -1d, "height")]
        [TestCase(7, 1d, double.NaN, "height")]
        [TestCase(7, 1d, double.PositiveInfinity, "height")]
        public void RejectsInvalidWindIntensityBeforeDispatch(int typeNo, double intensity, double height, string parameter)
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                wrapper.Load.AddWindIntensity(typeNo, intensity, height)).ParamName, Is.EqualTo(parameter));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void WindIntensityRejectsAMalformedNativeStatusWithoutRetry()
        {
            var native = new SingleLoadAssignmentNative { Reply = true };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddWindIntensity(7, 1, 0));
            Assert.That(native.Calls, Is.EqualTo(new[] { "AddWindIntensity" }));
        }

        [Test]
        public void AssignsWindExposureThroughBothSelections() =>
            SingleLoadAssignmentFixture.VerifyWindExposureSelections();

        [TestCase(-1d)]
        [TestCase(double.NaN)]
        [TestCase(double.PositiveInfinity)]
        public void WindExposureRejectsAnInvalidFactorBeforeDispatch(double factor)
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            var error = Assert.Throws<ArgumentOutOfRangeException>(() =>
                wrapper.Load.AddWindExposure(7, factor, new[] { 11 }));
            Assert.That(error.ParamName, Is.EqualTo("exposureFactor"));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void WindExposureValidatesAllInputsBeforeDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;

            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddWindExposure(0, 1, new[] { 11 })).ParamName, Is.EqualTo("typeNo"));
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.AddWindExposure(7, 1, nodeIds: null)).ParamName, Is.EqualTo("nodeIds"));
            Assert.Throws<ArgumentException>(() => load.AddWindExposure(7, 1, Array.Empty<int>()));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddWindExposure(7, 1, new[] { 11, 0 })).ParamName, Is.EqualTo("nodeIds"));
            Assert.Throws<ArgumentException>(() => load.AddWindExposure(7, 1, Enumerable.Repeat(11, 100_001)));
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.AddWindExposure(7, 1, nodes: null)).ParamName, Is.EqualTo("nodes"));
            Assert.Throws<ArgumentException>(() => load.AddWindExposure(7, 1, Array.Empty<Node>()));
            Assert.That(Assert.Throws<ArgumentException>(() =>
                load.AddWindExposure(7, 1, new[] { new Node { Id = 11 }, null })).ParamName, Is.EqualTo("nodes"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddWindExposure(7, 1, new[] { new Node { Id = 0 } })).ParamName, Is.EqualTo("nodes"));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void WindExposureRejectsAMalformedNativeStatusWithoutRetry()
        {
            var native = new SingleLoadAssignmentNative { Reply = true };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddWindExposure(7, 1, new[] { 11 }));
            Assert.That(native.Calls, Is.EqualTo(new[] { "AddWindExposure" }));
        }

        [Test]
        public void CreatesWindDefinitionsWithExactInputsAndNativeStatus() =>
            SingleLoadAssignmentFixture.VerifyWindDefinition();

        [Test]
        public void ValidatesWindDefinitionsBeforeNativeAccess()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;

            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() => load.AddWindDefinition(0, "Wind")).ParamName,
                Is.EqualTo("windDefinitionId"));
            Assert.That(Assert.Throws<ArgumentNullException>(() => load.AddWindDefinition(7, null)).ParamName,
                Is.EqualTo("definitionName"));
            foreach (string name in new[] { "", " \t ", "Wind\0 suffix" })
                Assert.That(Assert.Throws<ArgumentException>(() => load.AddWindDefinition(7, name)).ParamName,
                    Is.EqualTo("definitionName"));
            Assert.That(native.Calls, Is.Empty);

            native.Reply = true;
            Assert.Throws<InvalidOperationException>(() => load.AddWindDefinition(7, "Wind"));
            Assert.That(native.Calls, Is.EqualTo(new[] { "AddWindDefinition" }));
        }

        [Test]
        public void UsesOneExactNativeWritePerAssignmentInBothCaseFamilies() =>
            SingleLoadAssignmentFixture.Verify();

        [Test]
        public void PreservesBatchOrderAndSeparateRepeatedAssignments() =>
            SingleLoadAssignmentFixture.VerifyBatches();

        [Test]
        public void PreservesNodalGroupsAndReferenceFactorPairing() =>
            SingleLoadAssignmentFixture.VerifyNodalGroupsAndReferences();

        [Test]
        public void RejectsAnInvalidLaterNodalGroupBeforeAnyNativeAccess()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var primary = new LoadCase(7);
            var reference = new LoadCase(17, "Reference", LoadCaseType.ReferenceLoad);
            var node = new Node { Id = 13 };
            var groups = new[]
            {
                new LoadCaseAssignmentGroups<NodalLoad, Node>(primary,
                    [new LoadAssignmentGroup<NodalLoad, Node>(new NodalLoad(primary, new Forces()), [node])]),
                new LoadCaseAssignmentGroups<NodalLoad, Node>(reference,
                    [new LoadAssignmentGroup<NodalLoad, Node>(new NodalLoad(reference, new Forces { My = double.NaN }), [node])])
            };

            Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Load.AddNodalLoadsFromGroupsByLoadCase(groups));
            Assert.That(native.Calls, Is.Empty);
            Assert.That(native.Writes, Is.Zero);
        }

        [Test]
        public void AppendsRepeatCasesInPairedOrder() => SingleLoadAssignmentFixture.VerifyRepeat();

        [Test]
        public void RejectsInvalidRepeatSourcesBeforeActivation()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;

            Assert.Throws<ArgumentNullException>(() => load.AddRepeatLoadsTo(7, null));
            Assert.Throws<ArgumentException>(() => load.AddRepeatLoadsTo(7, new Dictionary<int, double>()));
            Assert.Throws<ArgumentException>(() => load.AddRepeatLoadsTo(7, new Dictionary<int, double> { [7] = 1 }));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddRepeatLoadsTo(7, new Dictionary<int, double> { [3] = double.PositiveInfinity }));
            Assert.That(native.Calls, Is.Empty);

            Assert.Throws<InvalidOperationException>(() => load.AddRepeatLoadsTo(7, new Dictionary<int, double> { [17] = 1 }));
            Assert.Throws<InvalidOperationException>(() => load.AddRepeatLoadsTo(17, new Dictionary<int, double> { [3] = 1 }));
            Assert.That(native.Writes, Is.Zero);
            Assert.That(native.Calls, Has.No.Member("activate primary 7").And.No.Member("activate primary 17"));
        }

        [TestCase(0, null)]
        [TestCase(true, null)]
        [TestCase(1, 3)]
        public void RequiresIntegralRepeatSuccessAndMatchingActiveCase(object reply, int? otherCase)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply, SwitchAfterWrite = otherCase };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddRepeatLoadsTo(7,
                new Dictionary<int, double> { [3] = 0 }));
            Assert.That(native.Writes, Is.EqualTo(1));
        }

        [Test]
        public void ValidatesReferenceNumbersFactorsAndInventoriesBeforeActivation()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;
            Assert.Throws<ArgumentNullException>(() => load.AddReferenceLoadsTo(7, null));
            Assert.Throws<ArgumentException>(() => load.AddReferenceLoadsTo(7, new Dictionary<int, double>()));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddReferenceLoadsTo(0, new Dictionary<int, double> { [7] = 1 }));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddReferenceLoadsTo(7, new Dictionary<int, double> { [0] = 2 }));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddReferenceLoadsTo(7, new Dictionary<int, double> { [7] = double.NaN }));
            Assert.That(native.Calls, Is.Empty);

            Assert.Throws<InvalidOperationException>(() => load.AddReferenceLoadsTo(7, new Dictionary<int, double> { [3] = 1 }));
            Assert.Throws<InvalidOperationException>(() => load.AddReferenceLoadsTo(17, new Dictionary<int, double> { [7] = -1 }));
            Assert.That(native.Calls, Has.None.StartsWith("activate "));
            Assert.That(native.Writes, Is.Zero);
        }

        [TestCase(-1, null)]
        [TestCase(true, null)]
        [TestCase(0, 3)]
        public void RejectsAnUnacknowledgedReferenceWriteWithoutRetrying(object reply, int? changedCase)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply, SwitchAfterWrite = changedCase };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var factors = new Dictionary<int, double> { [17] = 1, [7] = -1 };
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddReferenceLoadsTo(7, factors));
            Assert.That(native.Writes, Is.EqualTo(1));
            Assert.That(native.Ids, Is.EqualTo(new[] { 17, 7 }));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ValidatesLaterGroupsBeforeTheFirstWrite(bool invalidPayload)
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var beam = new Beam { Id = 13 };
            var first = new MemberConcentratedLoad(LoadDirection.GlobalY, -2, 1);
            var later = new MemberConcentratedLoad(LoadDirection.GlobalY, invalidPayload ? double.NaN : -3, 1);
            var groups = new[] { Group(new LoadCase(7), beam, first), Group(new LoadCase(99), beam, later) };

            if (invalidPayload)
                Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Load.AddMemberLoadsFromGroupsByLoadCase(groups));
            else
                Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddMemberLoadsFromGroupsByLoadCase(groups));
            Assert.That(native.Writes, Is.Zero);
            Assert.That(native.ActiveCase, Is.EqualTo(3));
        }

        [Test]
        public void StopsAtTheFirstFailedWriteWithoutRetrying()
        {
            var native = new SingleLoadAssignmentNative { FailOnWrite = 2 };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var beam = new Beam { Id = 13 };
            var definition = new MemberConcentratedLoad(LoadDirection.GlobalY, -2, 1);
            var groups = new[] { Group(new LoadCase(3), beam, definition), Group(new LoadCase(7), beam, definition),
                Group(new LoadCase(17, "Reference", LoadCaseType.ReferenceLoad), beam, definition) };

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddMemberLoadsFromGroupsByLoadCase(groups));
            Assert.That(native.Writes, Is.EqualTo(2));
            Assert.That(native.ActiveCase, Is.EqualTo(7));
            Assert.That(native.ReferenceActive, Is.False);
        }

        [Test]
        public void RejectsInvalidInputsBeforeNativeAccess()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;
            var lc = new LoadCase(7);
            var beam = new Beam { Id = 13 };
            var memberLoad = new MemberConcentratedLoad(LoadDirection.LocalX, 1, 2);

            Assert.Throws<ArgumentNullException>(() => load.AddNodalLoad(lc, node: null, new Forces()));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddNodalLoad(lc, new Node(), new Forces()));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                load.AddNodalLoad(lc, new Node { Id = 11 }, new Forces { Mz = double.NaN }));

            Assert.Throws<ArgumentNullException>(() => load.AddMemberLoad(null, beam, memberLoad));
            Assert.Throws<ArgumentNullException>(() => load.AddMemberLoad(lc, beam: null, ml: memberLoad));
            Assert.Throws<ArgumentNullException>(() => load.AddMemberLoad(lc, beam, null));
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddMemberLoad(lc, new Beam(), memberLoad));
            Assert.Throws<NotSupportedException>(() => load.AddMemberLoad(lc, beam, new UnsupportedLoad()));
            memberLoad.Direction = (LoadDirection)10;
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddMemberLoad(lc, beam, memberLoad));
            memberLoad.Direction = LoadDirection.LocalY;
            memberLoad.Eccentricity = double.PositiveInfinity;
            Assert.Throws<ArgumentOutOfRangeException>(() => load.AddMemberLoad(lc, beam, memberLoad));
            Assert.That(native.Calls, Is.Empty);
            Assert.That(native.Writes, Is.Zero);
        }

        [TestCase(-8001, null)]
        [TestCase(true, null)]
        [TestCase(0, 3)]
        public void RequiresIntegralZeroAndTheSameActiveCaseWithoutRetry(object reply, int? changedCase)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply, SwitchAfterWrite = changedCase };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var lc = new LoadCase(7);
            var beam = new Beam { Id = 13 };
            var memberLoad = new MemberLinearVaryingLoad(LoadDirection.LocalY, -4, 3, 7);

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddMemberLoad(lc, beam, memberLoad));
            Assert.That(native.Writes, Is.EqualTo(1));

            native.PrimaryStatus = false;
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddMemberLoad(lc, beam, memberLoad));
            Assert.That(native.Writes, Is.EqualTo(1));
        }

        private static LoadCaseAssignmentGroups<MemberLoad, Beam> Group(ILoadCase loadCase, Beam beam, MemberLoad load) =>
            new(loadCase, [new LoadAssignmentGroup<MemberLoad, Beam>(load, [beam])]);

        private sealed class UnsupportedLoad : MemberLoad { }
    }
}
