public class Solution {
    public int[] GetConcatenation(int[] nums) {
        var n = nums.Length;
        var newNums = new int[n * 2];

        for (int i = 0; i < n; i++)
        {
            newNums[i] = nums[i];
            newNums[i + n] = nums[i];
        }

        return newNums;
    }
}