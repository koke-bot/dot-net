# 3. Constructors

## The problem

If someone creates a student and forgets to set the name, the object exists but is not usable. You want it to be impossible to create an incomplete object.

## The idea

A **constructor** is a special member that runs automatically when an object is created. Its job is to give the object a correct starting state.

Rules:

- It has the same name as the class.
- It has no return type, not even `void`.
- You don't call it like a normal method. `new` calls it.
- It can be overloaded, meaning you can have several with different parameters.

`public void Student()` is an error: with a return type it counts as a method, and a method cannot have the same name as its class.

## Types

| Type | What it does | When to use it |
| --- | --- | --- |
| Default (parameterless) | Takes no values | Sensible defaults exist |
| Parameterized | Takes values | The object needs data to be valid |
| Copy | Takes another object of the same class | You want a separate copy |
| Static | Sets up the class itself, not an object | Preparing static data |
| Private | Can only be called inside the class | Stopping others from using `new` |

## The free constructor

If you write no constructor, the compiler adds an empty one. **As soon as you write any instance constructor, the free one is gone.** So if you only write `Student(string name)`, then `new Student()` is an error.

This is useful: it forces everyone to supply a name.

## Calling one constructor from another

- `: this(...)` calls another constructor in the **same** class, to avoid repeating code.
- `: base(...)` calls a constructor in the **base** class.

The called constructor finishes before the body of the calling one starts.

## Static constructor

- No access modifier and no parameters, and only one per class.
- Runs once, before the first object is created or the first static member is used.
- The CLR calls it. You cannot.

## Order when an object is created

1. Derived class field initializers
2. Base class field initializers
3. Base class constructor
4. Derived class constructor

The base constructor runs before the derived one because the derived part may depend on it.

## Constructor vs method

| Constructor | Method |
| --- | --- |
| Same name as the class | Any other valid name |
| No return type | Must have one, or `void` |
| Runs automatically with `new` | Runs when you call it |
| Not inherited | Inherited |
| Sets up the object | Does work |

## Exam answer

A constructor is a special member with the same name as its class and no return type, run automatically when an object is created to initialize it. The types are default, parameterized, copy, static and private.

## Build it yourself

Fix the two constructors in `Unit1/src/Basics.cs`. Then add a copy constructor to your `Book` class and prove that changing the copy leaves the original alone.
