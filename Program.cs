using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("====================================");
        Console.WriteLine("     BREAKOUT ACTIVITY: LOGIC");
        Console.WriteLine("====================================\n");

        // ====================================
        // PUZZLE 1: VARIABLE SWAP
        // ====================================

        Console.WriteLine("PUZZLE 1 - THE VARIABLE SWAP");
        Console.WriteLine("-----------------------------");

        int a = 5;
        int b = 10;

        Console.WriteLine("Before Swap:");
        Console.WriteLine("a = " + a);
        Console.WriteLine("b = " + b);

        // Temporary variable
        int temp = a;
        a = b;
        b = temp;

        Console.WriteLine("\nAfter Swap:");
        Console.WriteLine("a = " + a);
        Console.WriteLine("b = " + b);

        Console.WriteLine("\n====================================\n");

        // ====================================
        // PUZZLE 2: THE CALCULATOR
        // ====================================

        Console.WriteLine("PUZZLE 2 - THE CALCULATOR");
        Console.WriteLine("-----------------------------");

        int score1 = 85;
        int score2 = 92;
        int score3 = 78;

        Console.WriteLine("Test Scores:");
        Console.WriteLine("Score 1 = " + score1);
        Console.WriteLine("Score 2 = " + score2);
        Console.WriteLine("Score 3 = " + score3);

        double average = (score1 + score2 + score3) / 3.0;

        Console.WriteLine("\nAverage Score = " + average);

        Console.WriteLine("\n====================================\n");

        // ====================================
        // PUZZLE 3: THE FORMATTER
        // ====================================

        Console.WriteLine("PUZZLE 3 - THE FORMATTER");
        Console.WriteLine("-----------------------------");

        string product = "Laptop";
        double price = 899.99;
        int quantity = 2;

        string message =
            "Ordered " + quantity +
            " " + product + "(s) at $" +
            price + " each";

        Console.WriteLine(message);

        Console.WriteLine("\n====================================");
        Console.WriteLine("       ACTIVITY COMPLETED");
        Console.WriteLine("====================================");
    }
}
