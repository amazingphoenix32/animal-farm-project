namespace AnimalFarm.array_list;

public class CyclicArrayList<T> : NaiveArrayList<T>
{
    private int front;
    private int rear;
    private T[] arr;
    public CyclicArrayList(int capacity) : base(capacity)
    {
        front = 0;
        rear = 0;
        arr = new T[capacity];
    }
    

    public override bool IsEmpty()
    {
        return (arr[rear] == null && arr[front] == null);
    }

    public override int Length()
    {
        return (arr.Length);
    }

    public override T GetFirst()
    {
        return (arr[front]);
    }

    public override T GetLast()
    {
        return (arr[rear]);
    }

    public override void AddFirst(T x)
    {
        if ((front + 1) % Length() == rear)
        {
            return;}
        else
        {
            arr[front] = x;

            front = (front + 1) % Length();
        }
    }

    public override void AddLast(T x)
    {
        if ((rear + 1) % Length() == front)
        {
            return;
        }
        else
        {
            arr[rear] = x;
            rear = (rear + 1) % Length();
        }
    }

    public override T RemoveFirst()
    {
        T t = arr[front];
        arr[front] = default(T);
        return t;
    }

    public override T RemoveLast()
    {
        T t = arr[rear];
        arr[rear] = default(T);
        return t;
    }

    public override bool IsContains(T x)
    {
        return (arr.Contains(x));
    }
}