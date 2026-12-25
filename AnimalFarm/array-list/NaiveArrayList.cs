namespace AnimalFarm.array_list;

public class NaiveArrayList<T> : IIasaList<T>
{
    private T[] arr;

    public NaiveArrayList(int capacity)
    {
        arr = new T[capacity];
    }
        
        
    public virtual bool IsEmpty()
    {
        return (arr.Length == 0)||(arr==null);
    }

    public virtual int Length()
    {
        return (arr.Length);
    }

    public virtual T GetFirst()
    {
        return (arr[0]);
    }

    public  virtual T GetLast()
    {
        return (arr[arr.Length - 1]);
    }

    public virtual void AddFirst(T x)
    {
        if (arr[0] == null)
        {
            arr[0] = x;
        }
        else
        {
            throw new Exception("No space in array.");
        }
    }

    public virtual void AddLast(T x)
    {
        if (arr[arr.Length-1] == null)
        {
            arr[arr.Length-1] = x;
        }
        else
        {
            throw new Exception("No space in array.");
        }
    }

    public virtual T RemoveFirst()
    {
        T t = arr[0];
        arr[0] = default(T);
        return t;
    }

    public virtual T RemoveLast()
    {
        T t = arr[arr.Length-1];
        arr[arr.Length-1] = default(T);
        return t;
    }

    public virtual bool IsContains(T x)
    {
        return (arr.Contains(x));
    }
    
}