namespace AnimalFarm.array_list;

public class CyclicArrayList<T> : NaiveArrayList<T>
{
    public CyclicArrayList(int capacity) : base(capacity)
    {

    }

    protected override int Cell(int k)
    {
        return (head + k + arr.Length) % arr.Length;
    }

    protected override bool HasRoom(int i)
    {
        return count < arr.Length;
    }
    }


    

   