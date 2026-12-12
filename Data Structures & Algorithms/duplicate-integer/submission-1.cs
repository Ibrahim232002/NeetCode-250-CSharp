public class Solution {
    public bool hasDuplicate(int[] nums) {
        for (int i = 0; i < nums.Length; i++)
        {
            int j = i + 1;
            while(j < nums.Length && nums[i] != nums[j])
            {
                j++;
            }
            if (j < nums.Length)
            return true;
        }
        return false;
    }
}