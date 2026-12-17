
namespace EvaHelp.Services
{
    // Lists each combination as an array of indexes, e.g. [0,2,5]
    public class CombinationEnumerator : ICombinationEnumerator
    {
        public IEnumerable<int[]> Enumerate(int n, int k)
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