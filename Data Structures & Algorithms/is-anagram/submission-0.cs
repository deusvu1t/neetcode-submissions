public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length)
        {
            return false;
        }

        Dictionary<char, int> dict = new ();

        foreach (char c in s)
        {
            dict.TryGetValue(c, out int value);
            dict[c] = value + 1;
        }

        foreach(char c in t)
        {
            dict.TryGetValue(c, out int value);
            if (value == 0)
            {
                return false;
            }
            dict[c] -= 1;
        }

        return true;
    }
}
