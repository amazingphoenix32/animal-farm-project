// Tester for ListStack / ListQueue (IIasaStack / IIasaQueue).
// Runs every test twice: once on top of your NodeList, once on top of the given MaximList.
// If a test passes with MaximList but fails with NodeList, the bug is in NodeList.
//
// Use: put this file next to your other files, and in Program.Main write:   Tester.RunAll();
#nullable disable

using System;
using System.Collections.Generic;
using AnimalFarm;

public static class AIStackQueueTester
{
    private static int passed = 0;
    private static int failed = 0;
    private static string current = "";

    public static void RunAll()
    {
        RunWith("NodeList",
            () => new NodeList<int>(),
            () => new NodeList<Animal>());

        RunWith("MaximList",
            () => new MaximList<int>(),
            () => new MaximList<Animal>());

        Console.WriteLine();
        Console.WriteLine("=== TOTAL: " + passed + " passed, " + failed + " failed ===");
    }

    private static void RunWith(string label, Func<IIasaList<int>> ints, Func<IIasaList<Animal>> animals)
    {
        current = label;
        Console.WriteLine();
        Console.WriteLine("---------- Running on " + label + " ----------");

        // ===== STACK =====
        StackEmptyAtStart(ints);
        StackPushMakesNotEmpty(ints);
        StackSingleElement(ints);
        StackLifoOrder(ints);
        StackTopDoesNotRemove(ints);
        StackTopFollowsPush(ints);
        StackPopUntilEmpty(ints);
        StackReuseAfterEmpty(ints);
        StackDuplicates(ints);
        StackInterleaved(ints);
        StackLarge(ints);
        StackWithAnimals(animals);
        StackRandomVsReference(ints);
        StackTwoStacksIndependent(ints);
        StackEmptyBehaviorInfo(ints);

        // ===== QUEUE =====
        QueueEmptyAtStart(ints);
        QueueInsertMakesNotEmpty(ints);
        QueueSingleElement(ints);
        QueueFifoOrder(ints);
        QueueHeadDoesNotRemove(ints);
        QueueHeadStaysUntilRemoved(ints);
        QueueRemoveUntilEmpty(ints);
        QueueReuseAfterEmpty(ints);
        QueueDuplicates(ints);
        QueueInterleaved(ints);
        QueueLarge(ints);
        QueueWithAnimals(animals);
        QueueRandomVsReference(ints);
        QueueTwoQueuesIndependent(ints);
        QueueEmptyBehaviorInfo(ints);
    }

    // ------------------------------------------------------------------ helpers

    private static void Check(bool condition, string name)
    {
        if (condition)
        {
            passed++;
            Console.WriteLine("  PASS  " + name);
        }
        else
        {
            failed++;
            Console.WriteLine("  FAIL  [" + current + "] " + name);
        }
    }

    // Runs a test body; an unexpected exception counts as a failure instead of crashing everything.
    private static void Safe(string name, Action body)
    {
        try
        {
            body();
        }
        catch (Exception e)
        {
            failed++;
            Console.WriteLine("  FAIL  [" + current + "] " + name + "  -> threw " + e.GetType().Name + ": " + e.Message);
        }
    }

    // ------------------------------------------------------------------ STACK tests

    private static void StackEmptyAtStart(Func<IIasaList<int>> f)
    {
        Safe("stack: new stack is empty", () =>
        {
            IIasaStack<int> s = new ListStack<int>(f());
            Check(s.IsEmpty(), "stack: new stack is empty");
        });
    }

    private static void StackPushMakesNotEmpty(Func<IIasaList<int>> f)
    {
        Safe("stack: push makes it not empty", () =>
        {
            IIasaStack<int> s = new ListStack<int>(f());
            s.Push(1);
            Check(!s.IsEmpty(), "stack: push makes it not empty");
        });
    }

    private static void StackSingleElement(Func<IIasaList<int>> f)
    {
        Safe("stack: single element push/top/pop", () =>
        {
            IIasaStack<int> s = new ListStack<int>(f());
            s.Push(42);
            Check(s.Top() == 42, "stack: single element, Top is 42");
            Check(s.Pop() == 42, "stack: single element, Pop returns 42");
            Check(s.IsEmpty(), "stack: single element, empty after Pop");
        });
    }

