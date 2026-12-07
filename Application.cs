using System;
using System.Collections.Generic;
using System.Linq;

namespace NumberApp;

class Application
{
    private static readonly List<int> SomeNumbers = Enumerable.Range(0, 1000).ToList();

    public void Run()
    {
        int number = 400;
        var numbersOverNumber = GetNumbersOverNumber(number);
        Console.WriteLine($"The Number was {number}, Numbers over it: {numbersOverNumber}");
    }

    public int GetNumbersOverNumber(int number) => SomeNumbers.Count(n => n > number);
        // number is in the closure - that's what the test is.
        
}
