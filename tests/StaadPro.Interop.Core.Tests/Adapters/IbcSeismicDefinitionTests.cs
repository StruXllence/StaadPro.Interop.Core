using System;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Models;
using StaadPro.Interop.Core.Models.Loads.Seismic;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class IbcSeismicDefinitionTests
    {
        [Test]
        public void PreservesKeywordOrderAndWeightArguments() => SingleLoadAssignmentFixture.VerifyIbcUpdateAndSelfWeight();

        [Test]
        public void BuildsIndependentDictionariesWithDefaultsAndExplicitOptionalValues()
        {
            var parameters = new IBCSeismicParameters();
            var expectedKeys = new[] { "I", "RX", "RZ", "SCLASS", "PX", "PZ" };
            var first = parameters.ToParameterDictionary();
            Assert.That(first.Keys, Is.EqualTo(expectedKeys));
            Assert.That(first.Values, Is.EqualTo(new[] { 1.0, 3.0, 3.0, 4.0, 0.0, 0.0 }));
            first["i"] = 2.0;
            Assert.That(parameters.ImportanceFactor, Is.EqualTo(1.0));

            parameters.ZipCode = 94103;
            Assert.That(parameters.ToParameterDictionary()["zip"], Is.EqualTo(94103));

            parameters.ZipCode = null;
            parameters.SS = 0.8;
            parameters.S1 = 0.0;
            var mapped = parameters.ToParameterDictionary();
            Assert.That(mapped.Keys, Is.EqualTo(expectedKeys.Concat(new[] { "SS", "S1" })));
            Assert.That(mapped["s1"], Is.Zero);
        }

        [Test]
        public void RejectsInvalidInputsBeforeDispatch()
        {
            var native = new SingleLoadAssignmentNative();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var load = wrapper.Load;
            Assert.That(Assert.Throws<ArgumentNullException>(() =>
                load.ModifySeismicDefinitionParams((IBCSeismicParameters)null)).ParamName, Is.EqualTo("parameters"));

            foreach (double invalid in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
            {
                Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                    load.ModifySeismicDefinitionParams(new IBCSeismicParameters { ExponentZ = invalid })).ParamName,
                    Is.EqualTo("ExponentZ"));
                Assert.That(Assert.Throws<ArgumentOutOfRangeException>(() =>
                    load.AddSeismicDefSelfWeight(invalid)).ParamName, Is.EqualTo("weightFactor"));
            }
            Assert.That(native.Calls, Is.Empty);
        }

        [Test]
        public void StopsTheIbcUpdateAtTheFirstNonzeroStatus()
        {
            var native = new SingleLoadAssignmentNative { Reply = true };
            native.OnSeismicParameterUpdate = () =>
            {
                if (native.SeismicParameterName == "SCLASS")
                    native.Reply = -8040;
            };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));

            Assert.That(wrapper.Load.ModifySeismicDefinitionParams(new IBCSeismicParameters()), Is.EqualTo(-8040));
            Assert.That(native.SeismicUpdates.Select(entry => entry.Key), Is.EqualTo(new[] { "I", "RX", "RZ", "SCLASS" }));
        }

        [TestCase(0, false)]
        [TestCase(1, true)]
        [TestCase((short)-1, true)]
        public void HandlesIntegralBooleanAcknowledgements(object reply, bool expected)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.That(wrapper.Load.AddSeismicDefSelfWeight(weightFactor: 0.75), Is.EqualTo(expected));
            Assert.That(native.Values, Is.EqualTo(new[] { 0.75 }));
            Assert.That(native.Writes, Is.EqualTo(1));
        }

        [TestCase(2)]
        [TestCase(-100)]
        [TestCase("true")]
        [TestCase(1.0)]
        public void RejectsUnexpectedAcknowledgements(object reply)
        {
            var native = new SingleLoadAssignmentNative { Reply = reply };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddSeismicDefSelfWeight());
            Assert.That(native.Writes, Is.EqualTo(1));
        }
    }
}
