public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        var prefix = new int[nums.Length];
        var postfix = new int[nums.Length];

        Array.Fill(prefix, 1);
        Array.Fill(postfix, 1);
        
        int count = nums[0];
        for (int i = 1; i < nums.Length; i++) {
            prefix[i] = count;
            count *= nums[i];
        }

        count = nums[nums.Length - 1];
        for (int i = nums.Length - 2; i >= 0; i--) {
            postfix[i] = count;
            count *= nums[i];
        }

        var res = new int[nums.Length];

        for (int i = 0; i < nums.Length; i++) {
            res[i] = prefix[i] * postfix[i];
        }

        return res;
    }
}
