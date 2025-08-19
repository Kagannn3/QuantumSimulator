using System;
using QuantumSimulator.Core;

namespace QuantumSimulator.Console
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                QuantumSimulatorDemo.RunDemos();
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
                System.Console.WriteLine(ex.StackTrace);
            }
            System.Console.WriteLine("\nPress any key to exit...");
            System.Console.ReadKey();
        }
    }
}
