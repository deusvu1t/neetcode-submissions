public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> dict = [];

        for (int i = 0; i < nums.Length; i++)
        {
            int need = target - nums[i];

            if (dict.TryGetValue(need, out int index))
            {
                return [index, i];
            }

            dict[nums[i]] = i;
        }

        return [-1, -1];
    }
}
