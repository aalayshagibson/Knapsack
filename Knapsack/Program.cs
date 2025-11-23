using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static (int maxValue, long steps) KnapsackDP(int[] weights, int[] values, int capacity)
    {
        int n = weights.Length;
        int[,] dp = new int[n + 1, capacity + 1];
        long steps = 0;

        for (int i = 1; i <= n; i++)
        {
            for (int w = 0; w <= capacity; w++)
            {
                steps++;

                if (weights[i - 1] <= w)
                {
                    dp[i, w] = Math.Max(
                        values[i - 1] + dp[i - 1, w - weights[i - 1]],
                        dp[i - 1, w]
                    );
                }
                else
                {
                    dp[i, w] = dp[i - 1, w];
                }
            }
        }

        return (dp[n, capacity], steps);
    }

    static (int maxValue, long steps) KnapsackGreedy(int[] weights, int[] values, int capacity)
    {
        int n = weights.Length;

        var items = new List<(double ratio, int w, int v)>();

        for (int i = 0; i < n; i++)
            items.Add(((double)values[i] / weights[i], weights[i], values[i]));

        items = items.OrderByDescending(x => x.ratio).ToList();

        long steps = 0;
        int totalValue = 0;
        int remaining = capacity;

        foreach (var item in items)
        {
            steps++;

            if (item.w <= remaining)
            {
                remaining -= item.w;
                totalValue += item.v;
            }
        }

        return (totalValue, steps);
    }

    static void ExpandItems(
        int[] weights, int[] values, int[] quantity,
        out int[] newWeights, out int[] newValues)
    {
        List<int> wList = new List<int>();
        List<int> vList = new List<int>();

        for (int i = 0; i < weights.Length; i++)
        {
            for (int q = 0; q < quantity[i]; q++)
            {
                wList.Add(weights[i]);
                vList.Add(values[i]);
            }
        }

        newWeights = wList.ToArray();
        newValues = vList.ToArray();
    }

 
    static void Main(string[] args)
    {
        int[] weights = { 20, 30, 40, 60, 70, 90 };
        int[] values = { 70, 80, 90, 110, 120, 200 };
        int capacity = 280;

        Console.WriteLine("===== SINGLE ITEM CASE =====");

        var dp = KnapsackDP(weights, values, capacity);
        var greedy = KnapsackGreedy(weights, values, capacity);

        Console.WriteLine($"Dynamic Programming Max Value: {dp.maxValue}");
        Console.WriteLine($"DP Step Count: {dp.steps}");

        Console.WriteLine($"Greedy Max Value: {greedy.maxValue}");
        Console.WriteLine($"Greedy Step Count: {greedy.steps}");

        Console.WriteLine("\n===== MULTI-QUANTITY CASE =====");

        int[] quantity = { 1, 2, 1, 3, 1, 2 }; 

        ExpandItems(weights, values, quantity, out int[] w2, out int[] v2);

        var dp2 = KnapsackDP(w2, v2, capacity);
        var greedy2 = KnapsackGreedy(w2, v2, capacity);

        Console.WriteLine($"DP Max Value (multi): {dp2.maxValue}");
        Console.WriteLine($"DP Step Count (multi): {dp2.steps}");

        Console.WriteLine($"Greedy Max Value (multi): {greedy2.maxValue}");
        Console.WriteLine($"Greedy Step Count (multi): {greedy2.steps}");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
