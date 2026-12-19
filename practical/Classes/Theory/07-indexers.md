# 7. Indexers

## The problem

Your class holds a list of things, such as the seven days in a `Week`. Writing `week.GetDay(0)` works, but `week[0]` is more natural.

## The idea

An **indexer** lets an object be used with `[ ]`, like an array. The class decides what the brackets mean.

```csharp
public string this[int index]
{
    get { return _days[index]; }
    set { _days[index] = value; }
}
```

- It is named `this`, because you use it on the object itself.
- The parameter in `[ ]` is whatever the user puts in the brackets.
- `get` and `set` work just as they do in a property.

The index doesn't have to be a number. `phoneBook["Ram"]` is an indexer with a `string`. You have probably used one already: `list[0]` and `dictionary["key"]` are both indexers.

## Property vs indexer

| Property | Indexer |
| --- | --- |
| Accessed by name: `obj.Name` | Accessed by index: `obj[0]` |
| Has its own name | Always named `this` |
| No parameters | At least one parameter |
| Can be static | Cannot be static |
| Cannot be overloaded | Can be overloaded |
| Gives one value | Gives one of many values |

## When to use it

Only when your class really acts like a collection. `student[0]` would confuse the reader, because nobody can guess what item 0 of a student is.

## Exam answer

An indexer is a class member that allows an object to be accessed with an index, like an array. It is declared with the `this` keyword and has `get` and `set` accessors.

## Build it yourself

Make a `BookShelf` class with 5 places. Allow `shelf[0] = "..."`, and give a clear error message if the index is outside the shelf.
