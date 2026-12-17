
using System.Numerics;
namespace EvaHelp.Services
{
    // C(n,k): order does not matter
    public class CombinationCalculator : ICombinationCalculator
    {
        public BigInteger Calculate(int n, int k)
        {
            if (n < 0 || k < 0 || k > n) return BigInteger.Zero;

            k = Math.Min(k, n - k);
            BigInteger result = 1;
            for (int i = 1; i <= k; i++)
                result = result * (n - k + i) / i;
            return result;
        }
    }
}