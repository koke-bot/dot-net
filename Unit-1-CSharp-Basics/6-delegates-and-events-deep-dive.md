# Delegates and events: deep dive

Read the parts in order. Each one uses the one before it.

1. [The problem](#1-the-problem)
2. [Delegates: a variable that holds a method](#2-delegates-a-variable-that-holds-a-method)
3. [Passing a method to a method](#3-passing-a-method-to-a-method)
4. [One delegate, many methods](#4-one-delegate-many-methods)
5. [Action, Func and Predicate](#5-action-func-and-predicate)
6. [Lambdas](#6-lambdas)
7. [Fixing VideoEncoder with a delegate](#7-fixing-videoencoder-with-a-delegate)
8. [Events: a protected delegate](#8-events-a-protected-delegate)
9. [The standard event pattern](#9-the-standard-event-pattern)
10. [What the compiler does](#10-what-the-compiler-does)
11. [Common traps](#11-common-traps)
12. [Exam answers](#12-exam-answers)
13. [Practice](#13-practice)

**To run an example:** every block that starts with `// Program` is complete. Save it as `test.cs` in an empty folder and run `dotnet run test.cs`.

## 1. The problem

```csharp
public class VideoEncoder
{
    public void Encode(Video video)
    {
        // ... encode the video ...
        _mailService.Send(new Mail());
        _messageService.Send(new Text());
    }
}
```

Next month you also want a WhatsApp message, so you must open `VideoEncoder`, edit it, recompile it and test it again. But its job is encoding videos. Why should it know about mail, SMS or WhatsApp at all?

This is **tight coupling**: `VideoEncoder` depends directly on every service it notifies.

What we want is for `VideoEncoder` to say "I finished encoding" without knowing who is listening. This is **loose coupling**.

Think of a YouTube channel. The creator uploads a video and everyone subscribed gets notified. The creator writes no code for each subscriber.

| YouTube | C# |
| --- | --- |
| Channel | Publisher (`VideoEncoder`) |
| Subscriber | Subscriber (`MailService`) |
| Pressing Subscribe | `+=` |
| Pressing Unsubscribe | `-=` |
| Sending the notification | Raising the event |

For this, the publisher must keep a list of **methods to call later**. So we first need a way to store a method in a variable. That is a delegate.

## 2. Delegates: a variable that holds a method

An `int` variable holds a number. A `string` variable holds text. A **delegate** variable holds a method.

```csharp
// Program
Calculate calc = Add;            // 2. store a method (no brackets!)
Console.WriteLine(calc(5, 3));   // 3. call it through the variable

calc = Multiply;                 // now it holds a different method
Console.WriteLine(calc(5, 3));   // same line, different result

static int Add(int a, int b) => a + b;
static int Multiply(int a, int b) => a * b;

delegate int Calculate(int a, int b);   // 1. declare the type
```

Output:

```text
8
15
```

**Step 1: declare the type.** `delegate int Calculate(int a, int b);` creates a new type called `Calculate`. It means "any method that takes two `int`s and returns an `int`". It has no body because it describes only the shape.

**Step 2: store a method.** Brackets make the difference:

- `Add` means the method itself.
- `Add(5, 3)` means run it now and give me the result.

**Step 3: call it.** `calc(5, 3)` is short for `calc.Invoke(5, 3)`. Both do the same thing.

### Type-safe

The method must match the delegate's parameters and return type. Otherwise the code does not compile:

```csharp
static void Greet(string name) { }

Calculate calc = Greet;   // ERROR: Greet does not match Calculate
```

This is why a delegate is called a **type-safe reference to a method**.

### Static and non-static methods

A non-static method needs an object, so the delegate remembers the object too:

```csharp
// Program
Student ram = new Student { Name = "Ram" };

Speak speak = ram.SayName;        // remembers the method AND ram
speak();

ram.Name = "Ram Bahadur";
speak();                          // same object, so it sees the new name

class Student
{
    public string Name = "";
    public void SayName() => Console.WriteLine(Name);
}

delegate void Speak();
```

Output:

```text
Ram
Ram Bahadur
```

So a delegate holds two things: `Method` (what to call) and `Target` (which object to call it on). For a static method, `Target` is `null`, because a static method belongs to the class and has no object.

## 3. Passing a method to a method

Once a method fits in a variable, you can pass it as a parameter. The receiving method can then call it without knowing which method it is.

```csharp
// Program
int[] numbers = { 1, 2, 3, 4, 5, 6 };

Print(numbers, IsEven);
Print(numbers, IsBig);

static bool IsEven(int n) => n % 2 == 0;
static bool IsBig(int n) => n > 4;

static void Print(int[] items, Check check)
{
    foreach (int n in items)
        if (check(n))                 // call whatever was passed in
            Console.Write(n + " ");
    Console.WriteLine();
}

delegate bool Check(int n);
```

Output:

```text
2 4 6 
5 6 
```

`Print` knows how to loop. The caller decides the condition. You can add new conditions without changing `Print`.

A method passed in to be called later is a **callback**. LINQ's `Where` works in this way.

## 4. One delegate, many methods

One delegate can hold several methods. This is a **multicast delegate**. Use `+=` to add and `-=` to remove.

```csharp
// Program
Notify? notify = SendMail;       // ? because it can become null
notify += SendText;
notify("Video ready");            // calls both, in order

Console.WriteLine("---");

notify -= SendMail;
notify?.Invoke("Video ready");    // only SendText is left

static void SendMail(string m) => Console.WriteLine("Mail: " + m);
static void SendText(string m) => Console.WriteLine("Text: " + m);

delegate void Notify(string message);
```

Output:

```text
Mail: Video ready
Text: Video ready
---
Text: Video ready
```

Now you can see where this is going: a multicast delegate **is** a list of methods to call later, which is what the publisher needed in part 1.

Three things to know:

- **Return values:** every method runs, but you get only the last one's result. That is why notification delegates normally return `void`.
- **Empty means `null`:** if you remove the last method, the delegate becomes `null`, and calling it throws `NullReferenceException`. Use `notify?.Invoke("hi")`, which does nothing when it is `null`.
- **Exceptions stop the chain:** if the first method throws, the later ones do not run.

## 5. Action, Func and Predicate

You rarely need to declare your own delegate type, because .NET already has ready-made ones:

| Type | Shape | Example |
| --- | --- | --- |
| `Action` | No parameters, returns nothing | `Action a` |
| `Action<string>` | Takes a `string`, returns nothing | Same shape as `Notify` |
| `Func<int>` | No parameters, returns `int` | `Func<int> f` |
| `Func<int, int, int>` | Takes two `int`s, returns `int` | Same shape as `Calculate` |
| `Predicate<int>` | Takes an `int`, returns `bool` | Same shape as `Check` |

**Remember:** in `Func`, the **last** type is always the return type. `Func<int, string>` takes an `int` and returns a `string`.

## 6. Lambdas

A lambda is a short method without a name, written in the place where you need it. These all do the same thing:

```csharp
// Program
Func<int, int> a = Square;                    // named method
Func<int, int> b = (int x) => { return x * x; };   // statement lambda
Func<int, int> c = x => x * x;                // expression lambda

Console.WriteLine($"{a(4)} {b(4)} {c(4)}");

static int Square(int x) => x * x;
```

Output:

```text
16 16 16
```

Read `x => x * x` as "take `x`, give back `x * x`". The compiler gets the type of `x` from `Func<int, int>`.

### Lambdas can use outside variables

```csharp
// Program
int count = 0;
Action increase = () => count++;

increase();
increase();
Console.WriteLine(count);
```

Output:

```text
2
```

The lambda uses the **variable itself**, not a copy of its value. This is called a **closure**.

## 7. Fixing VideoEncoder with a delegate

Now the publisher can hold a list of methods:

```csharp
// Program
VideoEncoder encoder = new VideoEncoder();
encoder.VideoEncoded += title => Console.WriteLine("Mail: " + title);
encoder.VideoEncoded += title => Console.WriteLine("Text: " + title);
encoder.Encode("Holiday");

class VideoEncoder
{
    public Action<string>? VideoEncoded;      // a public delegate field

    public void Encode(string title)
    {
        Console.WriteLine("Encoding " + title);
        VideoEncoded?.Invoke(title);          // "I finished!"
    }
}
```

Output:

```text
Encoding Holiday
Mail: Holiday
Text: Holiday
```

`VideoEncoder` no longer knows about mail or text. To add WhatsApp, you write one more `+=` **outside** it.

But the field is `public`, so anyone can also do this:

```csharp
encoder.VideoEncoded = null;              // deletes everyone's subscription
encoder.VideoEncoded = MyMethod;          // = instead of +=, replaces everyone
encoder.VideoEncoded?.Invoke("Fake");     // announces a video that never existed
```

On YouTube, this would be a subscriber deleting all the other subscribers, or sending notifications as the channel. We need to block that.

## 8. Events: a protected delegate

Add one word, `event`:

```csharp
public event Action<string>? VideoEncoded;
```

Now code outside the class can do only two things:

| Action | Public delegate | Event |
| --- | --- | --- |
| `+=` subscribe | Yes | Yes |
| `-=` unsubscribe | Yes | Yes |
| `=` replace or clear | Yes | **No** |
| `Invoke` raise | Yes | **No** |

Inside `VideoEncoder`, everything still works. Trying the others from outside gives error CS0070: the event can only appear on the left-hand side of `+=` or `-=`.

**So what is an event?** It is a delegate with restrictions. The delegate stores the methods. The `event` keyword protects that list, so only the publisher can raise it.

It is the same idea as a property protecting a private field.

> Even a child class cannot raise its parent's event directly. This is why the next part uses a `protected` method.

## 9. The standard event pattern

.NET code follows one convention for events. Use it in exams.

```csharp
// Program
Video video = new Video { Title = "Holiday" };
VideoEncoder encoder = new VideoEncoder();     // publisher
MailService mail = new MailService();          // subscriber
TextService text = new TextService();          // subscriber

encoder.VideoEncoded += mail.OnVideoEncoded;   // subscribe
encoder.VideoEncoded += text.OnVideoEncoded;

encoder.Encode(video);

class Video
{
    public string Title { get; set; } = "";
}

// 1. The data to send
class VideoEventArgs : EventArgs
{
    public Video Video { get; }
    public VideoEventArgs(Video video) { Video = video; }
}

// Publisher
class VideoEncoder
{
    // 2. The event
    public event EventHandler<VideoEventArgs>? VideoEncoded;

    public void Encode(Video video)
    {
        Console.WriteLine("Encoding " + video.Title);
        OnVideoEncoded(new VideoEventArgs(video));
    }

    // 3. The method that raises it
    protected virtual void OnVideoEncoded(VideoEventArgs e)
    {
        VideoEncoded?.Invoke(this, e);
    }
}

// Subscribers
class MailService
{
    // 4. The handler
    public void OnVideoEncoded(object? sender, VideoEventArgs e)
    {
        Console.WriteLine("Mail: " + e.Video.Title + " is ready");
    }
}

class TextService
{
    public void OnVideoEncoded(object? sender, VideoEventArgs e)
    {
        Console.WriteLine("Text: " + e.Video.Title + " is ready");
    }
}
```

Output:

```text
Encoding Holiday
Mail: Holiday is ready
Text: Holiday is ready
```

### Every piece explained

- **`VideoEventArgs : EventArgs`** carries the data. To send more data later, add a property here. The handlers' parameters do not change.
- **`EventHandler<VideoEventArgs>`** is a ready-made delegate. Its shape is `void (object? sender, VideoEventArgs e)`. With no data to send, use plain `EventHandler` and pass `EventArgs.Empty`.
- **`sender`** is the object that raised the event. It is useful when one handler listens to several publishers.
- **`?.Invoke`** avoids a crash when nobody has subscribed, because the event is then `null`.
- **`protected virtual`** lets child classes raise the event or change how it is raised. Outsiders cannot call it.

### What happens, step by step

```text
encoder.Encode(video)
   │
   ├─ prints "Encoding Holiday"
   │
   └─ OnVideoEncoded(e)
         │
         └─ VideoEncoded?.Invoke(this, e)
               │
               ├─ mail.OnVideoEncoded(encoder, e)
               └─ text.OnVideoEncoded(encoder, e)
```

These are ordinary method calls, one after another on the same thread. A slow handler makes `Encode` wait. Nothing runs in the background automatically.

## 10. What the compiler does

**A delegate is a class.** `delegate int Calculate(int a, int b);` becomes a sealed class that inherits from `System.MulticastDelegate` and has an `Invoke` method with your signature. A delegate value is therefore an object, and so it can be `null`.

**Delegates are immutable.** `+=` does not change the existing delegate. It builds a new one and stores that, just as `+=` does with a `string`:

```csharp
notify += SendText;
// is really
notify = (Notify)Delegate.Combine(notify, SendText);
```

**An event is a private delegate with two public methods.** `public event Action<string>? VideoEncoded;` becomes roughly:

```csharp
private Action<string>? _videoEncoded;       // hidden, private

public event Action<string>? VideoEncoded
{
    add    { _videoEncoded += value; }       // runs on +=
    remove { _videoEncoded -= value; }       // runs on -=
}
```

This explains the restrictions: outsiders only reach `add` and `remove`, because the delegate itself is private. (The real version is also thread-safe.)

## 11. Common traps

### Calling instead of subscribing

```csharp
encoder.VideoEncoded += mail.OnVideoEncoded();   // ERROR: the brackets call it
encoder.VideoEncoded += mail.OnVideoEncoded;     // correct
```

### Subscribing too late

```csharp
encoder.Encode(video);                           // nobody is listening yet
encoder.VideoEncoded += mail.OnVideoEncoded;     // too late
```

Subscribe first. Events do not replay the past.

### Subscribing twice

Two `+=` with the same method means it runs twice. The list does not remove duplicates.

### Unsubscribing a lambda

```csharp
encoder.VideoEncoded += (s, e) => Console.WriteLine("Hi");
encoder.VideoEncoded -= (s, e) => Console.WriteLine("Hi");   // removes nothing
```

They look the same, but they are two different lambdas. Keep it in a variable if you need to remove it:

```csharp
EventHandler<VideoEventArgs> handler = (s, e) => Console.WriteLine("Hi");
encoder.VideoEncoded += handler;
encoder.VideoEncoded -= handler;                             // works
```

### Forgetting to unsubscribe

The delegate remembers its `Target` (part 2), so the publisher holds a reference to every subscriber. While the publisher is alive, the garbage collector cannot free them. If the publisher lives much longer than the subscriber, use `-=` when the subscriber is finished. Otherwise you have a memory leak.

## 12. Exam answers

**What is a delegate?** A type-safe reference to a method. It can hold any method with a matching return type and parameters, and it can be passed as a parameter. A multicast delegate holds several methods.

**What is an event?** A notification that a publisher object sends to its subscribers when something happens.

**How are they related?** An event is built on a delegate. The delegate defines the signature of the handlers and stores them. The `event` keyword restricts outsiders to `+=` and `-=`, so only the publisher can raise it.

| Delegate | Event |
| --- | --- |
| A type that refers to methods | A class member based on a delegate |
| Can be invoked by anyone who can access it | Can be raised only inside the declaring class |
| Supports `=`, `+=`, `-=` | Outsiders can use only `+=`, `-=` |
| Can be a local variable or parameter | Cannot be a local variable or parameter |
| Used for callbacks and LINQ | Used for notifications |

**Why use events?** Loose coupling (the publisher does not know its subscribers), easy extension (add a subscriber without editing the publisher) and safety (outsiders cannot raise or clear it).

**To write the program from memory**, remember five steps:

1. `EventArgs` class with the data
2. `event EventHandler<T>?` in the publisher
3. `OnXxx` method with `?.Invoke(this, e)`
4. Handler method `(object? sender, T e)` in the subscriber
5. `+=` **before** calling the method that raises it

## 13. Practice

Try each one before opening the answer.

**Q1.** What does this print?

```csharp
// Program
Func<int> f = () => 1;
f += () => 2;
Console.WriteLine(f());
```

<details>
<summary>Answer</summary>

`2`. Both run, but only the last result is returned.

</details>

**Q2.** `encoder.VideoEncoded?.Invoke(...)` gives an error in `Program.cs` but works inside `VideoEncoder`. Why?

<details>
<summary>Answer</summary>

It is an event, so only the class that declares it can raise it.

</details>

**Q3.** Write a `Thermometer` with a `SetTemperature(int value)` method. It raises `TooHot`, with the temperature, when the value is above 40. Subscribe one handler that prints a warning.

<details>
<summary>Answer</summary>

```csharp
// Program
Thermometer t = new Thermometer();
t.TooHot += (sender, e) => Console.WriteLine($"Warning: {e.Temperature} degrees");

t.SetTemperature(30);   // prints nothing
t.SetTemperature(45);

class TooHotEventArgs : EventArgs
{
    public int Temperature { get; }
    public TooHotEventArgs(int temperature) { Temperature = temperature; }
}

class Thermometer
{
    public event EventHandler<TooHotEventArgs>? TooHot;

    public void SetTemperature(int value)
    {
        if (value > 40)
            OnTooHot(new TooHotEventArgs(value));
    }

    protected virtual void OnTooHot(TooHotEventArgs e)
    {
        TooHot?.Invoke(this, e);
    }
}
```

Output:

```text
Warning: 45 degrees
```

</details>

For a harder one, try the bank account question: [Q7 in the mock questions](3-mock-questions.md).
