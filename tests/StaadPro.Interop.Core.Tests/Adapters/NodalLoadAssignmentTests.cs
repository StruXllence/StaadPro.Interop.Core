using System;
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using StaadPro.Interop.Core.Entities;
using StaadPro.Interop.Core.Enums;
using StaadPro.Interop.Core.Models;

namespace StaadPro.Interop.Core.Tests.Adapters
{
    [TestFixture, Apartment(ApartmentState.STA)]
    public sealed class NodalLoadAssignmentTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public void AppendsOneBatchInFirstIdOrderWithLiteralComponents(bool reference)
        {
            var native = new Native();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var loadCase = new LoadCase(7, "Test", reference ? LoadCaseType.ReferenceLoad : LoadCaseType.PrimaryLoad);
            var forces = new Forces(1, -2, 3, 0, -5, 6);
            var first = new Node { Id = 13 };
            int enumerations = 0;

            IEnumerable<Node> Selection()
            {
                enumerations++;
                yield return first;
                yield return new Node { Id = 9 };
                yield return new Node { Id = 13 };
            }

            Assert.That(wrapper.Load.AddNodalLoad(loadCase, Selection(), forces), Is.SameAs(wrapper.Load));
            Assert.That(enumerations, Is.EqualTo(1));
            Assert.That(native.Writes, Is.EqualTo(1));
            Assert.That(native.Ids, Is.EqualTo(new[] { 13, 9 }));
            Assert.That(native.Components, Is.EqualTo(new[] { 1d, -2, 3, 0, -5, 6 }));
            Assert.That(native.ReferenceActive, Is.EqualTo(reference));
            Assert.That(native.ActiveCase, Is.EqualTo(7));
            Assert.That(first.NodalLoadItems, Is.Empty);
        }

        [Test]
        public void RejectsInvalidPayloadAndSelectionBeforeNativeAccess()
        {
            var native = new Native();
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var node = new Node { Id = 13 };
            var loadCase = new LoadCase(7);
            Assert.Throws<ArgumentException>(() => wrapper.Load.AddNodalLoad(loadCase, Array.Empty<Node>(), new Forces()));
            Assert.Throws<ArgumentException>(() => wrapper.Load.AddNodalLoad(loadCase, new[] { node, null }, new Forces()));
            Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Load.AddNodalLoad(loadCase, new[] { new Node() }, new Forces()));
            Assert.Throws<ArgumentOutOfRangeException>(() => wrapper.Load.AddNodalLoad(loadCase, new[] { node }, new Forces { Mz = double.NaN }));
            Assert.That(native.Calls, Is.Empty);
            Assert.That(native.Writes, Is.Zero);
        }

        [TestCase(-8005, false)]
        [TestCase(true, false)]
        [TestCase(0, true)]
        public void RequiresNativeZeroAndTheSameActiveCaseWithoutRetry(object reply, bool changeCase)
        {
            var native = new Native { Reply = reply, ChangeCaseOnWrite = changeCase };
            using var wrapper = new OpenStaadWrapper(new NodalLoadRoot(native));
            var selected = new[] { new Node { Id = 13 } };

            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddNodalLoad(new LoadCase(7), selected, new Forces()));
            Assert.That(native.Writes, Is.EqualTo(1));
            native.PrimaryStatus = false;
            Assert.Throws<InvalidOperationException>(() => wrapper.Load.AddNodalLoad(new LoadCase(7), selected, new Forces()));
            Assert.That(native.Writes, Is.EqualTo(1));
        }

        public sealed class Native : NodalLoadNative
        {
            public int Writes;
            public int[] Ids;
            public double[] Components;
            public object Reply = 0;
            public bool ChangeCaseOnWrite;

            public object AddNodalLoad(int[] nodes, double fx, double fy, double fz, double mx, double my, double mz)
            {
                Writes++;
                Ids = nodes;
                Components = [fx, fy, fz, mx, my, mz];
                if (ChangeCaseOnWrite)
                    ActiveNumberOverride = 3;
                return Reply;
            }
        }
    }
}
