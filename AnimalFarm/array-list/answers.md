1) List capacity predictions
A.  After 1 call of AddFirst and 99 calls of AddLast (or 100 calls of AddLast if we never called AddFirst)
B. 100 if you call AddFirst and AddLast 99 times or if you call AddLast 100 times
 
2) NodeList complication
O(1): {
IsEmpty, GetFirst, AddFirst, RemoveFirst
}
Length- O(N) because it goes in a for loop all the way to the last Node.
GetLast - O(N) because it goes in a for loop all the way to the last Node.
AddLast - O(N) because it calls a helper function I made which goes in a for loop all the way to the last Node.
RemoveLast - O(N) because it goes in a for loop all the way to the last Node.
IsContains - O(N) because it goes in a for loop all the way to the last Node.
ToString - O(N) because it goes in a for loop all the way to the last Node.
3) Nodelist better?
A nodelist is better than array lists in the sense that it does not have a fixed size, so that you can store an unexpected number of values.

4) Good use of OOP?
I believe this assignment is a good use of OOP as the cyclic arraylist does need most of the functions of the naive arraylist unchanged and I only needed to override 2 functions. I think the way I initially wrote NaiveArrayList made it impossible to base CyclicArrayList off of it but that is because I wrote it completely broken and bad and only able to hold 2 items, but once I wrote it as like working with a count value held that made it much easier to make the cyclic arraylist.