    private static void StackLifoOrder(Func<IIasaList<int>> f)
    {
        Safe("stack: LIFO order", () =>
        {
            IIasaStack<int> s = new ListStack<int>(f());
            s.Push(1); s.Push(2); s.Push(3);
            Check(s.Pop() == 3, "stack: LIFO first pop is 3");
            Check(s.Pop() == 2, "stack: LIFO second pop is 2");
            Check(s.Pop() == 1, "stack: LIFO third pop is 1");
        });
    }

    private static void StackTopDoesNotRemove(Func<IIasaList<int>> f)
    {
        Safe("stack: Top does not remove", () =>
        {
            IIasaStack<int> s = new ListStack<int>(f());
            s.Push(7); s.Push(8);
            int a = s.Top();
            int b = s.Top();
            int c = s.Top();
            Check(a == 8 && b == 8 && c == 8, "stack: calling Top 3 times keeps returning the same value");
            Check(!s.IsEmpty(), "stack: Top does not empty the stack");
            Check(s.Pop() == 8, "stack: Pop after Top still returns 8");
            Check(s.Pop() == 7, "stack: 7 still there after Top calls");
        });
    }

    private static void StackTopFollowsPush(Func<IIasaList<int>> f)
    {
        Safe("stack: Top follows latest push/pop", () =>
        {
            IIasaStack<int> s = new ListStack<int>(f());
            s.Push(1);
            Check(s.Top() == 1, "stack: Top == 1 after push 1");
            s.Push(2);
            Check(s.Top() == 2, "stack: Top == 2 after push 2");
            s.Pop();
            Check(s.Top() == 1, "stack: Top back to 1 after pop");
        });
    }

    private static void StackPopUntilEmpty(Func<IIasaList<int>> f)
    {
        Safe("stack: pop until empty", () =>
        {
            IIasaStack<int> s = new ListStack<int>(f());
            for (int i = 0; i < 5; i++) s.Push(i);
            for (int i = 0; i < 4; i++) s.Pop();
            Check(!s.IsEmpty(), "stack: not empty with 1 left");
            s.Pop();
            Check(s.IsEmpty(), "stack: empty after popping everything");
        });
    }

    private static void StackReuseAfterEmpty(Func<IIasaList<int>> f)
    {
        Safe("stack: reuse after empty", () =>
        {
            IIasaStack<int> s = new ListStack<int>(f());
            s.Push(1); s.Push(2);
            s.Pop(); s.Pop();
            Check(s.IsEmpty(), "stack: empty before reuse");
            s.Push(10); s.Push(20);
            Check(s.Top() == 20, "stack: reuse, Top is 20");
            Check(s.Pop() == 20, "stack: reuse, Pop 20");
            Check(s.Pop() == 10, "stack: reuse, Pop 10");
            Check(s.IsEmpty(), "stack: empty again after reuse");
        });
    }

    private static void StackDuplicates(Func<IIasaList<int>> f)
    {
        Safe("stack: duplicates", () =>
        {
            IIasaStack<int> s = new ListStack<int>(f());
            s.Push(5); s.Push(5); s.Push(5);
            Check(s.Pop() == 5 && s.Pop() == 5 && s.Pop() == 5, "stack: three equal values come out as three");
            Check(s.IsEmpty(), "stack: empty after popping 3 duplicates");
        });
    }

    private static void StackInterleaved(Func<IIasaList<int>> f)
    {
        Safe("stack: interleaved push/pop", () =>
        {
            IIasaStack<int> s = new ListStack<int>(f());
            s.Push(1);
            s.Push(2);
            Check(s.Pop() == 2, "stack: interleaved pop 2");
            s.Push(3);
            s.Push(4);
            Check(s.Pop() == 4, "stack: interleaved pop 4");
            Check(s.Pop() == 3, "stack: interleaved pop 3");
            Check(s.Pop() == 1, "stack: interleaved pop 1");
            Check(s.IsEmpty(), "stack: interleaved ends empty");
        });
    }

    private static void StackLarge(Func<IIasaList<int>> f)
    {
        Safe("stack: 2000 elements", () =>
        {
            IIasaStack<int> s = new ListStack<int>(f());
            int n = 2000;
            for (int i = 0; i < n; i++) s.Push(i);
            bool ok = true;
            for (int i = n - 1; i >= 0; i--)
            {
                if (s.Pop() != i) { ok = false; break; }
            }
            Check(ok, "stack: 2000 pushed, popped in exact reverse order");
            Check(s.IsEmpty(), "stack: empty after 2000 pops");
        });
    }

