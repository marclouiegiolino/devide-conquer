using System;
using System.Security;

namespace Haspair
{
    class Program
    {
        static bool HasPairWithSum(int[] prices, int target)
        {
            Array.Sort(prices);
            int left = 0, right = prices.Length - 1;

            while (left < right)
            {
                int sum = prices[left] + prices[right];
                if (sum == target)
                    return true;
                else if (sum < target)
                    left++;
                else
                    right--;
            }
            return false;

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Enter prices separated by spaces:");
            string input = Console.ReadLine();

            int[] prices = Array.ConvertAll(input.Split(' '), int.Parse);

            Console.WriteLine("Enter target sum:");
            int target = int.Parse(Console.ReadLine());

            bool hasPair = HasPairWithSum(prices, target);

            Console.WriteLine($"Has pair with sum {target}: {hasPair}");
        }
    }
}