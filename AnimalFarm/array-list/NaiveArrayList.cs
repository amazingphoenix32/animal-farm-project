namespace AnimalFarm.array_list;

public class NaiveArrayList<T> : IIasaList<T>
{
    protected T[] arr;
    protected int head;
    protected int count;

    public NaiveArrayList(int capacity)
    {
        arr = new T[capacity];
        head = 0; 
        count = 0;
    }

    protected virtual int Cell(int k) { return head + k; }

    public int Length() { return count; }
    public T GetFirst()
    {
        return arr[Cell(0)];
    }

    public T GetLast()
    {
        return arr[Cell(count - 1)];
    }

    public void AddFirst(T x)
    {
        int i = Cell(-1);
        if (!HasRoom(i))
            throw new Exception("AddFirst failed. Not enough room");
        arr[i] = x;
        head = i;
        count++;
    }

    public void AddLast(T x)
    {
        int i = Cell(count);
        if (!HasRoom(i))
            throw new Exception("AddLast failed. Not enough room");
        arr[i] = x;
        count++;
    }

    public T RemoveFirst()
    {
        T first = arr[Cell(0)];
        head = Cell(1);
        count -= 1;
        return first;
    }

    public T RemoveLast()
    {
        T last = arr[Cell(count - 1)];
        count -= 1;
        
        return last;
    }

    public bool IsContains(T x)
    {
        for (int k = 0; k < count; k++)
        {
            if (arr[Cell(k)].Equals(x))
            {
                return true;
            }
        }
        return false;
    }

    public bool IsEmpty() { return count == 0; }
    
    protected virtual bool HasRoom(int i)
    {
        return i >= 0 && i < arr.Length;
        
    }
}

