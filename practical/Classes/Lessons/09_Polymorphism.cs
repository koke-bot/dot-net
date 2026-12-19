// LESSON 9: POLYMORPHISM
//
// Polymorphism = one name, many behaviours.
//
// 1. Overloading: same method name, different parameters. Chosen at compile time.
// 2. Overriding:  the derived class replaces a base method. Chosen at run time.
//                 Base says "virtual", derived says "override".
//
// Hiding ("new") looks similar to overriding, but is different:
//   override  the OBJECT's type decides which method runs
//   new       the VARIABLE's type decides which method runs

namespace Classes.Lesson09;

class Printer
{
    public void Print(int n) { Console.WriteLine($"Number: {n}"); }
    public void Print(string s) { Console.WriteLine($"Text: {s}"); }
}

class Animal
{
    public virtual void Speak() { Console.WriteLine("Animal sound"); }
    public void Describe() { Console.WriteLine("I am an animal"); }
}

class Dog : Animal
{
    public override void Speak() { Console.WriteLine("Woof"); }          // overriding
    public new void Describe() { Console.WriteLine("I am a dog"); }      // hiding
}

class Cat : Animal
{
    public override void Speak() { Console.WriteLine("Meow"); }
}

static class Demo
{
    public static void Run()
    {
        Printer p = new Printer();
        p.Print(5);                  // Number: 5
        p.Print("Hi");               // Text: Hi

        // Why overriding is useful: this loop works for every Animal,
        // including ones written later.
        Animal[] animals = { new Dog(), new Cat() };
        foreach (Animal a in animals)
            a.Speak();               // Woof, then Meow

        // Variable type: Animal. Object type: Dog.
        Animal x = new Dog();
        x.Speak();                   // Woof            (object decides)
        x.Describe();                // I am an animal  (variable decides)
    }
}
