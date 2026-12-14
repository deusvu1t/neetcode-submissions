public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        List<List<string>> groups = [];
        HashSet<string> seen = [];

        for (int i = 0; i < strs.Length; i++)
        {
            string str1 = strs[i];

            if (!seen.Add(str1))
            {
                continue;
            }

            List<string> group = [str1];
            for (int j = i + 1; j < strs.Length; j++)
            {
                string str2 = strs[j];

                if (IsAnagram(str1, str2))
                {
                    seen.Add(str2);
                    group.Add(str2);
                }
            }

            groups.Add(group);
        }

        return groups;
    }

    static bool IsAnagram(string str1, string str2)
    {
        if (str1.Length != str2.Length)
        {
            return false;
        }

        int[] counts = new int[26];

        for (int i = 0; i < str1.Length; i++)
        {
            counts[str1[i] - 'a']++;
            counts[str2[i] - 'a']--;
        }

        for (int i = 0; i < counts.Length; i++)
        {
            if (counts[i] != 0)
            {
                return false;
            }
        }

        return true;
    }
}

