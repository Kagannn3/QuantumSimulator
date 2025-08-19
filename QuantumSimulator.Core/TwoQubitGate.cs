using System;
using System.Numerics;

namespace QuantumSimulator.Core
{
    public class TwoQubitGate : QuantumGate
    {
        private readonly Complex[,] _matrix;
        private readonly int _controlQubit;
        private readonly int _targetQubit;
        private readonly string _name;

        public override string Name => _name;
        public override int[] TargetQubits => new[] { _controlQubit, _targetQubit };
        public override Complex[,] Matrix => (Complex[,])_matrix.Clone();

        public TwoQubitGate(string name, Complex[,] matrix, int controlQubit, int targetQubit)
        {
            if (matrix.GetLength(0) != 4 || matrix.GetLength(1) != 4)
                throw new ArgumentException("Two qubit gate must be 4x4 matrix");

            _name = name;
            _matrix = (Complex[,])matrix.Clone();
            _controlQubit = controlQubit;
            _targetQubit = targetQubit;
        }

        public override QuantumState Apply(QuantumState state)
        {
            if (_controlQubit >= state.QubitCount || _targetQubit >= state.QubitCount)
                throw new ArgumentException("Qubit index out of range");

            var newAmps = new Complex[state.StateCount];
            for (int i = 0; i < state.StateCount; i++)
            {
                var controlBit = (i >> _controlQubit) & 1;
                var targetBit = (i >> _targetQubit) & 1;
                var twoState = controlBit * 2 + targetBit;
                for (int j = 0; j < 4; j++)
                {
                    var newControl = (j >> 1) & 1;
                    var newTarget = j & 1;
                    var newState = i;
                    if (controlBit != newControl) newState ^= (1 << _controlQubit);
                    if (targetBit != newTarget) newState ^= (1 << _targetQubit);
                    newAmps[newState] += _matrix[j, twoState] * state[i];
                }
            }
            return new QuantumState(newAmps);
        }
    }
}
