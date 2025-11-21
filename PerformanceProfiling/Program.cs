// Amir Moeini Rad
// Nov 21, 2025

// Target framework: .NET 10.0

// Main Concept: Performance Profiling
// Performance Profiling means analyzing the performance of an application to identify bottlenecks
// and optimize resource usage.
// This can involve measuring execution time, memory consumption, and other metrics to improve
// the overall efficiency of the code.

namespace PerformanceProfiling
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("------------------------------");
            Console.WriteLine("Performance Profiling Demo ...");
            Console.WriteLine("------------------------------\n");

            SlowMethod();
            FastMethod();

            Console.WriteLine("\nDone.");
        }


        static void SlowMethod()
        {
            // Simulate CPU-heavy or CPU-bound work
            long sum = 0;
            for (int i = 0; i < 50_000_000; i++)
            {
                sum += i;
            }

            Console.WriteLine("SlowMethod result = " + sum);
        }


        static void FastMethod()
        {
            // Simulate I/O delay
            Thread.Sleep(200);
            Console.WriteLine("FastMethod finished.");
        }
    }
}