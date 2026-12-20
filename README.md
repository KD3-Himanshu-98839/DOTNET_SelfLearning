# DOTNet_DotNet_SelfLearning

Implementation-only .NET Self-Learning assignment, covering Sessions 2, 4, 7, 9 and 10.

## How to run in Visual Studio

1. Extract the ZIP to any local folder.
2. Open **DOTNet_DotNet_SelfLearning.sln**.
3. Ensure .NET 8 SDK and Visual Studio's .NET desktop development workload are installed.
4. Right-click the required project in Solution Explorer and select **Set as Startup Project**.
5. Press **Ctrl+F5**. All questions in that session run in sequence; press Enter at the final console pause.
6. Press Ctrl+Shift+B to build the entire solution.

All demos use sample data and have no database, external NuGet package or absolute file-path dependency.
Each Program.cs contains labeled #region blocks, followed by supporting classes, following the supplied Day14 teaching examples.

## Assignment checklist

| Project | Implementation questions covered |
|---|---|
| SL_Session02_Fundamentals | Q1 Console app and ILDASM instructions; Q2 method calls, object creation and exception handling |
| SL_Session04_Inheritance | Q1 static/instance constructors; Q2 constructor chaining; Q3 overriding; Q4 hiding; Q5 singleton; Q6 template method |
| SL_Session07_Collections | Q1 shopping cart; Q2 generic IComparable sorting; Q3 generic IComparer sorting; Q4 List, Dictionary, Queue, Stack and HashSet |
| SL_Session09_ExceptionAndEvents | Q1 custom exception hierarchy; Q2 multiple catch blocks; Q3 inner exceptions; Q4 interface-based observer; Q5 event/delegate-based observer |
| SL_Session10_LINQ | Q1 inventory; Q2 price filter; Q3 category grouping; Q4 multi-field sort; Q5 aggregate totals; Q6 SelectMany, GroupBy and ToDictionary |

**Total: 23 implementation questions.** Session 10 also includes a simple custom extension method.

Session 2 requires local ILDASM inspection; see SL_Session02_Fundamentals/ILDASM_Steps.md.
The other sessions print demonstrations directly in the console.

## Quick expected results

- Session 02: addition = 30; subtraction = 10; divide-by-zero caught; finally executes.
- Session 04: static constructor once, instance constructor twice; Person -> Student parameterized -> Student default; Dog override; Parent and Child hiding outputs; singleton comparison True; both templates execute create/validate/save.
- Session 07: shopping cart total 2800, then 1600; IComparable sorts by Id; IComparer sorts by price then Id; Queue is FIFO, Stack is LIFO, duplicate HashSet insertion is False.
- Session 09: validation, inventory, and payment exceptions handled separately; valid order = 400; invalid payment wraps FormatException; after unsubscribe, only email receives notifications.
- Session 10: price > 500 returns Keyboard, Monitor, Chair. Total products = 6, total quantity = 123, total stock value = 84400, average price = 2133.33 (subject to regional decimal formatting).

## Command line alternative

From the solution directory, run:

    dotnet build DOTNet_DotNet_SelfLearning.sln
    dotnet run --project SL_Session10_LINQ

Replace the project name to run another session.

The code targets .NET 8 to match the supplied Day14 project. The build and runtime output still need verification on a computer with the .NET SDK.
