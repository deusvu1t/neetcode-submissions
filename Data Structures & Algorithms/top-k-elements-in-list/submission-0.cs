public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> pair = new();

        foreach (int num in nums)
        {
            pair.TryGetValue(num, out int value);
            pair[num] = value + 1;
        }

        return pair
            .OrderByDescending(pair => pair.Value)
            .Take(k)
            .Select(pair => pair.Key)
            .ToArray();
    }
}
