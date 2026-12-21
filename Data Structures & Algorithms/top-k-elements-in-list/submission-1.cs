public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> pair = new();

        foreach (int num in nums)
        {
            pair.TryGetValue(num, out int value);
            pair[num] = value + 1;
        }

        List<int>[] buckets = new List<int>[nums.Length + 1];

        foreach (var (number, count) in pair)
        {
            if (buckets[count] is null)
            {
                buckets[count] = new List<int> { number };
                continue;
            }

            buckets[count].Add(number);
        }

        var result = new int[k];
        int written = 0;
        for (int i = buckets.Length - 1; i >= 1; i--)
        {
            if (buckets[i] is null)
            {
                continue;
            }

            foreach (var number in buckets[i])
            {
                result[written] = number;
                written++;

                if (written == k)
                {
                    return result;
                }
            }
        }

        return result;
    }
}
