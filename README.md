 <div align="center">

# C# Programming Exercises

### Chapter 2 - Fundamentals &nbsp;|&nbsp; Chapter 3 - OOP &nbsp;|&nbsp; Chapter 4 - Exception Handling

![Language](https://img.shields.io/badge/language-C%23-239120)
![Platform](https://img.shields.io/badge/platform-.NET-512BD4)
![Chapters](https://img.shields.io/badge/chapters-3-blue)
![Exercises](https://img.shields.io/badge/exercises-63-success)

*My solutions to the exercises of the C# course, written and explained step by step.*

</div>

---

## Table of contents

- [About](#about)
- [Project structure](#project-structure)
- [Chapter 2 - C# Fundamentals](#chapter-2---c-fundamentals)
- [Chapter 3 - Object Oriented Programming](#chapter-3---object-oriented-programming)
- [Chapter 4 - Exception Handling](#chapter-4---exception-handling)
- [How to run](#how-to-run)
- [Concepts practiced](#concepts-practiced)
- [Author](#author)

---

## About

This repository contains the C# exercises from three chapters of my programming course.

| Chapter | Topic | Exercises |
| :---: | --- | :---: |
| 2 | Fundamentals: decisions, loops, methods, arrays, strings | 29 |
| 3 | Object Oriented Programming | 16 |
| 4 | Exception Handling (8 from the slides + 10 extra) | 18 |
| | **Total** | **63** |

Every exercise is a small console program that can be compiled and run on its own.

---

## Project structure

```
csharp-exercises/
|
|-- chapter2/
|   |-- exercise_01.cs
|   |-- ...
|   `-- exercise_29.cs
|
|-- chapter3/
|   |-- exercise_01.cs
|   |-- ...
|   `-- exercise_16.cs
|
|-- chapter4/
|   `-- Chapter4_AllExercises.cs     (all 18 exercises with a menu)
|
`-- README.md
```

> Each exercise file has its own `Main` method, so run one file at a time (one project per file).

---

## Chapter 2 - C# Fundamentals

**Main ideas:** variables and operators, decisions, loops, methods, arrays and strings.

| Topic | Exercises | What it practices |
| --- | :---: | --- |
| Identifiers, types, operators | 1-3 | Valid names, `int / double / char`, integer division, precedence |
| Decisions | 4-6 | `if / else if`, `switch`, dangling else |
| Loops | 7-12, 15 | `for`, `while`, `do-while`, triangles, multiplication table, matrix |
| Methods | 13-21, 25, 29 | Parameters, `return`, `bool` methods |
| Digits of a number | 16-20 | `% 10` and `/ 10` |
| Arrays | 21-25 | Sorted check, frequency, max/min, even/odd, second largest |
| Strings | 26-29 | Word count, reverse, capitalize, palindrome |

<details>
<summary><b>All 29 exercises</b></summary>

<br>

| Ex | Task |
| :---: | --- |
| 1 | Which identifiers are valid |
| 2 | Variables for an employee record |
| 3 | Evaluate expressions and operator order |
| 4 | Score to letter grade |
| 5 | Digit to word with `switch` |
| 6 | Dangling else problem |
| 7 | Sum from x to y, right-aligned star triangle |
| 8 | Sum of 1 to 10, left-aligned star triangle |
| 9 | Bad loops (never runs / endless) |
| 10 | Even numbers loop that never ends |
| 11 | Multiplication table |
| 12 | N x N number matrix |
| 13 | Multiply or add, depending on divisibility by 2 or 3 |
| 14 | Leap year |
| 15 | Even numbers below 100 |
| 16 | Does a number contain the digit 3 |
| 17 | Sum of digits |
| 18 | First and last digit |
| 19 | Count of even digits |
| 20 | Product of digits |
| 21 | Is an array sorted in ascending order |
| 22 | Frequency of each element |
| 23 | Maximum and minimum |
| 24 | Count of even and odd integers |
| 25 | Second largest element |
| 26 | Count the words in a string |
| 27 | Characters of a string in reverse order |
| 28 | Capitalize the first letter of every word |
| 29 | Palindrome check |

</details>

---

## Chapter 3 - Object Oriented Programming

**Main ideas:** classes and objects, constructors, properties, static members, inheritance, abstract classes and polymorphism.

| Topic | Exercises | What it practices |
| --- | :---: | --- |
| Classes, fields, constructors, methods | 1-8 | `class`, `private` fields, constructors, `this` |
| Properties and encapsulation | 9 | `get` and `set` |
| Static members, constructor overloading | 10 | `static`, `: this(...)` |
| Inheritance | 11-12 | `: Parent`, `base(...)`, `virtual` and `override` |
| Abstract classes and polymorphism | 13-16 | `abstract`, one method with many forms |

<details>
<summary><b>All 16 exercises</b></summary>

<br>

| Ex | Task |
| :---: | --- |
| 1 | `House` class with area |
| 2 | `Person` class with name and age |
| 3 | True if either number is 5, or the sum or difference is 5 |
| 4 | `Circle` class with two constructors, perimeter and area |
| 5 | Can two numbers add up to the third |
| 6 | Do two numbers share the same last digit |
| 7 | Rectangle with get and set methods |
| 8 | Number nearest to 100 |
| 9 | `Month` class: name and days in a month |
| 10 | `Student` class: many constructors and a static counter |
| 11 | `Human`, `Student` and `Worker` |
| 12 | `Member`, `Employee` and `Manager` |
| 13 | Abstract `Shape` with rectangle, triangle and circle |
| 14 | Abstract `BankAccount` and `SavingsAccount` |
| 15 | Abstract `Employee` with `Manager` and `Programmer` |
| 16 | Abstract `Marks` with students A and B |

</details>

---

## Chapter 4 - Exception Handling

**Main ideas:** `try`, `catch`, `finally`, `throw`, specific exceptions, and user-defined exceptions.

| Keyword | Meaning |
| --- | --- |
| `try` | The code that might fail |
| `catch` | What to do when it fails |
| `finally` | Always runs, with or without an error |
| `throw` | Create an error yourself |

<details>
<summary><b>Exercises 1-8 (from the slides)</b></summary>

<br>

| Ex | Topic |
| :---: | --- |
| 1 | Is `try { } finally { }` legal |
| 2 | What `catch (Exception e)` catches and what is wrong with it |
| 3 | Order of catch blocks |
| 4 | `IndexOutOfRangeException` |
| 5 | `OverflowException` |
| 6 | `FormatException` (miles per gallon) |
| 7 | Square root with "Invalid Number" and "Good Bye" |
| 8 | `ReadNumber(start, end)` with a user-defined exception |

</details>

<details>
<summary><b>Exercises 9-18 (extra exercises)</b></summary>

<br>

| Ex | Topic |
| :---: | --- |
| 9 | `DivideByZeroException` |
| 10 | `FormatException` and `OverflowException` |
| 11 | `try`, `catch` and `finally` |
| 12 | `NullReferenceException` and `ex.Message` |
| 13 | `FileNotFoundException` |
| 14 | `InvalidCastException` |
| 15 | Using `throw` in a method |
| 16 | User-defined exception (bank account) |
| 17 | Nested `try` and `throw;` |
| 18 | Keep asking until the input is valid |

</details>

All 18 exercises are in one file, `Chapter4_AllExercises.cs`. Run it and type the number of the exercise (1-18) in the menu, or `0` to exit.

---

## How to run

**With the .NET SDK**

1. Install the [.NET SDK](https://dotnet.microsoft.com/download).
2. Create a console project:

   ```bash
   dotnet new console -n Exercise
   ```

3. Replace the content of `Program.cs` with the code of an exercise.
4. Run it:

   ```bash
   dotnet run
   ```
## or 
   
Clone this repository:
git clone https://github.com/bboysis/c#.git
Open the project folder in Visual Studio or VS Code.
Run an exercise using the .NET CLI where supported:
dotnet run --file exercise_1.cs


**With Visual Studio**

1. Create a new **Console App** (C#).
2. Paste the exercise code into `Program.cs`.
3. Press **F5**.

**On a phone**

Open `Chapter4_AllExercises.cs` in any C# compiler app and run it. The menu lets you pick the exercise.

---

## Concepts practiced

| Chapter | Concepts |
| :---: | --- |
| 2 | Variables, operators, `if` and `switch`, loops, methods, arrays, strings |
| 3 | Classes, constructors, properties, `static`, inheritance, abstract classes, polymorphism |
| 4 | `try / catch / finally`, `throw`, specific exceptions, user-defined exceptions |

---
⭐ If you find this repository useful, feel free to explore the exercises!
## Author

**sisay abebayew** - Computer Science student
