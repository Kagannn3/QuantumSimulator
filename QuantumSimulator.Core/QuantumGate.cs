using System.Numerics;

namespace QuantumSimulator.Core
{
    public abstract class QuantumGate
    {
        public abstract string Name { get; }
        public abstract int[] TargetQubits { get; }
        public abstract Complex[,] Matrix { get; }
        public abstract QuantumState Apply(QuantumState state);
    }
}
