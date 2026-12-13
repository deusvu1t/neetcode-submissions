public class Solution {
    public bool IsAnagram(string s, string t) 
    {
        if (s.Length != t.Length)
        {
            return false;
        }

        Dictionary<char, int> dict = new();

        foreach (var c in s)
        {
            dict.TryGetValue(c, out int value);
            dict[c] = value + 1;
        }

        foreach (var c in t)
        {
            dict.TryGetValue(c, out int value);
            dict[c] = value - 1;

            if (dict[c] < 0)
            {
                return false;
            }
        }

        return true;
    }
}
