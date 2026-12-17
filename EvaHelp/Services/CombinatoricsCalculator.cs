using System.Numerics;

namespace EvaHelp.Services
{
    public class CombinatoricsCalculator : ICombinatoricsCalculator
    {
        // P(n,k) = n * (n-1) * ... * (n-k+1)
        public BigInteger Permutations(int n, int k)
        {
            if (n < 0 || k < 0 || k > n) return BigInteger.Zero;

            BigInteger result = 1;
            for (int i = 0; i < k; i++)
                result *= (n - i);
            return result;
        }

        // C(n,k) = n! / (k! (n-k)!), computed step by step to avoid huge factorials
        public BigInteger Combinations(int n, int k)
        {
            if (n < 0 || k < 0 || k > n) return BigInteger.Zero;

            k = Math.Min(k, n - k);
            BigInteger result = 1;
            for (int i = 1; i <= k; i++)
                result = result * (n - k + i) / i;
            return result;
        }

        // Fundamental Counting Principle: multiply the number of choices at each step
        public BigInteger MultiplicationPrinciple(IEnumerable<int> choicesPerStep)
        {
            BigInteger result = 1;
            foreach (var choices in choicesPerStep)
            {
                if (choices <= 0) return BigInteger.Zero;
                result *= choices;
            }
            return result;
        }

        // Yields each combination as an array of indexes, e.g. [0,2,5]
        public IEnumerable<int[]> EnumerateCombinations(int n, int k)
        {
            if (n < 0 || k < 0 || k > n) yield break;

            var idx = Enumerable.Range(0, k).ToArray();
            while (true)
            {
                yield return (int[])idx.Clone();

                int i = k - 1;
                while (i >= 0 && idx[i] == n - k + i) i--;
                if (i < 0) yield break;

                idx[i]++;
                for (int j = i + 1; j < k; j++)
                    idx[j] = idx[j - 1] + 1;
            }
        }
    }
}