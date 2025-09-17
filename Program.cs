namespace Assignment_11._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] prices = [7, 1, 5, 3, 6, 4];
            Console.WriteLine($"Max profit is: {MaxProfit(prices)}");
        }

        static int MaxProfit(int[] prices)
        {
            int maxP = 0;
            int l = 0;
            int r = 1;

            while (r < prices.Length)
            {
                if (prices[l] < prices[r])
                {
                    int profit = prices[r] - prices[l];
                    maxP = Math.Max(maxP, profit);
                }
                else
                {
                    l = r;
                }
                r++;
            }
            return maxP;
        }
    }
}
