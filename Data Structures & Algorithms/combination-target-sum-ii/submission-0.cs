public class Solution {
    public List<List<int>> CombinationSum2(int[] candidates, int target) {
        List<List<int>> results = new List<List<int>>();
        Array.Sort(candidates);
        Backtrack(candidates, target, 0, new List<int>(), results);
        return results;
    }

    private void Backtrack(int[] candidates, int remaining, int startIndex, List<int> current,
                           List<List<int>> results) {
        if (remaining == 0) {
            results.Add(new List<int>(current));
            return;
        }

        for (int i = startIndex; i < candidates.Length; i++) {
            // Skip duplicate elements at the same decision level
            if (i > startIndex && candidates[i] == candidates[i - 1]) {
                continue;
            }

            // Prune branches that exceed the remaining target
            if (candidates[i] > remaining) {
                break;
            }

            current.Add(candidates[i]);
            Backtrack(candidates, remaining - candidates[i], i + 1, current, results);
            current.RemoveAt(current.Count - 1);
        }
    }
}
