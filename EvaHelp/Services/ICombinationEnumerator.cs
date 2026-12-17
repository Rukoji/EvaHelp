
namespace EvaHelp.Services
{
    public interface ICombinationEnumerator
    {
        IEnumerable<int[]> Enumerate(int n, int k);
    }
}