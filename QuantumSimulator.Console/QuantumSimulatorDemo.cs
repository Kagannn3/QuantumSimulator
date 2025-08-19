using System;
using QuantumSimulator.Core;

namespace QuantumSimulator.ConsoleApp   // avoid conflict with System.Console
{
    public static class QuantumSimulatorDemo
    {
        public static void RunDemos()
        {
            System.Console.WriteLine("=== Quantum Simulator Demo ===");
            DemoBasic();
            DemoBell();
        }

        private static void DemoBasic()
        {
            var circuit = QuantumCircuit(1);
            circuit.AddGate(QuantumGates.H(0));   // Apply Hadamard on qubit 0

            var result = circuit.Execute();
            System.Console.WriteLine($"Result of H on |0>: {result}");
            System.Console.WriteLine($"Probabilities: |0>={result.GetProbability(0):F3}, |1>={result.GetProbability(1):F3}");
        }

        private static void DemoBell()
        {
            var circuit = new QuantumCircuit(2);
            circuit.AddGate(QuantumGates.H(0));        // H on qubit 0
            circuit.AddGate(QuantumGates.CNOT(0, 1));  // Entangle with CNOT

            var result = circuit.Execute();
            System.Console.WriteLine($"Bell state: {result}");
        }
    }
}
