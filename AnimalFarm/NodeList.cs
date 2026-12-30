
 
public class NodeList<T> : IIasaList<T>
{
    public Node<T> firstNode;

    public NodeList()
    {
        firstNode = null;
    }


    public bool IsEmpty()
    {
        if (firstNode == null)
        {
            return true;
        }

        return false;

    }

    public int Length()
    {
        if (firstNode == null)
        {
            return 0;
        }

        int i = 0;
        for (Node<T> thisNode = firstNode; thisNode != null; thisNode = thisNode.GetNext())
        {
            i++;
        }

        return i;
    }

    public T GetFirst()
    {
        if (firstNode == null)
        {
            return default;}
        return firstNode.GetValue();
    }

    public T GetLast()
    {   
        for (Node<T> thisNode = firstNode; thisNode != null; thisNode = thisNode.GetNext())
        {
            if (!thisNode.HasNext())
            {
                return thisNode.GetValue();
            }
        }

        if(firstNode!=null)
        {
            return firstNode.GetValue();
        }

        return default;


    }


    protected Node<T> GetLastNode()
    {
        if (firstNode == null)
        {
            ;}
            for (Node<T> thisNode = firstNode; thisNode != null; thisNode = thisNode.GetNext())
        {
            if (!thisNode.HasNext())
            {
                return thisNode;
            }
        }

        return firstNode;
    }

    public void AddFirst(T x)
    {
        if (this.IsEmpty())
        {
            firstNode = new Node<T>(x);
            return;
        }
        Node<T> secondNode = firstNode;
        firstNode = new Node<T>(x, secondNode);
    }

    public void AddLast(T x)
    {
        if (this.IsEmpty())
        {
            firstNode = new Node<T>(x);
            return;
        }
        Node<T> lastNode = this.GetLastNode();
        
        Node<T> newLast = new Node<T>(x);
        lastNode.SetNext(newLast);
    }

    public T RemoveFirst()
    {
        T ogValue = firstNode.GetValue();
        firstNode = firstNode.GetNext();
        return ogValue;
    }

    public T RemoveLast()
    {   
        T ogLast = this.GetLast();
        if (firstNode.GetNext() == null)
        {
            firstNode = null;
            return ogLast;
        }
        int thisLength = this.Length();
        int i = 0;
        for (Node<T> thisNode = firstNode; i < thisLength - 1; i++ , thisNode = thisNode.GetNext())
        {
            if (!thisNode.GetNext().HasNext())
            {
                thisNode.SetNext(null);
            }
        }

        

        return ogLast;
    }


    public bool IsContains(T x)
    {
        
        for (Node<T> thisNode = firstNode; thisNode != null; thisNode = thisNode.GetNext())
        {
            if (thisNode.GetValue().Equals(x))
            {
                return true;
            }
        }

        return false;
    }

    public override string ToString()
    {
        string printThis = "[";
        for (Node<T> thisNode = firstNode; thisNode != null; thisNode = thisNode.GetNext())
        {
            printThis += (thisNode.ToString());
            if (thisNode.HasNext()){
                printThis += ", ";
            }

        }

        printThis += "]";

        return printThis;



    }



}

// Because IsContains compares the object of the Animals put in .Equals. since Animal does not override .Equals, it uses the default .Equals function. This function just compares if the 2 objects are the same object in memory, not the values stored within them. So the values do not matter if these are 2 seperate objects.