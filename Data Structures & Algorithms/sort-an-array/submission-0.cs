public class Solution {
    public int[] SortArray(int[] nums) {
        if (nums.Length == 1)
        {
            return nums;
        }

        int length = nums.Length;
        int[] result = new int[length];
        int left = 0;
        int right = 0;
        int mid = length / 2;
        int write = 0;

        int[] leftArray = SortArray(nums[..mid]);
        int[] rightArray = SortArray(nums[mid..]);

        while (left < leftArray.Length && right < rightArray.Length)
        {
            if (leftArray[left] < rightArray[right])
            {
                result[write] = leftArray[left];
                left++;
            }
            else
            {
                result[write] = rightArray[right];
                right++;
            }

            write++;
        }

        while (left < leftArray.Length)
        {
            result[write] = leftArray[left];
            left++;
            write++;
        }

        while (right < rightArray.Length)
        {
            result[write] = rightArray[right];
            right++;
            write++;
        }

        return result;
    }
}