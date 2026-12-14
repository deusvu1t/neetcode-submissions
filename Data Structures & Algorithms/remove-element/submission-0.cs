public class Solution {
    public int RemoveElement(int[] nums, int val) {
        int write = 0;
        int read = 0;

        while (read < nums.Length)
        {
            if (nums[read] != val)
            {
                (nums[write], nums[read]) = (nums[read], nums[write]);
                write++;
            }
            read++;
        }

        return write;
    }
}