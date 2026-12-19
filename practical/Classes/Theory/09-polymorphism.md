# 9. Polymorphism

## The problem

You have a list of employees, and each kind is paid differently. Without polymorphism you write `if engineer... else if doctor...` in every place that needs pay. Each new kind means finding and changing all of them.

## The idea

**Polymorphism** means "many forms": the same call behaves differently depending on the object. You write `e.Pay()`, and each object uses its own version. Adding a new kind of employee needs no change to that code.

## Two types

| Compile-time | Run-time |
| --- | --- |
| Overloading | Overriding |
| Same name, different parameters | Same name, same parameters |
| Usually in the same class | Base and derived class |
| The compiler chooses | The object's real type chooses |
| No inheritance needed | Inheritance needed |
| Also called static or early binding | Also called dynamic or late binding |

**Overloading** needs a different number, type or order of parameters. A different return type alone is not enough.

**Overriding** needs two words:

- `virtual` in the base: "derived classes may replace this".
- `override` in the derived class: "I am replacing it".

In C#, methods are **not** replaceable unless the base says so with `virtual` (or `abstract`).

## How the right method is found

```csharp
Employee e = new Engineer();
e.Pay();
```

There are two types here: the **variable's** type is `Employee`, and the **object's** type is `Engineer`. For a virtual method, the CLR looks at the real object while the program runs, so `Engineer`'s version runs.

## Hiding is different

If a derived class has a method with the same name and parameters but doesn't override, it **hides** the base method. Write `new` to show you meant it; without it, the compiler gives a warning.

| Overriding | Hiding |
| --- | --- |
| `virtual` and `override` | `new` |
| The **object's** type decides | The **variable's** type decides |
| Run time | Compile time |
| The base version is replaced | Both versions still exist |
| Common and useful | Rarely wanted |

With `Employee e = new Engineer();`, an overridden method runs the engineer's version, but a hidden one runs the employee's version.

## Stopping it

`sealed override` means "I replaced this, and classes below me may not replace it again".

## Exam answer

Polymorphism is the ability of one name to take many forms. Compile-time polymorphism is done with method or operator overloading, and run-time polymorphism with overriding, using `virtual` and `override`.

## Build it yourself

Give `Employee` a virtual `Pay()`, and override it in `Engineer` and `Doctor`. Put both in one array and loop over it. Then change one `override` to `new`, run it again, and explain what changed.
