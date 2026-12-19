# 10. Abstract, interface, sealed, partial

## Abstract class

**Problem:** every shape has an area, but a plain "shape" has no formula for it. You also don't want anyone to create a plain "shape".

**Idea:** an abstract class is an unfinished base class. It can contain:

- **Abstract methods:** no body. Each derived class must write its own, unless it is abstract too.
- **Normal methods:** with a body, shared by all.

You cannot use `new` on it. It can still have a constructor, which derived classes call through `base`.

## Interface

**Problem:** an invoice and a photo can both be saved, but they have nothing else in common. A shared base class would make no sense.

**Idea:** an interface is a **contract**. It lists what a class must be able to do, not how. Any class can sign it, and one class can sign many.

Code can then ask for "anything that can be saved" without caring what it is. ASP.NET Core's dependency injection commonly works this way: your code asks for an interface, and the real class behind it can be swapped.

Interface members are public by default. Since C# 8 an interface may also give a default body, but it still cannot have instance fields.

## Sealed class

**Problem:** a class is complete, and changing its behaviour through inheritance would be wrong or unsafe.

**Idea:** `sealed` stops anyone from inheriting from it. You can still create objects. `string` is a sealed class.

## Comparison (Model A1)

| Point | Abstract class | Interface | Sealed class |
| --- | --- | --- | --- |
| Purpose | Shared base for related classes | Contract for any class | Stop inheritance |
| Create objects | No | No | Yes |
| Can be inherited | Yes | Implemented | No |
| Method bodies | Some have them, some don't | Normally none | All have them |
| Instance fields | Yes | No | Yes |
| Instance constructor | Yes | No | Yes |
| How many per class | One base class | Many | Not applicable |

## Which one?

1. Related classes that share code → **abstract class**
2. Unrelated classes that share an ability → **interface**
3. Nobody should extend it → **sealed class**

You can combine the first two: `class Circle : Shape, ISaveable`. The base class must come first.

A class can't be both `abstract` and `sealed`: one must be inherited to be useful, the other can't be.

## Partial class

**Problem:** a tool generates part of a class for you, and you write the rest. If both are in one file, the tool overwrites your work each time it runs.

**Idea:** `partial` lets one class be split over several files. The compiler joins the parts into one normal class, so nothing is different when the program runs.

Rules:

- Every part uses the word `partial`.
- All parts have the same name, namespace and assembly.
- Access modifiers must not conflict.
- If one part is `sealed` or `abstract`, the whole class is.

Uses: separating generated code, several people working on one class, and organising a large class. If a class is big because it does too many jobs, though, split it into different classes instead.

## Exam answer

- **Abstract class:** a class that cannot be instantiated and may contain methods without bodies, which derived classes must implement.
- **Interface:** a contract of members that a class must implement. A class can implement many.
- **Sealed class:** a class that cannot be inherited.
- **Partial class:** a class whose definition is split over several parts, joined by the compiler.

## Build it yourself

Make an abstract `Shape` with an abstract area and a normal print method, then a `Circle` and a `Rectangle`. Add an `ISaveable` interface to only one of them. This is close to a full answer for Model A1.
