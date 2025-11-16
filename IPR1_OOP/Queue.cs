namespace IPR1_OOP;

public class Queue
{
    private string[] _ring;
    private int n;
    private int head, tail;
    public int Count;

    public Queue()
    {
        n = 4;
        _ring = new string[n];
        head = tail = 0;
        Count = 0;
    }
    public bool IsEmpty
    {
        get
        {
            if (Count==0) return true;
            else return false;
        }
    }
    public void Push(string t)
    {
        int current = head;
        if (current > n - 1) Extend();
        _ring[current] = t;
        head = current+1;
        
        Count++;
    }
    public void Pop()
    {
        if (Count == 0) throw new Exception("Queue is empty");
        int current = tail;
        if (current > n-1) current = 0;
        tail = current;

        Count--;

        _ring = _ring.Skip(1).ToArray();
        n -= 1;
    }
    private void Extend()
    {
        n += 1;
        string[] _oldRing = _ring.Clone() as string[];
        _ring = new string[n];
        head = tail = 0;
        Count = 0;
        foreach (String s in _oldRing) { Push(s); }
    }
    
    public int Length
    {
        get { return _ring.Length; }
    }
    public override string ToString() =>  string.Join(",",_ring);
}