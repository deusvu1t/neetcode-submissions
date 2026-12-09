public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        StringBuilder strBuilder = new StringBuilder("");
        string word = strs[0];
        for (int i = 0; i < word.Length; i++)
        {
            for (int l = 1; l < strs.Length; l++){
                if(i >= strs[l].Length || word[i] != strs[l][i])
                {
                    return strBuilder.ToString();
                }
            }
            strBuilder.Append(word[i]);
        }
        return strBuilder.ToString();;
    }
}