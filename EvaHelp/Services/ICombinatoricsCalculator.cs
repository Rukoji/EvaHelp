using System.Numerics;

namespace EvaHelp.Services
{
    public interface ICombinatoricsCalculator
    {
        BigInteger Combinations(int n, int k);
        BigInteger Permutations(int n, int k);
        IEnumerable<int[]> EnumerateCombinations(int n, int k);

        BigInteger MultiplicationPrinciple(IEnumerable<int> choicesPerStep);
    }
}