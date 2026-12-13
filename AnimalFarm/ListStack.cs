namespace AnimalFarm;

public class ListStack<T> : IIasaStack<T>
{
    private IIasaList<T> list;

    public ListStack(IIasaList<T> list)
    {
        this.list = list;
    }
    
    public void Push(T x)
    {
        list.AddFirst(x);
    }

    public T Pop()
    {
        return list.RemoveFirst();
    }

    public T Top()
    {
        return list.GetFirst();
    }

    public bool IsEmpty()
    {
        return list.IsEmpty();
    }
}