# 6. Static members

## The problem

You want to count how many students were created. If `Count` is a normal field, every student has its own `Count`, so none of them knows the total. The count belongs to the class as a whole.

## The idea

A `static` member belongs to the **class**, not to any one object. There is one copy, shared by everyone.

| Instance member | Static member |
| --- | --- |
| Belongs to an object | Belongs to the class |
| One copy per object | One copy in total |
| Used as `ram.Name` | Used as `Student.Count` |
| Needs an object first | Needs no object |
| Can use instance and static members | Can use only static members directly |

**Why can't a static method use `Name`?** It runs without an object, so "whose name?" has no answer. If it needs an object, pass one in.

You already use static members: in `Console.WriteLine`, `WriteLine` is a static method of the `Console` class. `Main` is static because it must run before any object exists.

## Static class

A class marked `static` can contain only static members. You cannot create objects from it or inherit from it. Use it for helper methods that need no stored data, such as `Math`.

## const vs static readonly

| `const` | `static readonly` |
| --- | --- |
| Value fixed when the code is built | Value set once, when the program runs |
| Only simple values (numbers, text, bool, enum) | Any type |
| Already static, so you don't write it | You write `static` |
| `const double Pi = 3.14159;` | `static readonly DateTime Started = DateTime.Now;` |

## Be careful in web apps

An ASP.NET Core app keeps running and serves many users at once, and they all share its static fields. Never store one user's data in a static field, because another user could see or overwrite it. That is what sessions and databases are for.

## Exam answer

A static member belongs to the class rather than to an object. One copy is shared by all objects, and it is accessed through the class name.

## Build it yourself

Give your `Book` class an automatic ID: the first book gets 1, the second gets 2, and so on. You'll need one static and one normal member.
