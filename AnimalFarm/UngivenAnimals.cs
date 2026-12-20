namespace AnimalFarm;
 
using AnimalFarm;
public class Pig : Animal
{
    public Pig(string name, string color, int weight) : base(name, color, weight)
    {
    }

    public override void JoinLine(IIasaQueue<Animal> Line)
    {
        bool placeTaken = false;
        bool pigSpotted = false;
        ListQueue<Animal> tempLine = new ListQueue<Animal>(new NodeList<Animal>());
        if (Line.IsEmpty())
        {
            Line.Insert(this);
            placeTaken = true;

        }

        if (!(Line.Head() is Pig))
        {
            tempLine.Insert(this);
            placeTaken = true;
        }

        while (!Line.IsEmpty())
        {
            if (Line.Head() is Pig)
            {
                pigSpotted = true;

            }

            if (pigSpotted == true && !(Line.Head() is Pig) && !placeTaken)
            {
                tempLine.Insert(this);
                placeTaken = true;
            }

            tempLine.Insert(Line.Remove());
        }

        if (!placeTaken)
        {
            if (pigSpotted)
            {
                tempLine.Insert(this);
            }
            else
            {
                Line.Insert(this);
            }

            placeTaken = true;
        }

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
        public Dog(string name, string color, int weight) : base(name, color, weight) { }
        public override int Legs() { return 4; }
        public override string Sound() { return "Woof"; }

        public void JoinLine(IIasaQueue<Animal> Line)
        {

            ListQueue<Animal> countLine = new ListQueue<Animal>(new NodeList<Animal>());
            int count = 0;
            if (Line.IsEmpty())
            {
                Line.Insert(this);
                return;
            }
            while (!Line.IsEmpty())
            {
                countLine.Insert(Line.Remove());
                count++;
            }

            int count2 = 0;
            while (count2<count)
            {
                Line.Insert(countLine.Remove());
            }

            Line.Insert(this);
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
        public MadCow(string name, string color, int weight) : base(name, color, weight){}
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
                if (!Line.IsEmpty()&&Line.Head().GetWeight() > this.GetWeight())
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

