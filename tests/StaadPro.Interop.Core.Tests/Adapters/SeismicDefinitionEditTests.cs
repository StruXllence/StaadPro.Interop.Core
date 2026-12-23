using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class SeismicDefinitionEditTests
    {
        [Test]
        public void UsesTheNumericDefinitionAndSingleParameterContracts() =>
            SingleLoadAssignmentFixture.VerifyIntegerSeismicDefinitionAndParameterEdit();

        [Test]
        public void RejectsInvalidDefinitionAndTorsionCodesBeforeDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            foreach (int code in new[] { -1, 26, int.MaxValue })
                Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                    wrapper.Load.AddSeismicDefinition(code: code)).ParamName, Is.EqualTo("code"));

            foreach (int torsion in new[] { -1, 2 })
                Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                    wrapper.Load.AddSeismicDefinition(code: 12, accidentalTorsion: torsion)).ParamName, Is.EqualTo("accidentalTorsion"));

            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void RejectsMalformedKeywordsAndNonfiniteValuesBeforeDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.ModifySeismicDefinitionParam(null, 1)).ParamName, Is.EqualTo("parameterName"));
            foreach (string badKeyword in new[] { "", " ", "ZONE ", "ZONE\0", "zone", "1ZONE", "SA-1", "Ç" })
                Assert.That(Assert.Throws<ArgumentException>(() =>
                    load.ModifySeismicDefinitionParam(badKeyword, 1)).ParamName, Is.EqualTo("parameterName"));
            foreach (double badValue in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
                Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                    load.ModifySeismicDefinitionParam("ZONE", badValue)).ParamName, Is.EqualTo("value"));

            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void AppliesTheCapturedSeismicParametersInOrder() =>
            SingleLoadAssignmentFixture.VerifySeismicParameterBatch();

        [Test]
        public void StopsASeismicBatchAtTheFirstFailedStatus()
        {
            var native = new SingleLoadAssignmentNative { FailOnWrite = 2 };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var parameters = new Dictionary<string, double> { ["ZONE"] = 0.16, ["RF"] = 5, ["I"] = 1.5 };

            Assert.That(wrapper.Load.ModifySeismicDefinitionParams(parameters), Is.EqualTo(-1));
            Assert.That(native.SeismicUpdates, Is.EqualTo(parameters.Take(2)));
            Assert.That(native.Calls, Is.EqualTo(new[] { "ModifySeismicDefinitionParams", "ModifySeismicDefinitionParams" }));
        }

        [Test]
        public void ValidatesTheCompleteSeismicBatchBeforeAnyWrite()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var invalidKey = new Dictionary<string, double> { ["ZONE"] = 0.16, ["rf"] = 5 };
            var invalidValue = new Dictionary<string, double> { ["ZONE"] = 0.16, ["RF"] = double.NaN };

            Assert.That(Assert.Throws<ArgumentException>(() =>
                wrapper.Load.ModifySeismicDefinitionParams(invalidKey)).ParamName, Is.EqualTo("parameters"));
            Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                wrapper.Load.ModifySeismicDefinitionParams(invalidValue)).ParamName, Is.EqualTo("parameters"));
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void RejectsANullSeismicBatchAndAcceptsAnEmptyBatchWithoutDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                wrapper.Load.ModifySeismicDefinitionParams((IDictionary<string, double>)null)).ParamName, Is.EqualTo("parameters"));
            Assert.That(wrapper.Load.ModifySeismicDefinitionParams(new Dictionary<string, double>()), Is.Zero);
            Assert.That(native.Calls, Is.Empty);
        }

        [TestCase(0, 0)]
        [TestCase(-1, -1)]
        [TestCase(-8040, -8040)]
        [TestCase(true, 0)]
        [TestCase(false, -1)]
        public void PreservesParamEditStatusesAndMapsBooleanAcknowledgements(object reply, int expected)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.That(wrapper.Load.ModifySeismicDefinitionParam("SA1", -0.25), Is.EqualTo(expected));
            Assert.That(native.SeismicParameterName, Is.EqualTo("SA1"));
            Assert.That(native.Values, Is.EqualTo(new[] { -0.25 }));
            Assert.That(native.Calls, Is.EqualTo(new[] { "ModifySeismicDefinitionParams" }));
        }

        [TestCase("0")]
        [TestCase(0.5)]
        [TestCase(long.MaxValue)]
        [TestCase(null)]
        public void RejectsMalformedParameterStatusesWithoutRetry(object reply)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.ModifySeismicDefinitionParam("ZONE", 0.16));
            Assert.That(native.Calls, Is.EqualTo(new[] { "ModifySeismicDefinitionParams" }));
        }
    }
}
