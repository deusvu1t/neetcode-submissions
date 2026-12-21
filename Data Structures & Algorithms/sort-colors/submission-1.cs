public class Solution {
    public void SortColors(int[] nums) {
        int i = 0;
        int left = 0;
        int right = nums.Length - 1;

        while (i <= right)
        {
            if (nums[i] == 0)
            {
                (nums[left], nums[i]) = (nums[i], nums[left]);
                left++;

            }
            else if (nums[i] == 2)
            {
                (nums[right], nums[i]) = (nums[i], nums[right]);
                right--;
                continue;
            }
            i++;
        }
    }
}