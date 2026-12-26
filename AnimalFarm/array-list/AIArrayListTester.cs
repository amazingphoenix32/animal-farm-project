namespace AnimalFarm.array_list;

public class AIArrayListTester
{
     public static void Run()
    {
        Console.WriteLine("--- Naive ---");
        Basic(new NaiveArrayList<int>(5));
        Full(new NaiveArrayList<int>(5));

        Console.WriteLine("--- Cyclic ---");
        Basic(new CyclicArrayList<int>(5));
        Full(new CyclicArrayList<int>(5));
        Wrapping();

        Console.WriteLine("Done");
    }

    static void Basic(IIasaList<int> list)
    {
        Check(list.IsEmpty(), "new list is empty");
        Check(list.Length() == 0, "new length is 0");
        Check(!list.IsContains(0), "empty list has no 0");

        list.AddLast(1);
        list.AddLast(2);
        Check(list.RemoveFirst() == 1, "RemoveFirst");
        list.AddFirst(0);                       // list: 0, 2

        Check(list.Length() == 2, "length is 2");
        Check(list.GetFirst() == 0, "GetFirst");
        Check(list.GetLast() == 2, "GetLast");
        Check(list.IsContains(0), "contains 0");
        Check(!list.IsContains(1), "removed item is gone");
        Check(list.RemoveLast() == 2, "RemoveLast");
        Check(list.RemoveFirst() == 0, "remove only item");
        Check(list.IsEmpty(), "empty again");

        list.AddLast(7);
        Check(list.GetFirst() == 7 && list.GetLast() == 7, "one item");
    }

    static void Full(IIasaList<int> list)
    {
        int added = 0;
        while (added < 100 && !Throws(() => list.AddLast(1))) added++;
        while (added < 100 && !Throws(() => list.AddFirst(2))) added++;

        Check(added == 5, "fits exactly 5");
        Check(list.Length() == 5, "full length is 5");
        Check(Throws(() => list.AddLast(3)), "full AddLast throws");
        Check(Throws(() => list.AddFirst(3)), "full AddFirst throws");
    }

    static void Wrapping()
    {
        var a = new CyclicArrayList<int>(5);
        for (int i = 1; i <= 5; i++) a.AddLast(i);
        for (int i = 1; i <= 5; i++) Check(a.RemoveFirst() == i, "AddLast order " + i);

        var b = new CyclicArrayList<int>(5);
        for (int i = 1; i <= 5; i++) b.AddFirst(i);
        for (int i = 1; i <= 5; i++) Check(b.RemoveLast() == i, "AddFirst order " + i);

        var c = new CyclicArrayList<int>(3);
        c.AddLast(0);
        c.AddLast(1);
        for (int i = 2; i < 20; i++)
        {
            c.AddLast(i);
            Check(c.IsContains(i), "contains after wrap " + i);
            Check(c.RemoveFirst() == i - 2, "rotation " + i);
        }
    }

    static bool Throws(Action action)
    {
        try { action(); return false; }
        catch (Exception e) when (e.Message.Contains("Not enough room")) { return true; }
    }

    static void Check(bool ok, string name)
    {
        if (!ok) Console.WriteLine("FAIL: " + name);
    }
}