public class MyHashMap
{
    private int[] set;
    public MyHashMap()
    {
        set = new int[1000001];
        Array.Fill(set, -1);
    }

    public void Put(int key, int value)
    {
        set[key] = value;
    }

    public int Get(int key)
    {
        return set[key];
    }

    public void Remove(int key)
    {
        set[key] = -1;
    }
}


/**
 * Your MyHashMap object will be instantiated and called as such:
 * MyHashMap obj = new MyHashMap();
 * obj.Put(key,value);
 * int param_2 = obj.Get(key);
 * obj.Remove(key);
 */