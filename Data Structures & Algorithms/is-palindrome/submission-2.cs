public class Solution {
    public bool IsPalindrome(string s) {
        if (s.Length == 1) {
            return true;
        }

        var (l, r) = (0, s.Length - 1);

        while (l < r && l < s.Length && r >= 0) {
            while (l < s.Length && !char.IsLetterOrDigit(s[l])) {
                ++l;
            }
            while (r >= 0 && !char.IsLetterOrDigit(s[r])) {
                --r;
            }
            if (l >= r) {
                break;
            }

            if (char.ToLowerInvariant(s[l]) != char.ToLowerInvariant(s[r])) {
                return false;
            }

            ++l;
            --r;
        }

        return true;
    }
}
