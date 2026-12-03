public class Solution {
    public List<List<int>> CombinationSum(int[] nums, int target) {
        var results = new List<List<int>>();
        Array.Sort(nums);

        Backtrack(nums, target, 0, new List<int>(), results);
        return results;
    }

    private void Backtrack(int[] nums, int remaining, int startIndex, List<int> current,
                           List<List<int>> results) {
        if (remaining == 0) {
            results.Add(new List<int>(current));
            return;
        }

        for (int i = startIndex; i < nums.Length; i++) {
            if (nums[i] > remaining) {
                break;
            }

            current.Add(nums[i]);
            // Pass 'i' because the same element can be chosen multiple times.
            Backtrack(nums, remaining - nums[i], i, current, results);
            current.RemoveAt(current.Count - 1);
        }
    }
}
