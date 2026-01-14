using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Reflection;

// ==========================================================
// 1. LOGIKA PROGRAMU (Top-level statements)
// ==========================================================

// --- Pełnomocnik zabezpieczający ---
ICar car = new CarProxy(new Driver(12));
car.Drive(); // Wynik: Kierowca jest za młody

// --- Pełnomocnik właściwości ---
var creature = new CreatureWithProperty();
creature.Agility = 12; // Wynik: Przypisanie 12 do właściwości agility

// --- Pełnomocnik wartości ---
Console.WriteLine(10m * 5.Percent()); // Wynik: 0.50
Console.WriteLine(2.Percent() + 3.Percent()); // Wynik: 5%

// --- Pełnomocnik wirtualny ---
var img = new LazyBitmap("pokemon.png");
DrawImage(img); // Załaduje i narysuje dopiero tutaj

// --- Pełnomocnik kompozytu (SoA) ---
var creatures2 = new CreaturesSoA(100);
foreach (var c in creatures2) { c.X++; }

// ==========================================================
// 2. DEFINICJE TYPÓW (Klasy i Interfejsy)
// ==========================================================

// --- Pełnomocnik zabezpieczający ---
public interface ICar { void Drive(); }

public class Car : ICar
{
    public void Drive() => Console.WriteLine("Ktoś mną kieruje");
}

public class Driver
{
    public int Age { get; set; }
    public Driver(int age) => Age = age;
}

public class CarProxy : ICar
{
    private Car car = new Car();
    private Driver driver;
    public CarProxy(Driver driver) => this.driver = driver;

    public void Drive()
    {
        if (driver.Age >= 16) car.Drive();
        else Console.WriteLine("Kierowca jest za młody");
    }
}

// --- Pełnomocnik właściwości ---
public class Property<T> where T : new()
{
    private T value;
    private readonly string name;
    public T Value
    {
        get => value;
        set
        {
            if (Equals(this.value, value)) return;
            Console.WriteLine($"Przypisanie {value} do właściwości {name}");
            this.value = value;
        }
    }
    public Property() : this(default(T)) { }
    public Property(T value, string name = "")
    {
        this.value = value;
        this.name = name;
    }

    public static implicit operator T(Property<T> property) => property.Value;
    // Uwaga: To wymaga jawnego rzutowania lub przypisania do Value
}

public class CreatureWithProperty
{
    private readonly Property<int> agility = new Property<int>(10, nameof(agility));
    public int Agility
    {
        get => agility.Value;
        set => agility.Value = value;
    }
}

// --- Pełnomocnik wartości ---
public struct Percentage
{
    public readonly decimal value;
    internal Percentage(decimal value) => this.value = value;

    public static decimal operator *(decimal f, Percentage p) => f * p.value;
    public static Percentage operator +(Percentage a, Percentage b) => new Percentage(a.value + b.value);
    public override string ToString() => $"{value * 100}%";
}

public static class PercentageExtensions
{
    public static Percentage Percent(this int value) => new Percentage(value / 100.0m);
    public static Percentage Percent(this decimal value) => new Percentage(value / 100.0m);
}

// --- Pełnomocnik kompozytu: SoA ---
public class CreaturesSoA : IEnumerable<CreatureSoAStruct>
{
    private readonly int size;
    internal byte[] age;
    internal int[] x, y;

    public CreaturesSoA(int size)
    {
        this.size = size;
        age = new byte[size];
        x = new int[size];
        y = new int[size];
    }

    public CreatureSoAStruct this[int index] => new CreatureSoAStruct(this, index);

    public IEnumerator<CreatureSoAStruct> GetEnumerator()
    {
        for (int pos = 0; pos < size; ++pos)
            yield return new CreatureSoAStruct(this, pos);
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public struct CreatureSoAStruct
{
    private readonly CreaturesSoA creatures;
    private readonly int index;
    public CreatureSoAStruct(CreaturesSoA creatures, int index)
    {
        this.creatures = creatures;
        this.index = index;
    }
    public ref byte Age => ref creatures.age[index];
    public ref int X => ref creatures.x[index];
    public ref int Y => ref creatures.y[index];
}

// --- Pełnomocnik kompozytu (Masonry) ---
public class MasonrySettings
{
    private bool[] flags = new bool[3];
    public bool Pillars { get => flags[0]; set => flags[0] = value; }
    public bool Walls { get => flags[1]; set => flags[1] = value; }
    public bool Floors { get => flags[2]; set => flags[2] = value; }

    public bool? All
    {
        get
        {
            if (flags.All(f => f == flags[0])) return flags[0];
            return null;
        }
        set
        {
            if (!value.HasValue) return;
            for (int i = 0; i < flags.Length; ++i) flags[i] = value.Value;
        }
    }
}

// --- Pełnomocnik wirtualny ---
public interface IImage { void Draw(); }

public class Bitmap : IImage
{
    private readonly string filename;
    public Bitmap(string filename)
    {
        this.filename = filename;
        Console.WriteLine($"Ładowanie obrazu z {filename}");
    }
    public void Draw() => Console.WriteLine($"Rysowanie obrazu {filename}");
}

public class LazyBitmap : IImage
{
    private readonly string filename;
    private Bitmap bitmap;
    public LazyBitmap(string filename) => this.filename = filename;

    public void Draw()
    {
        if (bitmap == null) bitmap = new Bitmap(filename);
        bitmap.Draw();
    }
}

// Metoda pomocnicza dla obrazów
public static class ImageFunctions
{
    public static void DrawImage(IImage img)
    {
        Console.WriteLine("Zamierzam narysować obraz");
        img.Draw();
        Console.WriteLine("Zakończyłem rysowanie obrazu");
    }
}

// --- Dynamiczny pełnomocnik do logowania ---
public interface IBankAccount
{
    void Deposit(int amount);
    bool Withdraw(int amount);
}

public class BankAccount : IBankAccount
{
    private int balance;
    public void Deposit(int amount) => balance += amount;
    public bool Withdraw(int amount) { balance -= amount; return true; }
    public override string ToString() => $"Balance: {balance}";
}

public class Log<T> : DynamicObject where T : class, new()
{
    private readonly T subject;
    private Dictionary<string, int> methodCallCount = new Dictionary<string, int>();

    protected Log(T subject) => this.subject = subject;

    public static I As<I>() where I : class
    {
        if (!typeof(I).IsInterface) throw new ArgumentException("Musi być interfejsem");
        // W prawdziwym kodzie używa się tu bibliotek typu ImpromptuInterface
        // Tutaj uproszczona logika:
        return null;
    }

    public override bool TryInvokeMember(InvokeMemberBinder binder, object[] args, out object result)
    {
        Console.WriteLine($"Wywołanie metody {binder.Name}");
        methodCallCount[binder.Name] = methodCallCount.GetValueOrDefault(binder.Name) + 1;
        result = subject.GetType().GetMethod(binder.Name)?.Invoke(subject, args);
        return true;
    }
}