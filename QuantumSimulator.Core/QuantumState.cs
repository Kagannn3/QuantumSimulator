using System;
using System.Linq;
using System.Numerics;
using System.Text;

namespace QuantumSimulator.Core
{
    public class QuantumState
    {
        private readonly Complex[] _amplitudes;
        public int QubitCount { get; }
        public int StateCount => 1 << QubitCount;

        public QuantumState(int qubitCount)
        {
            QubitCount = qubitCount;
            _amplitudes = new Complex[StateCount];
            _amplitudes[0] = Complex.One; // |00...0>
        }

        public QuantumState(Complex[] amplitudes)
        {
            var stateCount = amplitudes.Length;
            if ((stateCount & (stateCount - 1)) != 0)
                throw new ArgumentException("State count must be a power of 2");

            QubitCount = (int)Math.Log2(stateCount);
            _amplitudes = (Complex[])amplitudes.Clone();
            Normalize();
        }

        public Complex this[int state]
        {
            get => _amplitudes[state];
            set => _amplitudes[state] = value;
        }

        public Complex[] Amplitudes => (Complex[])_amplitudes.Clone();

        public void Normalize()
        {
            var magnitude = Math.Sqrt(_amplitudes.Sum(a => a.Magnitude * a.Magnitude));
            if (magnitude <= 0) return;
            for (int i = 0; i < _amplitudes.Length; i++)
                _amplitudes[i] /= magnitude;
        }

        public double GetProbability(int state) => _amplitudes[state].Magnitude * _amplitudes[state].Magnitude;

        public System.Collections.Generic.Dictionary<int, double> GetProbabilityDistribution()
            => Enumerable.Range(0, StateCount).ToDictionary(i => i, i => GetProbability(i));

        // Measure collapses state; Random optionally injected for testability
        public int Measure(Random? random = null)
        {
            random ??= new Random();
            var r = random.NextDouble();
            var cumulative = 0.0;
            for (int i = 0; i < StateCount; i++)
            {
                cumulative += GetProbability(i);
                if (r <= cumulative)
                {
                    Array.Clear(_amplitudes, 0, StateCount);
                    _amplitudes[i] = Complex.One;
                    return i;
                }
            }
            // numerical fallback
            Array.Clear(_amplitudes, 0, StateCount);
            _amplitudes[StateCount - 1] = Complex.One;
            return StateCount - 1;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            bool first = true;
            for (int i = 0; i < StateCount; i++)
            {
                if (_amplitudes[i].Magnitude < 1e-9) continue;
                if (!first) sb.Append(" + ");
                first = false;
                var amp = _amplitudes[i];
                if (Math.Abs(amp.Imaginary) < 1e-9)
                    sb.Append($"{amp.Real:F3}");
                else
                    sb.Append($"({amp.Real:F3}{(amp.Imaginary >= 0 ? "+" : "")}{amp.Imaginary:F3}i)");
                sb.Append($"|{Convert.ToString(i, 2).PadLeft(QubitCount, '0')}⟩");
            }
            return sb.ToString();
        }
    }
}
