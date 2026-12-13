public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        string str = strs[0];
        int n = strs.Min(str => str.Length);

        for (int i = 0; i < n; i++)
        {
            char letter = str[i];

            for (int j = 1; j < strs.Length; j++)
            {
                if (strs[j][i] != letter)
                {
                    return str[..i];
                }
            }
        }

        return str[..n];
    }
}