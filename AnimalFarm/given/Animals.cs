// Animal Farm - the animals. Given. Do not change this file.
// New here: every animal knows how to join the feeding line.
#nullable disable   // ignore this line

using AnimalFarm;

public abstract class Animal
{
    private string name;
    private string color;
    private int weight;

    public Animal(string name, string color, int weight)
    {
        this.name = name;
        this.color = color;
        this.weight = weight;
    }

    public string GetName() { return this.name; }
    public string GetColor() { return this.color; }
    public int GetWeight() { return this.weight; }

    public abstract int Legs();
    public abstract string Sound();

    // A polite animal goes to the end of the line.
    // An animal with other manners overrides this.
    public virtual void JoinLine(IIasaQueue<Animal> line)
    {
        line.Insert(this);
    }

    public override string ToString() { return this.name; }
}

public class Horse : Animal
{
    public Horse(string name, string color, int weight) : base(name, color, weight) { }
    public override int Legs() { return 4; }
    public override string Sound() { return "Neigh"; }
}

public class Raven : Animal
{
    public Raven(string name, string color, int weight) : base(name, color, weight) { }
    public override int Legs() { return 2; }
    public override string Sound() { return "Kraa"; }
}

public class Pig : Animal
{
    public Pig(string name, string color, int weight) : base(name, color, weight)
    {
    }

    public override void JoinLine(IIasaQueue<Animal> Line)
    {   bool placeTaken = false;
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
            if(pigSpotted)
            {
                tempLine.Insert(this);
            }
            else{ Line.Insert(this);}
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

        public override void JoinLine(IIasaQueue<Animal> Line)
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
}
