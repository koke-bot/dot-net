# 8. Inheritance

## The problem

`Engineer` and `Doctor` both have a name and a salary. If you write these in both classes, every later change must be made twice.

## The idea

Put what they share in a **base class**. Each **derived class** gets it automatically and adds only what is different.

```csharp
class Employee { public string Name = ""; }
class Engineer : Employee { public double Bonus; }   // has Name and Bonus
```

| Word | Also called |
| --- | --- |
| Base class | Parent, superclass |
| Derived class | Child, subclass |

## The test: "is a"

Use inheritance only if the sentence is true: an engineer **is an** employee. A car is not an engine; it **has an** engine. For "has a", make the engine a field or property inside `Car`. This is called **composition**.

## What is inherited

- Public and protected members can be used in the derived class.
- Private members are still inside the object, but the derived class cannot use them directly.
- Constructors are not inherited.

## The word `base`

- `: base(name, salary)` after a constructor passes values to the base constructor.
- `base.Pay()` inside a method runs the base class's version.

If the base class has no parameterless constructor, the derived class **must** call one with `: base(...)`.

## Types of inheritance

| Type | Shape | In C#? |
| --- | --- | --- |
| Single | A → B | Yes |
| Multilevel | A → B → C | Yes |
| Hierarchical | A → B and A → C | Yes |
| Multiple | A and B → C | Not with classes; use interfaces |

**Why not multiple classes?** If both bases had their own version of a method, which one should the derived class get? This is called the **diamond problem**. C# avoids it by allowing only one base class.

## A derived object can be used as its base type

```csharp
Employee e = new Engineer();
```

This is allowed because an engineer is an employee. Through `e` you can only use members that `Employee` has. Going back needs a check: `if (e is Engineer eng) { ... }`. This is the foundation of polymorphism, the next topic.

## Good and bad sides

- **Good:** less repeated code, and one place to fix shared behaviour.
- **Bad:** derived classes depend closely on the base, so changing the base can break them. Avoid long chains.

## Exam answer

Inheritance lets a derived class reuse and extend the members of a base class. It represents an "is a" relationship and is written with `:`. C# supports only one base class, but many interfaces.

## Build it yourself

2081 B10: make an `Employee` superclass with `Engineer` and `Doctor` subclasses. Give each its own extra data, and pass the shared data up with `base`.
