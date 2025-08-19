using System.Threading.Tasks;

namespace QuantumSimulator.Core
{
    public class QuantumDSLContext
    {
        private readonly QuantumCircuit _circuit;
        public QuantumCircuit Circuit => _circuit;

        public QuantumDSLContext(int qubitCount) { _circuit = new QuantumCircuit(qubitCount); }

        public QuantumDSLContext X(int q) { _circuit.AddGate(QuantumGates.X(q)); return this; }
        public QuantumDSLContext H(int q) { _circuit.AddGate(QuantumGates.H(q)); return this; }
        public QuantumDSLContext CNOT(int c, int t) { _circuit.AddGate(QuantumGates.CNOT(c, t)); return this; }
        public QuantumState Execute(QuantumState? initial = null) => _circuit.Execute(initial);
        public Task<QuantumState> ExecuteAsync(QuantumState? initial = null) => _circuit.ExecuteAsync(initial);
    }
}
