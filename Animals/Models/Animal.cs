using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Animals.Models;

// საბაზო კლასი. ყოველი ცხოველი ინახავს საკუთარ მონაცემებს (სახელი, ასაკი).
// ატრიბუტები საჭიროა, რომ JSON/XML ფაილიდან ჩატვირთვისას სწორი
// მემკვიდრე კლასი (Dog, Cat ...) შეიქმნას.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Dog), "Dog")]
[JsonDerivedType(typeof(Cat), "Cat")]
[JsonDerivedType(typeof(Cow), "Cow")]
[JsonDerivedType(typeof(Duck), "Duck")]
[XmlInclude(typeof(Dog))]
[XmlInclude(typeof(Cat))]
[XmlInclude(typeof(Cow))]
[XmlInclude(typeof(Duck))]
public abstract class Animal
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }

    // ცხოველის სახეობა (Dog, Cat ...)
    [JsonIgnore, XmlIgnore]
    public string Kind => GetType().Name;

    // ხმა, რომელსაც ცხოველი გამოსცემს
    [JsonIgnore, XmlIgnore]
    public string Sound => MakeSound();

    protected abstract string MakeSound();

    protected Animal() { }

    protected Animal(string name, int age)
    {
        Name = name;
        Age = age;
    }
}

public class Dog : Animal
{
    public string Breed { get; set; } = string.Empty;

    public Dog() { }
    public Dog(string name, int age, string breed) : base(name, age) => Breed = breed;

    protected override string MakeSound() => "Woof-woof!";
}

public class Cat : Animal
{
    public bool IsIndoor { get; set; }

    public Cat() { }
    public Cat(string name, int age, bool isIndoor) : base(name, age) => IsIndoor = isIndoor;

    protected override string MakeSound() => "Meow!";
}

public class Cow : Animal
{
    public double MilkPerDay { get; set; }

    public Cow() { }
    public Cow(string name, int age, double milkPerDay) : base(name, age) => MilkPerDay = milkPerDay;

    protected override string MakeSound() => "Moo!";
}

public class Duck : Animal
{
    public bool CanFly { get; set; }

    public Duck() { }
    public Duck(string name, int age, bool canFly) : base(name, age) => CanFly = canFly;

    protected override string MakeSound() => "Quack-quack!";
}
