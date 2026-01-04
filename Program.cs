using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.ConstrainedExecution;

public interface IMyCloneable<T> where T : class
{
    T MyClone();
}

public abstract class Animal : ICloneable, IMyCloneable<Animal>
{
    public string Name { get; set; }
    public int Old {  get; set; }
    public string Location { get; set; }

    protected Animal(string name, int old, string location)
    {
        Name = name;
        Old = old;
        Location = location;
    }

    protected Animal(Animal other)
    {
        Name = other.Name;
        Old = other.Old;
        Location = other.Location;
    }

    public abstract Animal MyClone();
    public object Clone() => MyClone();

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Имя: {Name}, Возраст: {Old}, Местоположение: {Location}");
    }
}

public abstract class LandAnimal : Animal
{
    public int Speed { get; set; }
    public int Size { get; set; }

    protected LandAnimal (string name, int old, string location, int speed, int size) : base(name, old, location)
    {
        Speed = speed;
        Size = size;
    }

    protected LandAnimal(LandAnimal other) : base(other) 
    {
        Speed= other.Speed;
        Size= other.Size;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Скорость: {Speed}, Рвзмер: {Size}");
    }
}

public abstract class FlyingAnimal : Animal
{
    public int WingSpan { get; set; }

    protected FlyingAnimal(string name, int old, string location, int wingSpan) : base(name, old, location) 
    {
        WingSpan = wingSpan;
    }

    protected FlyingAnimal(FlyingAnimal other) : base(other)
    {
        WingSpan = other.WingSpan;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"РАзмах крыла: {WingSpan}");
    }
}

public class Feline : LandAnimal
{
    public string Type {  get; set; }
    public float HairLength { get; set; }

    public Feline(string name, int old, string location, int speed, int size, string type, float hairLength) : base (name, old, location, speed, size)
    {
        Type = type;
        HairLength = hairLength;
    }

    private Feline(Feline other) : base(other)
    {
        Type = other.Type;
        HairLength= other.HairLength;
    }

    public override Animal MyClone() => new Feline(this);

    public override void DisplayInfo()
    {
        Console.WriteLine("Кошачьи");
        base.DisplayInfo();
        Console.WriteLine($"Тип: {Type}, Длина шерсти: {HairLength}");
    }
}

public class PredatorBirds : FlyingAnimal
{
    public string Plumage {  get; set; }
    public string Prey { get; set; }

    public PredatorBirds (string name, int old, string location, int wingSpan, string plumage, string prey) : base(name, old, location, wingSpan)
    {
        Plumage = plumage;
        Prey = prey;
    }

    private PredatorBirds(PredatorBirds other) : base(other)
    {
        Plumage= other.Plumage;
        Prey= other.Prey;
    }

    public override Animal MyClone() => new PredatorBirds(this);

    public override void DisplayInfo()
    {
        Console.WriteLine("Хищная птица");
        base.DisplayInfo();
        Console.WriteLine($"Оперение: {Plumage}, Добыча: {Prey}");
    }
}

public class CloneDemo
{
    public static void Main()
    {
        var originalFeline = new Feline("Барсик", 4, "Зоопарк", 30, 10, "Барс", 5);
        var originalPredatorBird = new PredatorBirds("Орел", 2, "Степь", 10, "Перья", "Полевки");

        Console.WriteLine("Оригинальные объекты");
        originalFeline.DisplayInfo();
        Console.WriteLine();
        originalPredatorBird.DisplayInfo();

        Console.WriteLine("\nКлонирование с помощью IMyCloneable:");

        var clonedFeline = originalFeline.MyClone();
        var clonedPredatorBird = originalPredatorBird.MyClone();

        Console.WriteLine("\nКлоны (через IMyCloneable):");
        clonedFeline.DisplayInfo();
        Console.WriteLine();
        clonedPredatorBird.DisplayInfo();

        Console.WriteLine($"\nСравнение объектов:");
        Console.WriteLine($"originalFeline == clonedFeline: {originalFeline == clonedFeline}");
        Console.WriteLine($"clonedFeline.Equals(clonedFeline): {originalFeline.Equals(clonedFeline)}");
        Console.WriteLine($"Тип clonedFeline: {clonedFeline.GetType().Name}");

        Console.WriteLine("\nКлонирование с помощью ICloneable:");

        var cloneableFeline = (Animal)originalFeline.Clone();
        var cloneablePredatorBird = (Animal)originalPredatorBird.Clone();

        Console.WriteLine("\nКлоны (через ICloneable):");
        cloneableFeline.DisplayInfo();
        Console.WriteLine();
        cloneablePredatorBird.DisplayInfo();

        Console.WriteLine("\n=== Модификация клона ===");
        Feline modifiedFeline = (Feline)originalFeline.MyClone();
        modifiedFeline.Name = "БАРС";
        modifiedFeline.Old = 1;

        Console.WriteLine("\nОригинальный автомобиль:");
        originalFeline.DisplayInfo();
        Console.WriteLine("\nМодифицированный клон:");
        modifiedFeline.DisplayInfo();
    }
}
