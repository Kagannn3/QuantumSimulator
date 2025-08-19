using System;
using System.Numerics;

namespace QuantumSimulator.Core
{
    public class SingleQubitGate : QuantumGate
    {
        private readonly Complex[,] _matrix;
        private readonly int _targetQubit;
        private readonly string _name;

        public override string Name => _name;
        public override int[] TargetQubits => new[] { _targetQubit };
        public override Complex[,] Matrix => (Complex[,])_matrix.Clone();

        public SingleQubitGate(string name, Complex[,] matrix, int targetQubit)
        {
            if (matrix.GetLength(0) != 2 || matrix.GetLength(1) != 2)
                throw new ArgumentException("Single qubit gate must be 2x2 matrix");

            _name = name;
            _matrix = (Complex[,])matrix.Clone();
            _targetQubit = targetQubit;
        }

        public override QuantumState Apply(QuantumState state)
        {
            if (_targetQubit >= state.QubitCount) throw new ArgumentException("Target out of range");
            var newAmps = new Complex[state.StateCount];
            for (int i = 0; i < state.StateCount; i++)
            {
                var bit = (i >> _targetQubit) & 1;
                var other = i ^ (1 << _targetQubit); // flip that bit
                if (bit == 0)
                    newAmps[i] += _matrix[0, 0] * state[i] + _matrix[0, 1] * state[other];
                else
                    newAmps[i] += _matrix[1, 0] * state[other] + _matrix[1, 1] * state[i];
            }
            return new QuantumState(newAmps);
        }
    }
}
