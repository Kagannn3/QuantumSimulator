using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuantumSimulator.Core
{
    public class QuantumCircuit
    {
        private readonly List<QuantumGate> _gates = new();
        private readonly int _qubitCount;
        public int QubitCount => _qubitCount;
        public IReadOnlyList<QuantumGate> Gates => _gates.AsReadOnly();

        public QuantumCircuit(int qubitCount)
        {
            _qubitCount = qubitCount;
        }

        public QuantumCircuit AddGate(QuantumGate gate)
        {
            if (gate.TargetQubits.Any(q => q >= _qubitCount))
                throw new ArgumentException("Gate targets qubit outside circuit range");
            _gates.Add(gate);
            return this;
        }

        public QuantumState Execute(QuantumState? initialState = null)
        {
            var state = initialState ?? new QuantumState(_qubitCount);
            foreach (var g in _gates) state = g.Apply(state);
            return state;
        }

        public Task<QuantumState> ExecuteAsync(QuantumState? initialState = null)
            => Task.Run(() => Execute(initialState));

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Quantum Circuit ({_qubitCount} qubits, {_gates.Count} gates):");
            for (int i = 0; i < _gates.Count; i++)
                sb.AppendLine($"  {i + 1}. {_gates[i].Name} -> [{string.Join(", ", _gates[i].TargetQubits)}]");
            return sb.ToString();
        }
    }
}
