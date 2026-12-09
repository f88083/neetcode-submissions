public class Solution {
    public int LongestConsecutive(int[] nums) {
        var set = new HashSet<int>();

        foreach (var num in nums) {
            set.Add(num);
        }

        int res = 0;

        // use the set to avoid n^2 condition by using for loop on the nums array
        foreach (int num in set) {
            if (!set.Contains(num - 1)) {
                int nowNum = num;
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