    private static void StackWithAnimals(Func<IIasaList<Animal>> f)
    {
        Safe("stack: with Animals", () =>
        {
            IIasaStack<Animal> s = new ListStack<Animal>(f());
            Animal boxer = new Horse("Boxer", "brown", 950);
            Animal napoleon = new Pig("Napoleon", "pink", 200);
            Animal moses = new Raven("Moses", "black", 1);
            s.Push(boxer); s.Push(napoleon); s.Push(moses);
            Check(ReferenceEquals(s.Top(), moses), "stack: animals, Top is Moses (same object)");
            Check(ReferenceEquals(s.Pop(), moses), "stack: animals, Pop Moses");
            Check(ReferenceEquals(s.Pop(), napoleon), "stack: animals, Pop Napoleon");
            Check(ReferenceEquals(s.Pop(), boxer), "stack: animals, Pop Boxer");
            Check(s.IsEmpty(), "stack: animals, empty at end");
        });
    }

    // Random operations, compared against C#'s built-in Stack<int>.
    private static void StackRandomVsReference(Func<IIasaList<int>> f)
    {
        Safe("stack: random ops vs built-in Stack", () =>
        {
            Random rnd = new Random(12345);
            IIasaStack<int> mine = new ListStack<int>(f());
            Stack<int> reference = new Stack<int>();
            bool ok = true;
            for (int step = 0; step < 3000 && ok; step++)
            {
                int op = rnd.Next(4);
                if (op == 0 || reference.Count == 0)
                {
                    int v = rnd.Next(1000);
                    mine.Push(v); reference.Push(v);
                }
                else if (op == 1)
                {
                    if (mine.Pop() != reference.Pop()) ok = false;
                }
                else if (op == 2)
                {
                    if (mine.Top() != reference.Peek()) ok = false;
                }
                else
                {
                    if (mine.IsEmpty() != (reference.Count == 0)) ok = false;
                }
                if (mine.IsEmpty() != (reference.Count == 0)) ok = false;
            }
            Check(ok, "stack: 3000 random operations match the built-in Stack");
        });
    }

    private static void StackTwoStacksIndependent(Func<IIasaList<int>> f)
    {
        Safe("stack: two stacks independent", () =>
        {
            IIasaStack<int> a = new ListStack<int>(f());
            IIasaStack<int> b = new ListStack<int>(f());
            a.Push(1); a.Push(2);
            b.Push(100);
            Check(a.Pop() == 2, "stack: stack A unaffected by B");
            Check(b.Top() == 100, "stack: stack B unaffected by A");
            Check(!a.IsEmpty() && !b.IsEmpty(), "stack: both still non-empty");
        });
    }

    // Not pass/fail: the contract doesn't say what happens on an empty stack. Just reports what yours does.
    private static void StackEmptyBehaviorInfo(Func<IIasaList<int>> f)
    {
        IIasaStack<int> s = new ListStack<int>(f());
        string popResult, topResult;
        try { popResult = "returned " + s.Pop(); } catch (Exception e) { popResult = "threw " + e.GetType().Name; }
        try { topResult = "returned " + s.Top(); } catch (Exception e) { topResult = "threw " + e.GetType().Name; }
        Console.WriteLine("  INFO  [" + current + "] stack Pop on empty: " + popResult + " | Top on empty: " + topResult);
    }

    // ------------------------------------------------------------------ QUEUE tests

    private static void QueueEmptyAtStart(Func<IIasaList<int>> f)
    {
        Safe("queue: new queue is empty", () =>
        {
            IIasaQueue<int> q = new ListQueue<int>(f());
            Check(q.IsEmpty(), "queue: new queue is empty");
        });
    }

    private static void QueueInsertMakesNotEmpty(Func<IIasaList<int>> f)
    {
        Safe("queue: insert makes it not empty", () =>
        {
            IIasaQueue<int> q = new ListQueue<int>(f());
            q.Insert(1);
            Check(!q.IsEmpty(), "queue: insert makes it not empty");
        });
    }

