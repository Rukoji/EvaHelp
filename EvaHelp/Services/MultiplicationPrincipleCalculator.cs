
using System.Numerics;
namespace EvaHelp.Services
{
    // Fundamental Counting Principle: multiply the choices at each step
    public class MultiplicationPrincipleCalculator : IMultiplicationPrincipleCalculator
    {
        public BigInteger Calculate(IEnumerable<int> choicesPerStep)
        {
            BigInteger result = 1;
            foreach (var choices in choicesPerStep)
            {
                if (choices <= 0) return BigInteger.Zero;
                result *= choices;
            }
            return result;
        }
    }
}