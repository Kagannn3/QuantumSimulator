using Xunit;
using QuantumSimulator.Core;
using System.Numerics;

namespace QuantumSimulator.Core.Tests
{
    public class QuantumStateTests
    {
        [Fact]
        public void Normalize_ShouldNormalizeState()
        {
            var amps = new Complex[] { new Complex(2, 0), new Complex(0, 0) };
            var s = new QuantumState(amps);
            var p0 = s.GetProbability(0);
            Assert.Equal(1.0, p0, 6);
        }

        [Fact]
        public void Hadamard_OnZero_ProducesEqualSuperposition()
        {
            var s = new QuantumState(1);
            var h = QuantumGates.H(0).Apply(s);
            var p0 = h.GetProbability(0);
            var p1 = h.GetProbability(1);
            Assert.InRange(p0, 0.49, 0.51);
            Assert.InRange(p1, 0.49, 0.51);
        }
    }
}