    private static void QueueSingleElement(Func<IIasaList<int>> f)
    {
        Safe("queue: single element", () =>
        {
            IIasaQueue<int> q = new ListQueue<int>(f());
            q.Insert(42);
            Check(q.Head() == 42, "queue: single element, Head is 42");
            Check(q.Remove() == 42, "queue: single element, Remove returns 42");
            Check(q.IsEmpty(), "queue: single element, empty after Remove");
        });
    }

    private static void QueueFifoOrder(Func<IIasaList<int>> f)
    {
        Safe("queue: FIFO order", () =>
        {
            IIasaQueue<int> q = new ListQueue<int>(f());
            q.Insert(1); q.Insert(2); q.Insert(3);
            Check(q.Remove() == 1, "queue: FIFO first out is 1");
            Check(q.Remove() == 2, "queue: FIFO second out is 2");
            Check(q.Remove() == 3, "queue: FIFO third out is 3");
        });
    }

    private static void QueueHeadDoesNotRemove(Func<IIasaList<int>> f)
    {
        Safe("queue: Head does not remove", () =>
        {
            IIasaQueue<int> q = new ListQueue<int>(f());
            q.Insert(7); q.Insert(8);
            int a = q.Head();
            int b = q.Head();
            int c = q.Head();
            Check(a == 7 && b == 7 && c == 7, "queue: calling Head 3 times keeps returning the same value");
            Check(!q.IsEmpty(), "queue: Head does not empty the queue");
            Check(q.Remove() == 7, "queue: Remove after Head still returns 7");
            Check(q.Remove() == 8, "queue: 8 still there after Head calls");
        });
    }

    private static void QueueHeadStaysUntilRemoved(Func<IIasaList<int>> f)
    {
        Safe("queue: Head unchanged by Insert", () =>
        {
            IIasaQueue<int> q = new ListQueue<int>(f());
            q.Insert(1);
            q.Insert(2);
            q.Insert(3);
            Check(q.Head() == 1, "queue: Head is still 1 after inserting 2 and 3");
            q.Remove();
            Check(q.Head() == 2, "queue: Head becomes 2 after Remove");
        });
    }

    private static void QueueRemoveUntilEmpty(Func<IIasaList<int>> f)
    {
        Safe("queue: remove until empty", () =>
        {
            IIasaQueue<int> q = new ListQueue<int>(f());
            for (int i = 0; i < 5; i++) q.Insert(i);
            for (int i = 0; i < 4; i++) q.Remove();
            Check(!q.IsEmpty(), "queue: not empty with 1 left");
            Check(q.Head() == 4, "queue: last one left is 4");
            q.Remove();
            Check(q.IsEmpty(), "queue: empty after removing everything");
        });
    }

    private static void QueueReuseAfterEmpty(Func<IIasaList<int>> f)
    {
        Safe("queue: reuse after empty", () =>
        {
            IIasaQueue<int> q = new ListQueue<int>(f());
            q.Insert(1); q.Insert(2);
            q.Remove(); q.Remove();
            Check(q.IsEmpty(), "queue: empty before reuse");
            q.Insert(10); q.Insert(20);
            Check(q.Head() == 10, "queue: reuse, Head is 10");
            Check(q.Remove() == 10, "queue: reuse, Remove 10");
            Check(q.Remove() == 20, "queue: reuse, Remove 20");
            Check(q.IsEmpty(), "queue: empty again after reuse");
        });
    }

    private static void QueueDuplicates(Func<IIasaList<int>> f)
    {
        Safe("queue: duplicates", () =>
        {
            IIasaQueue<int> q = new ListQueue<int>(f());
            q.Insert(5); q.Insert(5); q.Insert(5);
            Check(q.Remove() == 5 && q.Remove() == 5 && q.Remove() == 5, "queue: three equal values come out as three");
            Check(q.IsEmpty(), "queue: empty after removing 3 duplicates");
        });
    }

    private static void QueueInterleaved(Func<IIasaList<int>> f)
    {
        Safe("queue: interleaved insert/remove", () =>
        {
            IIasaQueue<int> q = new ListQueue<int>(f());
            q.Insert(1);
            q.Insert(2);
            Check(q.Remove() == 1, "queue: interleaved remove 1");
            q.Insert(3);
            q.Insert(4);
            Check(q.Remove() == 2, "queue: interleaved remove 2");
            Check(q.Remove() == 3, "queue: interleaved remove 3");
            Check(q.Remove() == 4, "queue: interleaved remove 4");
            Check(q.IsEmpty(), "queue: interleaved ends empty");
        });
    }

