// Animal Farm - your own Main. This file is yours: change it as you like, to try your code.
// The checks on GitHub do not use it. They play the stage's scenes against your classes.
#nullable disable   // ignore this line

using System;

using System;
using AnimalFarm;

public static class Program
{
    public static void Main()
    {
        Animal[] morningA =
        {
            new Horse("Boxer", "Brown", 500),
            new Pig.Sheep("Dolly", "White", 80),
            new Pig("Squealer", "Pink", 110),
            new Pig.Napoleon()
        };

        Animal[] morningB =
        {
            new Horse("Boxer", "Brown", 500),
            new Pig.Napoleon(),
            new Pig.Sheep("Dolly", "White", 80),
            new Pig("Squealer", "Pink", 110)
        };

        Console.WriteLine("=== Morning A ===");
        IIasaQueue<Animal> lineA = new ListQueue<Animal>(new NodeList<Animal>());
        Feeder.ChowTime(morningA, lineA);

        Console.WriteLine();

        Console.WriteLine("=== Morning B ===");
        IIasaQueue<Animal> lineB = new ListQueue<Animal>(new NodeList<Animal>());
        Feeder.ChowTime(morningB, lineB);
    }
}
