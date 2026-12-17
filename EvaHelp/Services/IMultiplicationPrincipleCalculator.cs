
using System.Numerics;
namespace EvaHelp.Services
{
    public interface IMultiplicationPrincipleCalculator
    {
        BigInteger Calculate(IEnumerable<int> choicesPerStep);
    }
}