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
        int lastPig = findLastPigIndex(Line);
        
        //In case there are no pigs, pig goes in front
        if (!(Line.Head() is Pig))
        {   ListQueue<Animal> kingLine = new ListQueue<Animal>(new NodeList<Animal>());
            //put da pig in
            kingLine.Insert(this);
            for (int i = 0; !Line.IsEmpty(); i++)
            {
                kingLine.Insert(Line.Remove());
            }
            
            
        
            //put everything back

            while (!kingLine.IsEmpty())
            {
                Line.Insert(kingLine.Remove());
            
            }

            return;
        }
        //shove all the animals into a temporary line and when we reach the last pig we shove our pig in
        for (int i = 0; !Line.IsEmpty(); i++)
        {
            tempLine.Insert(Line.Remove());
            if (i == lastPig)
            {
                tempLine.Insert(this);
            }
        }
        
        //put everything back
        
        while (!tempLine.IsEmpty())
        {
            Line.Insert(tempLine.Remove());
            
        }

    }

    public int findLastPigIndex(IIasaQueue<Animal> Line)
    {
        ListQueue<Animal> tempLine = new ListQueue<Animal>(new NodeList<Animal>());
        //loop over the entire queue until we find the very last pig and then return where it was
        
        
        int count = 0;
        int pigIndex = -1;
        
        while (!Line.IsEmpty())
        {
            if (!(Line.Head() is Pig))
            {
                PutBack(Line, tempLine);
                return pigIndex;
            }
            
            if (Line.Head() is Pig)
                {
                    pigIndex = count;
                    
                }
            
            tempLine.Insert(Line.Remove());
            count++;
            
        } 
        
        PutBack(Line, tempLine);
        return pigIndex;




    }

    public void PutBack<T>(IIasaQueue<T> Line, IIasaQueue<T> tempLine)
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
    
    