    private static void QueueLarge(Func<IIasaList<int>> f)
    {
        Safe("queue: 2000 elements", () =>
        {
            IIasaQueue<int> q = new ListQueue<int>(f());
            int n = 2000;
            for (int i = 0; i < n; i++) q.Insert(i);
            bool ok = true;
            for (int i = 0; i < n; i++)
            {
                if (q.Remove() != i) { ok = false; break; }
            }
            Check(ok, "queue: 2000 inserted, removed in exact same order");
            Check(q.IsEmpty(), "queue: empty after 2000 removes");
        });
    }

    private static void QueueWithAnimals(Func<IIasaList<Animal>> f)
    {
        Safe("queue: with Animals", () =>
        {
            IIasaQueue<Animal> q = new ListQueue<Animal>(f());
            Animal boxer = new Horse("Boxer", "brown", 950);
            Animal napoleon = new Pig("Napoleon", "pink", 200);
            Animal moses = new Raven("Moses", "black", 1);
            q.Insert(boxer); q.Insert(napoleon); q.Insert(moses);
            Check(ReferenceEquals(q.Head(), boxer), "queue: animals, Head is Boxer (same object)");
            Check(ReferenceEquals(q.Remove(), boxer), "queue: animals, Remove Boxer");
            Check(ReferenceEquals(q.Remove(), napoleon), "queue: animals, Remove Napoleon");
            Check(ReferenceEquals(q.Remove(), moses), "queue: animals, Remove Moses");
            Check(q.IsEmpty(), "queue: animals, empty at end");
        });
    }

    // Random operations, compared against C#'s built-in Queue<int>.
    private static void QueueRandomVsReference(Func<IIasaList<int>> f)
    {
        Safe("queue: random ops vs built-in Queue", () =>
        {
            Random rnd = new Random(54321);
            IIasaQueue<int> mine = new ListQueue<int>(f());
            Queue<int> reference = new Queue<int>();
            bool ok = true;
            for (int step = 0; step < 3000 && ok; step++)
            {
                int op = rnd.Next(4);
                if (op == 0 || reference.Count == 0)
                {
                    int v = rnd.Next(1000);
                    mine.Insert(v); reference.Enqueue(v);
                }
                else if (op == 1)
                {
                    if (mine.Remove() != reference.Dequeue()) ok = false;
                }
                else if (op == 2)
                {
                    if (mine.Head() != reference.Peek()) ok = false;
                }
                else
                {
                    if (mine.IsEmpty() != (reference.Count == 0)) ok = false;
                }
                if (mine.IsEmpty() != (reference.Count == 0)) ok = false;
            }
            Check(ok, "queue: 3000 random operations match the built-in Queue");
        });
    }

    private static void QueueTwoQueuesIndependent(Func<IIasaList<int>> f)
    {
        Safe("queue: two queues independent", () =>
        {
            IIasaQueue<int> a = new ListQueue<int>(f());
            IIasaQueue<int> b = new ListQueue<int>(f());
            a.Insert(1); a.Insert(2);
            b.Insert(100);
            Check(a.Remove() == 1, "queue: queue A unaffected by B");
            Check(b.Head() == 100, "queue: queue B unaffected by A");
            Check(!a.IsEmpty() && !b.IsEmpty(), "queue: both still non-empty");
        });
    }

    // Not pass/fail: the contract doesn't say what happens on an empty queue. Just reports what yours does.
    private static void QueueEmptyBehaviorInfo(Func<IIasaList<int>> f)
    {
        IIasaQueue<int> q = new ListQueue<int>(f());
        string removeResult, headResult;
        try { removeResult = "returned " + q.Remove(); } catch (Exception e) { removeResult = "threw " + e.GetType().Name; }
        try { headResult = "returned " + q.Head(); } catch (Exception e) { headResult = "threw " + e.GetType().Name; }
        Console.WriteLine("  INFO  [" + current + "] queue Remove on empty: " + removeResult + " | Head on empty: " + headResult);
    }
}
