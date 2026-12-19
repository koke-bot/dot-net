# Unit 2: hard mock questions

6 questions, 35 marks, suggested time 105 minutes. These are original questions, harder than the usual paper. Write each answer by hand, then check [4-mock-answers.md](4-mock-answers.md).

## Q1. One DLL, two operating systems (5 marks)

The same framework-dependent `App.dll` built on Windows runs on Linux without recompiling, but a C++ `.exe` does not. Explain, using MSIL, CLR and JIT. When would the .NET app also fail on Linux?

---

## Q2. CLR, CLI, CTS, CLS, .NET CLI (5 marks)

Separate these five terms in one table, and give an example where a C# class follows the CTS but breaks the CLS.

---

## Q3. JIT vs AOT (5 marks)

Differentiate JIT compilation and ahead-of-time compilation. Why is the first request to a web app slower?

---

## Q4. Garbage collection scenario (5 marks)

A web app opens a `FileStream` in each request and never closes it. Memory is managed by the garbage collector, yet the app fails after some time. Why, and how do you fix it?

---

## Q5. Unit test with many cases (5 marks)

Write xUnit tests for `Grade(int marks)`, which returns "Pass" for 24 to 60, "Fail" for 0 to 23, and throws `ArgumentOutOfRangeException` otherwise. Cover the boundaries.

---

## Q6. Choosing a platform (10 marks)

A bank has a 2010 Web Forms system on .NET Framework. It wants Linux hosting, a mobile app and better performance. (a) Compare .NET Framework, .NET Core and Mono for this case. (b) Can Web Forms be moved directly? (c) Give a migration plan. (d) List the CLI commands to create, test and publish the new project for Linux without needing a runtime on the server.
