public class Solution 
{
    public List<List<string>> GroupAnagrams(string[] strs) 
    {
        List<List<string>> anagrams = new();
        Dictionary<string, List<string>> dict = new();

        foreach (var str in strs)
        {
            var chars = str.ToCharArray();
            Array.Sort(chars);
            var key = new string(chars);

            if (dict.TryGetValue(key, out List<string> value))
            {
                value.Add(str);
            }
            else
            {
                dict[key] = new List<string>() { str };
            }
        }

        foreach (var key in dict.Keys)
        {
            anagrams.Add(dict[key]);
        }

        return anagrams;
    }
}
