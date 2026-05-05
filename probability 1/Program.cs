using System;
using System.Collections.Generic;
using System.Linq;

namespace StatisticsAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            double[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };

            Array.Sort(data);
            int n = data.Length;

            double mean = data.Average();
            var mode = data.GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key;
            double median = CalculatePercentile(data, 50);
            double variance = data.Select(x => Math.Pow(x - mean, 2)).Sum() / n;
            double p20 = CalculatePercentile(data, 20);
            double q3 = CalculatePercentile(data, 75);
            double q2 = median;
            double range = data.Max() - data.Min();
            double q1 = CalculatePercentile(data, 25);
            double iqr = q3 - q1;
            double stdDev = Math.Sqrt(variance);
            double sumDeviations = data.Sum(x => x - mean);

            Console.WriteLine("--- Statistics Results ---");
            Console.WriteLine($"(i) Mean: {mean}");
            Console.WriteLine($"(ii) Mode: {mode}");
            Console.WriteLine($"(iii) Median: {median}");
            Console.WriteLine($"(iv) Variance: {variance:F2}");
            Console.WriteLine($"(v) P20: {p20}");
            Console.WriteLine($"(vi) P50: {median}");
            Console.WriteLine($"(vii/ix) Q3: {q3}");
            Console.WriteLine($"(viii) Q2: {q2}");
            Console.WriteLine($"(x) Range: {range}");
            Console.WriteLine($"(xi) IQR: {iqr}");
            Console.WriteLine($"(xii) Std Deviation: {stdDev:F2}");
            Console.WriteLine($"(xiii) Sum of Deviations: {sumDeviations:F10}");

            Console.WriteLine("\n--- Outliers Detection ---");
            double lowerBound = q1 - 1.5 * iqr;
            double upperBound = q3 + 1.5 * iqr;

            foreach (var val in data)
            {
                if (val < lowerBound || val > upperBound)
                    Console.WriteLine($"{val} is an Outlier");
                else
                    Console.WriteLine($"{val} is Normal");
            }
        }

        static double CalculatePercentile(double[] sortedData, double percentile)
        {
            double rank = (percentile / 100) * (sortedData.Length - 1);
            int index = (int)rank;
            double fraction = rank - index;
            if (index + 1 < sortedData.Length)
                return sortedData[index] + fraction * (sortedData[index + 1] - sortedData[index]);
            return sortedData[index];
        }
    }
}
