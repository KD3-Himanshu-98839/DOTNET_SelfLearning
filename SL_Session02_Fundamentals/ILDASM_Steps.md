# Session 2 - Inspect IL code using ILDASM

1. Set SL_Session02_Fundamentals as the startup project and build in Debug mode (Ctrl+Shift+B).
2. Open Developer Command Prompt for Visual Studio.
3. Run ildasm. If the tool is not recognized, check the Visual Studio/.NET Framework SDK tools installation.
4. In ILDASM, select File > Open and navigate to:

       SL_Session02_Fundamentals\bin\Debug\net8.0\SL_Session02_Fundamentals.dll

5. Expand the namespace, then Program, and double-click Main.
6. Open Calculator.Add, Calculator.Subtract and Calculator.Divide to see their individual instructions.
7. Capture screenshots for the assignment if needed.

Alternatively, from the solution directory, execute:

    ildasm /text /out=Session02_IL.txt "SL_Session02_Fundamentals\bin\Debug\net8.0\SL_Session02_Fundamentals.dll"

## Instructions to identify (expected)

| C# operation | IL instruction / structure |
|---|---|
| new Calculator() | newobj |
| calculator.Add(10, 20) | callvirt (typical instance call) |
| Calculator.Subtract(20, 10) | call |
| int local variables | stloc, ldloc (or short forms) |
| return a + b | add |
| return a - b | sub |
| return a / b | div |
| try / catch / finally | .try, catch, finally, leave, endfinally |
| method return | ret |

Exact offsets, local-variable forms and instruction layout depend on compiler configuration. Inspect the generated assembly.
