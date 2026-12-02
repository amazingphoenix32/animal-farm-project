// A ready list, for building your stack and your queue while your own NodeList is not finished.
// It signs the same contract, IIasaList<T>, so the two can be swapped by changing one word.
// Inside it is not a list of Node<T>: it wraps C#'s own LinkedList<T> and passes every call on.
// Given. Do not change this file.
#nullable disable   // ignore this line

using System.Collections.Generic;

public class MaximList<T> : IIasaList<T>
{
    private LinkedList<T> list;

    public MaximList()
    {
        list = new LinkedList<T>();
    }

    public bool IsEmpty()
    {
        return list.Count == 0;
    }

    public int Length()
    {
        return list.Count;
    }

    // The four below assume the list is not empty, like yours.
    public T GetFirst()
    {
        return list.First.Value;
    }

    public T GetLast()
    {
        return list.Last.Value;
    }

    public void AddFirst(T x)
    {
        list.AddFirst(x);
    }

    public void AddLast(T x)
    {
        list.AddLast(x);
    }

    public T RemoveFirst()
    {
        T value = list.First.Value;
        list.RemoveFirst();
        return value;
    }

    public T RemoveLast()
    {
        T value = list.Last.Value;
        list.RemoveLast();
        return value;
    }

    public bool IsContains(T x)
    {
        return list.Contains(x);
    }

    public override string ToString()
    {
        return "[" + string.Join(", ", list) + "]";
    }
}
