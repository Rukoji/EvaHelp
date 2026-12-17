
using System.Numerics;
namespace EvaHelp.Services
{
    // P(n,k): order matters
    public class PermutationCalculator : IPermutationCalculator
    {
        public BigInteger Calculate(int n, int k)
        {
            if (n < 0 || k < 0 || k > n) return BigInteger.Zero;

            BigInteger result = 1;
            for (int i = 0; i < k; i++)
                result *= (n - i);
            return result;
        }
    }
}