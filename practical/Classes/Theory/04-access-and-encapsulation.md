# 4. Access modifiers and encapsulation

## The problem

If a bank account's balance is open to everyone, any code can write `account.Balance = -5000`. When the balance is wrong, you must search the whole program to find out who did it.

## The idea

**Encapsulation** means keeping data together with the code that uses it, hiding that data, and letting others change it only through members that check the change.

**Access modifiers** are the tool. They say who can use a class or member.

| Modifier | Who can use it |
| --- | --- |
| `public` | Any code |
| `private` | Only the same class |
| `protected` | The same class and classes derived from it |
| `internal` | Any code in the same assembly (the built project) |
| `protected internal` | Same assembly, **or** a derived class anywhere |
| `private protected` | Derived classes, but only in the same assembly |

**Defaults when you write nothing:** members of a class are `private`. A class that is not inside another class is `internal`.

## What you gain

- **Correct data:** there is one place where the rules are checked.
- **Easy debugging:** only that class could have set a wrong value.
- **Freedom to change:** you can change how data is stored without breaking code that uses the class.

## How to choose

Start with `private` and open up only what others need. Making something public later is easy. Making it private later breaks everyone who used it.

- Fields: `private`
- What others should use: `public` methods and properties
- Helper methods: `private`
- What only derived classes need: `protected`

## Encapsulation vs abstraction

| Encapsulation | Abstraction |
| --- | --- |
| Hides **data** | Hides **complexity** |
| About protection | About simplicity |
| Done with access modifiers and properties | Done with abstract classes and interfaces |

Private is not a security feature against attackers. It protects your design from mistakes by other code.

## Exam answer

Encapsulation is wrapping data and methods in one class and restricting direct access to the data. In C# it is done by making fields `private` and exposing them through `public` properties or methods.

## Build it yourself

Make a `BankAccount` class where the balance can only change through deposit and withdraw, and can never become negative. Then try to break it from outside the class.
