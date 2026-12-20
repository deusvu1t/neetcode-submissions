public class Node
{
    public int Key { get; set; }
    public int Value { get; set; }
    public Node? Next { get; set; }
}

public class MyHashMap
{
    private Node?[] map;
    public MyHashMap()
    {
        map = new Node[10];
    }

    public void Put(int key, int value)
    {
        int index = key % 10;

        if (map[index] == null)
        {
            map[index] = new Node() { Key = key, Value = value };
            return;
        }

        var current = map[index];
        var last = current;

        while (current != null)
        {
            if (current.Key == key)
            {
                current.Value = value;
                return;
            }

            last = current;
            current = current.Next;
        }

        last.Next = new Node() { Key = key, Value = value };
    }

    public int Get(int key)
    {
        int index = key % 10;

        if (map[index] != null)
        {
            var current = map[index];

            while (current != null)
            {
                if (current.Key == key)
                {
                    return current.Value;
                }

                current = current.Next;
            }
        }

        return -1;
    }

    public void Remove(int key)
    {
        int index = key % 10;

        if (map[index] == null)
        {
            return;
        }

        if (map[index].Key == key)
        {
            map[index] = map[index].Next;
            return;
        }

        var current = map[index];
        Node prev = current;

        while (current != null)
        {
            if (current.Key == key)
            {
                prev.Next = current.Next;
                return;
            }

            prev = current;
            current = current.Next;
        }
    }
}
