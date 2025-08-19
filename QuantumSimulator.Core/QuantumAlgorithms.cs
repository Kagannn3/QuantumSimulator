using System;

namespace QuantumSimulator.Core
{
    public static class QuantumAlgorithms
    {
        public static bool DeutschJozsa(Func<int, int> oracleFunction, int inputBits)
        {
            var ctx = new QuantumDSLContext(inputBits + 1);
            // prepare ancilla in |1>
            ctx.X(inputBits);
            for (int i = 0; i <= inputBits; i++) ctx.H(i);
            // simplified oracle (not optimal for real-world)
            for (int x = 0; x < (1 << inputBits); x++)
            {
                if (oracleFunction(x) == 1)
                    for (int b = 0; b < inputBits; b++)
                        if (((x >> b) & 1) == 1) ctx.CNOT(b, inputBits);
            }
            for (int i = 0; i < inputBits; i++) ctx.H(i);
            var final = ctx.Execute();
            var meas = final.Measure();
            var inputState = meas & ((1 << inputBits) - 1);
            return inputState == 0;
        }
    }
}
