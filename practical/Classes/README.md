# Classes in C#

Read the theory, then build the practical yourself. Each note ends with a task called "Build it yourself".

## Theory

| No. | Note | Main idea |
| --- | --- | --- |
| 1 | [Class and object](Theory/01-class-and-object.md) | A class is the blueprint; an object is the real thing |
| 2 | [References and memory](Theory/02-references-and-memory.md) | A variable refers to an object; it doesn't contain it |
| 3 | [Constructors](Theory/03-constructors.md) | Give every object a correct start |
| 4 | [Access modifiers and encapsulation](Theory/04-access-and-encapsulation.md) | Hide data and control how it changes |
| 5 | [Properties](Theory/05-properties.md) | Looks like a field, runs code inside |
| 6 | [Static members](Theory/06-static-members.md) | One copy shared by the whole class |
| 7 | [Indexers](Theory/07-indexers.md) | Use `[ ]` on your own object |
| 8 | [Inheritance](Theory/08-inheritance.md) | Build a class on top of another |
| 9 | [Polymorphism](Theory/09-polymorphism.md) | One name, many behaviours |
| 10 | [Abstract, interface, sealed, partial](Theory/10-special-classes.md) | Special kinds of classes |

Go in order, because later notes use the earlier ones.

## Finished examples

The [Lessons](Lessons) folder has one finished example per note, with the same numbers. Try the task yourself first, and look there only if you get stuck. To run one from this folder:

```bash
dotnet run -- 1
```
