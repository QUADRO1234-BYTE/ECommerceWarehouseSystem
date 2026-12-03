using System;
using System.Diagnostics;
using ECommerceWarehouseSystem.DataStructures;

namespace ECommerceWarehouseSystem.Utilities
{
    public static class PerformanceAnalyzer
    {
        // Executes the performance evaluation module.
        public static void RunPerformanceAnalysis()
        {
            Console.Clear();

            Console.WriteLine(
                "==============================================");
            Console.WriteLine(
                "       ALGORITHMIC PERFORMANCE ANALYSIS");
            Console.WriteLine(
                "==============================================");

            Console.WriteLine(
                "\nIterative vs. Recursive Linear Search");
            Console.WriteLine(
                "Measurement Unit: Microseconds");

            int[] datasetSizes =
            {
                100, 250, 500, 1000, 2000
            };

            const int repetitions = 1000;

            Console.WriteLine(
                $"\nRepetitions per algorithm: {repetitions}");

            Console.WriteLine(
                "Search Condition: Target at the last position");

            Console.WriteLine(
                "\n---------------------------------------------------------------");

            Console.WriteLine(
                "{0,-12}{1,-22}{2,-22}",
                "Data Size",
                "Iterative (us)",
                "Recursive (us)");

            Console.WriteLine(
                "---------------------------------------------------------------");

            foreach (int size in datasetSizes)
            {
                CustomSet<string> dataset =
                    new CustomSet<string>(size);

                // Generates unique product identifiers.
                for (int i = 1; i <= size; i++)
                {
                    dataset.Add(
                        "SKU" + i.ToString("D5"));
                }

                string target =
                    "SKU" + size.ToString("D5");

                // Performs preliminary execution
                // to reduce initial compilation overhead.
                bool iterativeResult =
                    dataset.Contains(target);

                bool recursiveResult =
                    dataset.ContainsRecursive(target);

                // Verifies algorithmic correctness.
                if (!iterativeResult || !recursiveResult)
                {
                    InputValidator.DisplayError(
                        "Search correctness verification failed.");

                    return;
                }

                double iterativeTime =
                    MeasureExecutionTime(
                        () => dataset.Contains(target),
                        repetitions);

                double recursiveTime =
                    MeasureExecutionTime(
                        () => dataset.ContainsRecursive(target),
                        repetitions);

                Console.WriteLine(
                    "{0,-12}{1,-22:F4}{2,-22:F4}",
                    size,
                    iterativeTime,
                    recursiveTime);
            }

            Console.WriteLine(
                "---------------------------------------------------------------");

            DisplayTheoreticalComplexity();

            Console.WriteLine(
                "\nNote: Execution results may vary depending on");

            Console.WriteLine(
                "hardware specifications, runtime conditions,");

            Console.WriteLine(
                "build configuration, and system workload.");
        }

        // Measures average algorithm execution time.
        private static double MeasureExecutionTime(
            Func<bool> algorithm, int repetitions)
        {
            if (repetitions <= 0)
            {
                throw new ArgumentException(
                    "Repetitions must be greater than zero.");
            }

            Stopwatch stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < repetitions; i++)
            {
                if (!algorithm())
                {
                    throw new InvalidOperationException(
                        "The search operation returned an unexpected result.");
                }
            }

            stopwatch.Stop();

            double totalMicroseconds =
                stopwatch.Elapsed.TotalMilliseconds * 1000.0;

            return totalMicroseconds / repetitions;
        }

        // Displays theoretical algorithmic complexities.
        private static void DisplayTheoreticalComplexity()
        {
            Console.WriteLine(
                "\nTHEORETICAL COMPLEXITY ANALYSIS");

            Console.WriteLine(
                "----------------------------------------------");

            Console.WriteLine(
                "{0,-20}{1,-12}{2,-12}",
                "Algorithm",
                "Time",
                "Aux. Space");

            Console.WriteLine(
                "----------------------------------------------");

            Console.WriteLine(
                "{0,-20}{1,-12}{2,-12}",
                "Iterative Search",
                "O(n)",
                "O(1)");

            Console.WriteLine(
                "{0,-20}{1,-12}{2,-12}",
                "Recursive Search",
                "O(n)",
                "O(n)");

            Console.WriteLine(
                "----------------------------------------------");

            Console.WriteLine(
                "\nBoth algorithms exhibit linear worst-case");

            Console.WriteLine(
                "time complexity. However, recursive search");

            Console.WriteLine(
                "requires additional call stack memory.");
        }
    }
}