# 1. Class and object

## The problem

A program about students has names, marks and roll numbers. Kept in separate variables, nothing says which marks belong to which name. The code that works on them, such as checking a pass, ends up scattered too.

## The idea

Put the data and the code that uses it together in one unit.

- **Class:** a blueprint. It describes what data and actions something has.
- **Object:** a real thing made from that blueprint, with its own data. It is also called an **instance**.

One class can make any number of objects. Writing a class creates no objects, just as drawing a house plan builds no house.

## What a class contains

| Member | What it is | Example |
| --- | --- | --- |
| Field | A variable that stores data | `private int _marks;` |
| Property | Controlled access to data | `public int Marks { get; set; }` |
| Method | An action | `public bool HasPassed()` |
| Constructor | Code that runs when an object is created | `public Student()` |
| Indexer | Lets you use `[ ]` on the object | `public int this[int i]` |
| Event | A notification the object can send | `public event Action? Failed;` |

## How it works

`Student s = new Student();` has three parts:

1. `Student s` declares a variable that can refer to a student.
2. `new Student()` creates the object and runs its constructor.
3. `=` makes the variable refer to that object.

Fields you don't set get a default value: `0` for numbers, `false` for `bool`, `null` for classes and strings. Local variables inside a method get no default, so you must assign them before use.

The word `this` inside a class means "the object this code is running on". You need it when a parameter has the same name as a field: `this.name = name;`.

## Every class inherits from `object`

Even if you don't write it, every class gets these methods from `object`:

- `ToString()`: text form of the object. By default it returns the type's name.
- `Equals()`: is this equal to another object? By default, only if it is the same object.
- `GetHashCode()`: a number used by collections such as `Dictionary`.
- `GetType()`: the object's actual type.

## The four ideas of OOP

| Idea | Meaning | Note |
| --- | --- | --- |
| Encapsulation | Keep data safe inside the class | [4](04-access-and-encapsulation.md), [5](05-properties.md) |
| Inheritance | Build a class on top of another | [8](08-inheritance.md) |
| Polymorphism | One name, many behaviours | [9](09-polymorphism.md) |
| Abstraction | Show what it does, hide how | [10](10-special-classes.md) |

## Exam answer

A class is a user-defined type that groups data and the methods that work on it. An object is an instance of a class, created with `new`, with its own copy of the instance data.

## Build it yourself

Make a `Book` class with a title, an author and a price, and a method that tells whether the price is above 500. Create two books and print the result for each.
