using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
     
        List<string> list = Console.ReadLine()
            .Split(' ')
            .ToList();

        var mode = list.GroupBy(x => x)
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .First();

        Console.WriteLine("Mode is: ");
        Console.WriteLine(mode);
    }
}
