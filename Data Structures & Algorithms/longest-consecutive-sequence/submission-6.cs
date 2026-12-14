public class Solution {
    public int LongestConsecutive(int[] nums) {
        var set = new HashSet<int>();

        foreach (var num in nums) {
            set.Add(num);
        }

        int res = 0;

        foreach (var num in set) {
            
            if (!set.Contains(num - 1)) {
                int target = num + 1;
                int len = 1;
                foreach (var curr in set) {
                    if (set.Contains(target)) {
                        ++len;
                        ++target;
                    } else {
                        break;
                    }
                }

                res = res > len ? res : len;
            }
        }

        return res;
    }
}
