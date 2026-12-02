namespace AnimalFarm;

public class ListQueue<T> : IIasaQueue<T>
{
    private IIasaList<T> list;
    public ListQueue(IIasaList<T> list)
    {
        this.list = list;
    }
    
    
    public void Insert(T x)
    {

        list.AddLast(x);

    }

    public T Remove()
    {
        return list.RemoveFirst();
        
    }

    public T Head()
    {
        return list.GetFirst();
    }

    public bool IsEmpty()
    {
        return list.IsEmpty();
    }
}