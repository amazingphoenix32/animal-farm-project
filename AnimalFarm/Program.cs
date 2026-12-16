// Animal Farm - your own Main. This file is yours: change it as you like, to try your code.
// The checks on GitHub do not use it. They play the stage's scenes against your classes.
#nullable disable   // ignore this line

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
        // Cow weight = 500: Fat = 650 (> 500), Skinny = 200 (< 500)
        Animal[] cowTest =
        {
            new Horse("Fat Boxer", "Brown", 650),
            new Pig.Sheep("Skinny Dolly", "White", 200),
            new Horse("Fat Snowball", "White", 650),
            new Pig.Cow("Bessie (500)", "Black", 500)
        };
        RunScenario("Cow (500) vs Fat (650) & Skinny (200)", cowTest);

        // Cow weight = 250: everyone else in line is heavier (Fat)
        Animal[] cowLightestTest =
        {
            new Horse("Fat Boxer", "Brown", 650),
            new Pig.Sheep("Fat Dolly", "White", 400),
            new Pig.Cow("Bessie (250)", "Black", 250)
        };
        RunScenario("Cow (250) lighter than everyone", cowLightestTest);

        // MadCow weight = 500: mix of Fat (> 500) and Skinny (< 500)
        Animal[] madCowMixedTest =
        {
            new Horse("Fat Boxer", "Brown", 650),
            new Pig.Sheep("Skinny Dolly", "White", 150),
            new Pig.Cow("Fat Clover", "Black", 700),
            new Pig.MadCow("MadOne (500)", "Spotted", 500)
        };
        RunScenario("MadCow (500) with Fat & Skinny animals", madCowMixedTest);

        // MadCow weight = 800: nobody in line is heavier than MadCow
        Animal[] madCowHeaviestTest =
        {
            new Horse("Skinny Boxer", "Brown", 500),
            new Pig.Sheep("Skinny Dolly", "White", 120),
            new Pig.MadCow("ApexMad (800)", "Black", 800)
        };
        RunScenario("MadCow (800) heavier than everyone", madCowHeaviestTest);
    }

    private static void RunScenario(string title, Animal[] arrivals)
    {
        Console.WriteLine($"=== {title} ===");
        IIasaQueue<Animal> line = new ListQueue<Animal>(new NodeList<Animal>());
        Feeder.ChowTime(arrivals, line);
        Console.WriteLine();
    }
}
