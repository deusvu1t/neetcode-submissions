public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        string str = "";
        string word = strs[0];
        for (int i = 0; i < word.Length; i++)
        {
            for (int l = 1; l < strs.Length; l++){
                if(i >= strs[l].Length || word[i] != strs[l][i])
                {
                    return str;
                }
            }
            str += word[i];
        }
        return str;
    }
}