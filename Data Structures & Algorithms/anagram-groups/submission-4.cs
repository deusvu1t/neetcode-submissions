public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        List<List<string>> groups = [];
        Dictionary<string, List<string>> dict = [];

        for (int i = 0; i < strs.Length; i++)
        {
            string str = strs[i];

            int[] counter = new int[26];

            for (int j = 0; j < str.Length; j++)
            {
                counter[str[j] - 'a']++;
            }

            var key = "";

            for (int k = 0; k < counter.Length; k++)
            {
                if (counter[k] != 0)
                {
                    key += (char)(k + 'a');
                    key += counter[k];
                }
            }

            if (dict.TryGetValue(key, out List<string> group))
            {
                group.Add(str);
            }
            else
            {
                dict[key] = new List<string>() { str };
            }
        }

        foreach (var group in dict.Values)
        {
            groups.Add(group);
        }

        return groups;
    }
}

