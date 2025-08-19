using System;
using System.Numerics;

namespace QuantumSimulator.Core
{
    public static class QuantumGates
    {
        public static SingleQubitGate X(int qubit) => new SingleQubitGate("X",
            new Complex[,] { { 0, 1 }, { 1, 0 } }, qubit);

        public static SingleQubitGate H(int qubit) => new SingleQubitGate("H",
            new Complex[,] {
                { 1.0 / Math.Sqrt(2), 1.0 / Math.Sqrt(2) },
                { 1.0 / Math.Sqrt(2), -1.0 / Math.Sqrt(2) }
            }, qubit);

        // ... Y,Z,S,T,RX,RY,RZ etc. can be added similarly

        public static TwoQubitGate CNOT(int control, int target) => new TwoQubitGate("CNOT",
            new Complex[,] {
                {1,0,0,0},
                {0,1,0,0},
                {0,0,0,1},
                {0,0,1,0}
            }, control, target);

        public static TwoQubitGate CZ(int control, int target) => new TwoQubitGate("CZ",
            new Complex[,] {
                {1,0,0,0},
                {0,1,0,0},
                {0,0,1,0},
                {0,0,0,-1}
            }, control, target);
    }
}
