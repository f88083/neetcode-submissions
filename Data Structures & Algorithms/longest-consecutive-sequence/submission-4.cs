public class Solution {
    public int LongestConsecutive(int[] nums) {
        var set = new HashSet<int>();

        foreach (var num in nums) {
            set.Add(num);
        }

        int res = 0;

        for (int i = 0; i < nums.Length; i++) {
            if (!set.Contains(nums[i] - 1)) {
                int nowNum = nums[i];
                int tempRes = 0;
                while (set.Contains(nowNum)) {
                    ++tempRes;
                    ++nowNum;
                }
                res = tempRes > res ? tempRes : res;
            }
        }
        return res;
    }
}
