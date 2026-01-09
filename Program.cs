using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // ======= TEST 1: MultiplesOf =======
        Console.WriteLine("=== MultiplesOf Tests ===");

        double[] multiples1 = Arrays.MultiplesOf(3, 5);
        Console.WriteLine("MultiplesOf(3, 5): " + string.Join(", ", multiples1));

        double[] multiples2 = Arrays.MultiplesOf(2, 8);
        Console.WriteLine("MultiplesOf(2, 8): " + string.Join(", ", multiples2));

        double[] multiples3 = Arrays.MultiplesOf(5, 6);
        Console.WriteLine("MultiplesOf(5, 6): " + string.Join(", ", multiples3));

        Console.WriteLine();

        // ======= TEST 2: RotateListRight =======
        Console.WriteLine("=== RotateListRight Tests ===");

        List<int> data1 = new List<int> {1,2,3,4,5,6,7,8,9};
        Arrays.RotateListRight(data1, 3);
        Console.WriteLine("RotateListRight {1-9} by 3: " + string.Join(", ", data1));

        List<int> data2 = new List<int> {10,20,30,40,50};
        Arrays.RotateListRight(data2, 2);
        Console.WriteLine("RotateListRight {10-50} by 2: " + string.Join(", ", data2));

        List<int> data3 = new List<int> {5,15,25,35,45,55};
        Arrays.RotateListRight(data3, 4);
        Console.WriteLine("RotateListRight {5-55} by 4: " + string.Join(", ", data3));

        Console.WriteLine();

        Console.WriteLine("All tests completed!");
    }
}
