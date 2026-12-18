public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        var (l, r) = (0, numbers.Length - 1);

        while (l < r) {
            if (numbers[l] + numbers[r] == target) {
                return new int[]{ l + 1, r + 1};
            }

            if (numbers[l] + numbers[r] > target) {
                --r;
            }

            if (numbers[l] + numbers[r] < target) {
                ++l;
            }
        }

        return new int[1];
    }
}
