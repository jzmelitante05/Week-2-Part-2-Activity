# Breakout Activity: Logic Puzzles (C# Console Program)

## Overview

This project is a beginner-friendly C# console application that demonstrates basic programming concepts through three logic puzzles:

1. Variable Swap  
2. Average Calculator  
3. Formatter Message  

The program is compatible with:

- OnlineGDB C# Compiler
- myCompiler C# IDE
- Visual Studio
- Visual Studio Code

---

# Objective

The objective of this activity is to practice:

- Variable manipulation
- Arithmetic operations
- String formatting
- Console output
- Basic problem-solving logic

---

# Full C# Source Code

```csharp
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
```

---

# Sample Output

```text
====================================
     BREAKOUT ACTIVITY: LOGIC
====================================

PUZZLE 1 - THE VARIABLE SWAP
-----------------------------
Before Swap:
a = 5
b = 10

After Swap:
a = 10
b = 5

====================================

PUZZLE 2 - THE CALCULATOR
-----------------------------
Test Scores:
Score 1 = 85
Score 2 = 92
Score 3 = 78

Average Score = 85

====================================

PUZZLE 3 - THE FORMATTER
-----------------------------
Ordered 2 Laptop(s) at $899.99 each

====================================
       ACTIVITY COMPLETED
====================================
```

---

# Code Explanation

## Puzzle 1 – Variable Swap

### Variables

```csharp
int a = 5;
int b = 10;
```

Creates two integer variables.

### Swap Logic

```csharp
int temp = a;
a = b;
b = temp;
```

Uses a temporary variable to exchange the values.

### Before Swap

```text
a = 5
b = 10
```

### After Swap

```text
a = 10
b = 5
```

---

## Puzzle 2 – The Calculator

### Test Scores

```csharp
int score1 = 85;
int score2 = 92;
int score3 = 78;
```

Stores three test scores.

### Average Formula

```text
Average = (85 + 92 + 78) / 3
```

### Computation

```csharp
double average = (score1 + score2 + score3) / 3.0;
```

Uses `double` to allow decimal precision.

---

## Puzzle 3 – The Formatter

### Variables

```csharp
string product = "Laptop";
double price = 899.99;
int quantity = 2;
```

Stores product details.

### String Concatenation

```csharp
string message =
    "Ordered " + quantity +
    " " + product + "(s) at $" +
    price + " each";
```

Combines text and variables into one formatted message.

### Output

```text
Ordered 2 Laptop(s) at $899.99 each
```

---

# Concepts Used

| Concept | Purpose |
|---|---|
| Variables | Store data |
| Integer (`int`) | Store whole numbers |
| Double (`double`) | Store decimal numbers |
| String | Store text |
| Arithmetic Operators | Perform calculations |
| Console.WriteLine | Display output |
| Temporary Variable | Swap values |

---

# Activity Requirements Covered

| Requirement | Status |
|---|---|
| Variable Swap | ✅ |
| Average Calculator | ✅ |
| Formatter Message | ✅ |
| Console Output | ✅ |
| Proper Variables | ✅ |
| Arithmetic Logic | ✅ |

---

# How to Run

## OnlineGDB

1. Open the OnlineGDB C# Compiler  
2. Delete the existing code  
3. Paste the program  
4. Click **Run**

---

## myCompiler

1. Open myCompiler  
2. Create a new C# project  
3. Paste the code  
4. Click **Run**

---

# Beginner-Friendly Learning Outcomes

This activity helps beginners understand:

- Variables and data types
- Swapping values using a temporary variable
- Arithmetic calculations
- String formatting
- Console programming basics
- Problem-solving logic

---

# Final Summary

This Breakout Activity demonstrates fundamental C# programming concepts through simple and easy-to-understand logic puzzles. It is beginner-friendly and ideal for students learning:

- Variables
- Data types
- Arithmetic operations
- Console output
- String manipulation
- Basic programming logic

The program is fully compatible with most online C# compilers and development environments.
