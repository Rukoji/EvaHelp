
using System.Numerics;
namespace EvaHelp.Services
{
    public interface IPermutationCalculator
    {
        BigInteger Calculate(int n, int k);
    }
}