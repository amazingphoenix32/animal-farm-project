public interface IIasaList<T>
{
    bool IsEmpty();          // true when the list holds nothing
    int Length();            // how many values the list holds

    T GetFirst();            // the first value; the list is not changed
    T GetLast();             // the last value; the list is not changed

    void AddFirst(T x);      // x becomes the first value
    void AddLast(T x);       // x becomes the last value

    T RemoveFirst();         // takes the first value out and returns it
    T RemoveLast();          // takes the last value out and returns it

    bool IsContains(T x);    // true when some value in the list Equals x
}