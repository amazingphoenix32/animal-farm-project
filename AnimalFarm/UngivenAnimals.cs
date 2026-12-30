namespace AnimalFarm;
 
using AnimalFarm;
public class Pig : Animal
{
    public Pig(string name, string color, int weight) : base(name, color, weight)
    {
    }

    public override void JoinLine(IIasaQueue<Animal> Line)
    {
        ListQueue<Animal> tempLine = new ListQueue<Animal>(new NodeList<Animal>());
        bool inserted = false;

        if (Line.IsEmpty())
        {
            Line.Insert(this);
            inserted = true;
        }
        while (!Line.IsEmpty())
        {
            if (Line.Head() is Pig)
            {
                tempLine.Insert(Line.Remove());
            }
            else
            {
                if (!inserted)
                {
                    tempLine.Insert(this);
                    inserted = true;
                }
                tempLine.Insert(Line.Remove());
            }
        }

        if (!inserted)
        {
            tempLine.Insert(this);}

        PutBack(Line, tempLine);
    }

    
    protected void PutBack<T>(IIasaQueue<T> Line, IIasaQueue<T> tempLine)
    {
        while (!tempLine.IsEmpty())
        {
            Line.Insert(tempLine.Remove());
            
        }

    }

    public override int Legs()
    {
        return 4;
    }

    public override string Sound()
    {
        return "Oink";
    }
}

public class Sheep : Animal
    {
        public Sheep(string name, string color, int weight) : base(name, color, weight) { }
        public override int Legs() { return 4; }
        public override string Sound() { return "Meh"; }
        
        
    }

public class Dog : Animal
{
    public Dog(string name, string color, int weight) : base(name, color, weight)
    {
    }

    public override int Legs()
    {
        return 4;
    }

    public override string Sound()
    {
        return "Woof";
    }

    public override void JoinLine(IIasaQueue<Animal> Line)
    {
        // Removing the last animal in line

        //counting the amount of animals in the queue:
        ListQueue<Animal> countline = new ListQueue<Animal>(new NodeList<Animal>());
        int queueLength = 0;
        while (!Line.IsEmpty())
        {
            //takes a node outta the original line and puts it in the count line
            countline.Insert(Line.Remove());
            queueLength++;
        }

        //Reinserting all animals but the last into the original Line
        for (int i = 1; i < queueLength; i++)
        {
            Line.Insert(countline.Remove());
        }

        base.JoinLine(Line);

    }
}

public class Napoleon : Pig
    {

        public Napoleon() : base("Napoleon", "Black and white", 152)
        {
            
        }
        public override void JoinLine(IIasaQueue<Animal> Line)
        {
            ListStack<Animal> stacky = new ListStack<Animal>(new NodeList<Animal>());
            while (!Line.IsEmpty())
            {
                stacky.Push(Line.Remove());
            }

            Line.Insert(this);
            
            while (!stacky.IsEmpty())
            {
                Line.Insert(stacky.Pop());
            }
        }
        
    
    }

    public class Cow : Animal
    {
        public Cow(string name, string color, int weight) : base(name, color, weight){}

        public override int Legs()
        {
            return 4;}

        public override string Sound()
        {
            return "Moo";
        }


        public override void JoinLine(IIasaQueue<Animal> Line)

        {
            bool placeTaken = false;
            ListQueue<Animal> newLine = new ListQueue<Animal>(new NodeList<Animal>());
            while (!Line.IsEmpty())
            {
                if (Line.Head().GetWeight() >= this.GetWeight() ) 
                {
                    
                }
                
                else if (Line.Head().GetWeight() < this.GetWeight()&& placeTaken != true)
                {
                    newLine.Insert(this);
                    placeTaken = true;
                    
                }
                newLine.Insert(Line.Remove());
            }
            while (!newLine.IsEmpty())
            {
                Line.Insert(newLine.Remove());
            }
        }
        

    }

    public class MadCow : Cow
    {
        public MadCow(string name, string color, int weight) : base(name, color, weight)
        {
        }

        public override void JoinLine(IIasaQueue<Animal> Line)

        {
            bool placeTaken = false;

            ListQueue<Animal> countLine = new ListQueue<Animal>(new NodeList<Animal>());
            int count = 0;
            int lastCowPlace = -999;
            if (Line.IsEmpty())
            {
                Line.Insert(this);
                return;
            }

            while (!Line.IsEmpty())
            {
                countLine.Insert(Line.Remove());
                count++;
                if (!Line.IsEmpty() && Line.Head().GetWeight() > this.GetWeight())
                {
                    lastCowPlace = count;
                }
            }

            int count2 = 0;
            if (lastCowPlace != -999)
            {
                while (!countLine.IsEmpty())
                {
                    if (count2 == lastCowPlace)
                    {
                        Line.Insert(this);
                    }

                    Line.Insert(countLine.Remove());
                }
            }
            else
            {
                Line.Insert(this);
            }

        }

    }
    
    

