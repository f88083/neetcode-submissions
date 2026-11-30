public class Solution {

    public string Encode(IList<string> strs) {
        StringBuilder encodeStr = new StringBuilder();

        foreach (var str in strs) {
            encodeStr.Append(str.Length).Append('#').Append(str);
        }

        return encodeStr.ToString();
    }

    public List<string> Decode(string s) {
        var res = new List<string>();
        int i = 0;

        while (i < s.Length) {
            int j = i;

            while (s[j] != '#') {
                ++j;
            }

            int len = int.Parse(s.Substring(i, j - i));
            i = j + 1;
            j = i + len;
            res.Add(s.Substring(i, len));
            i = j;
        }

        return res;
   }
}
