public class Solution {
    public int[] TwoSum(int[] nums, int target) {
            int i = 0;
            int arraysize = nums.Length;
            for(i = 0; i < arraysize; i++)
            {
                int j = i + 1;
                while(j < arraysize )
                {
                    if(nums[i] + nums[j] == target)
                    {
                        return new int[] {i, j};
                    }
                    j++;
                }
            }
            return new int[0];
    }
}
