# 5. Properties

## The problem

A public field is easy to use, but has no protection. A private field with `GetMarks()` and `SetMarks()` is safe, but clumsy. You want the safety of methods with the ease of a field.

## The idea

A **property** looks like a field from outside, but runs code inside.

- `get` runs when someone reads it.
- `set` runs when someone assigns to it. The assigned value arrives in a special word, `value`.

So `s.Marks = 80` runs `set` with `value` equal to 80.

A property usually does not store the data itself. The data sits in a private field, called the **backing field**.

## Kinds

| Kind | Example | Use when |
| --- | --- | --- |
| Full | `get { return _marks; } set { ...check... }` | You need a check |
| Auto | `public string Name { get; set; }` | No check; the compiler makes the backing field |
| Read-only | `public int Id { get; }` | Set only in the constructor or where it is declared |
| Private set | `public int Count { get; private set; }` | Others read, only this class changes |
| Init-only | `public int RollNo { get; init; }` | Set only while creating the object |
| Calculated | `public bool HasPassed => Marks >= 40;` | Worked out from other data, nothing stored |

Adding `required` (`public required string Name { get; set; }`) means the code won't build unless a name is given when the object is created.

## Field vs property

| Field | Property |
| --- | --- |
| Stores data | Controls access to data |
| No code runs | `get` and `set` run code |
| Cannot check values | Can check values |
| Cannot be in an interface (as instance data) | Can be in an interface |
| Usually private | Usually public |

ASP.NET Core relies on properties. When a form is submitted, it fills the public properties of your class, and by default it ignores fields.

## A common mistake

```csharp
public int Marks
{
    get { return Marks; }     // wrong: this calls get again, and again...
}
```

The property returns itself, so it calls itself forever and the program crashes with a stack overflow. Return the field, `_marks`, instead. This is why the `_` naming style helps.

## Exam answer

A property is a class member that gives controlled access to data through `get` and `set` accessors. It provides encapsulation, because the value can be checked before it is stored.

## Build it yourself

Give your `Book` class a price that can't be negative, a title that can be set only at creation, and a calculated property for the price with 13% VAT added.
