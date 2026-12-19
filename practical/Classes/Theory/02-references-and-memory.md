# 2. References and memory

## The problem

You copy a variable, change the copy, and the original changes too. To know when this happens, you need to know what a variable really holds.

## The idea

C# has two kinds of types:

| Value type | Reference type |
| --- | --- |
| The variable holds the value itself | The variable holds a reference to an object |
| Copying copies the value | Copying copies only the reference |
| Cannot normally be `null` | Can be `null` |
| `int`, `double`, `bool`, `struct`, `enum` | `class`, `string`, arrays, `interface`, delegates |

A reference is like a written address. Copy the address onto a second paper, and you have two papers but still one house.

```
 a ──┐
     ├──► [ Student: Name = "Ram" ]
 b ──┘
```

After `b = a`, changing `b.Name` also changes what you see through `a`, because there is only one object.

## Where things live

- **Heap:** where objects live. They can outlive the method that created them.
- **Stack:** working space for the method that is running. Its local variables usually live here and go away when the method ends.

A common mistake is "value types always live on the stack". An `int` that is a field of an object lives on the heap, inside that object.

## Passing an object to a method

The method receives a copy of the reference, so:

- Changing the object (`s.Name = "Sita"`) **is** seen by the caller, because it is the same object.
- Giving the parameter a new object (`s = new Student()`) is **not** seen by the caller, because only the method's copy of the reference changed. To change the caller's variable, use `ref`.

## null

`null` means "refers to no object". Using a member through it gives a `NullReferenceException`.

| Syntax | Meaning |
| --- | --- |
| `Student?` | This variable is allowed to be null |
| `s?.Name` | Read `Name` only if `s` is not null, otherwise give null |
| `name ?? "none"` | Use `"none"` if `name` is null |

## Cleaning up: the garbage collector

You never delete objects yourself. When your program can no longer reach an object, the **garbage collector (GC)**, a part of the CLR, can free its memory. You don't control exactly when.

## Two special cases

- **`string`** is a reference type, but it is immutable: its text never changes. `s.ToUpper()` gives you a new string. That is why strings seem to behave like values.
- **`==`** on two class variables normally asks "are they the same object?". For strings, it compares the text.

## Exam answer

A value type variable stores its data directly, while a reference type variable stores a reference to an object on the heap. Assigning a value type copies the data; assigning a reference type copies only the reference, so both variables refer to the same object.

## Build it yourself

Write a method that takes a `Book` and changes its price, and another that takes an `int` and changes it. Print both before and after the calls, and explain the difference.
