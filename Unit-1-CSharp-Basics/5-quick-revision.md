# Unit 1: quick revision

Read this the night before and on exam morning.

- **Property** is accessed by name; **indexer** is accessed by index and is always named `this[...]`.
- **Overloading** = compile time. **Overriding** (`virtual` + `override`) = run time.
- **Hiding** uses `new` and follows the *reference* type. **Overriding** follows the *object* type.
- **Abstract class**: shared code, one base only. **Interface**: contract, many allowed. **Sealed**: cannot be inherited.
- **Struct** = value type grouping data. **Enum** = named integer constants starting from 0.
- **Partial class**: one class in many files; same name, namespace and assembly.
- **Delegate** = type-safe method reference. **Event** = delegate restricted to `+=` and `-=` from outside.
- **Generics** give type safety and avoid boxing. `List<T>` replaces `ArrayList`.
- **Custom exception** = class that inherits `Exception` and calls `: base(message)`.
- `finally` runs whether or not an exception occurs.
- **Expression lambda** `x => x * x`; **statement lambda** `x => { return x * x; }`.
- **LINQ** queries are deferred until you loop over them or call `ToList()`, `Count()` and similar.
- `await` frees the thread during I/O. Return `Task` or `Task<T>`.
- **Positional** attribute parameter = constructor argument, required. **Named** = public property, optional.

**Object creation order:** derived field initializers → base field initializers → base constructor → derived constructor.
