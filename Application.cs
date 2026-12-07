using System;
using System.Collections.Generic;
using System.Linq;

namespace NumberApp;

class Application
{
    private static readonly List<int> SomeNumbers = Enumerable.Range(0, 1000).ToList();

    public void Run()
    {
        var numbersOverNumber = GetNumbersOverNumber(400);
        Console.WriteLine($"Number was {numbersOverNumber}");
    }

    public int GetNumbersOverNumber(int number) => SomeNumbers.Count(n => n > number);
        // number is in the closure - that's what the test is.
        
}
