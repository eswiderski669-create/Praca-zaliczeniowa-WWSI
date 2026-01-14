using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;

// ==========================================================
// 1. INSTRUKCJE NAJWYŻSZEGO POZIOMU (Logika programu)
// ==========================================================

// Pierwszy przykład: Problem z referencją
var jan = new Person("Jan Kowalski", new Address("Mickiewicza", 123));
var janina = jan;
janina.Name = "Janina Kowalska";  // Teraz zadziała, bo usunęliśmy readonly
janina.Address.HouseNumber = 321;
Console.WriteLine($"Jan: {jan.Name}, {jan.Address.HouseNumber}"); // Janina Kowalska, 321

// Przykład z ICloneable (Kopia płytka)
var jan2 = new Person("Jan Kowalski", new Address("Mickiewicza", 123));
var janina2 = (Person)jan2.Clone();
janina2.Name = "Janina Kowalska";
janina2.Address.HouseNumber = 321;
Console.WriteLine($"Jan2: {jan2.Name}, {jan2.Address.HouseNumber}"); // Jan Kowalski, 321 (Ups! Adres się zmienił)

// Przykład z DeepCopy (Konstruktor kopiujący)
var jan3 = new Person("Jan Kowalski", new Address("Mickiewicza", 123));
var janina3 = new Person(jan3);
janina3.Name = "Janina Kowalska";
janina3.Address.HouseNumber = 321;
Console.WriteLine($"Jan3: {jan3.Name}, {jan3.Address.HouseNumber}"); // Jan Kowalski, 123 (SUKCES!)

// ==========================================================
// 2. DEKLARACJE TYPÓW (Klasy i interfejsy)
// ==========================================================

[Serializable] // Potrzebne do BinaryFormatter
public class Address : IDeepCopyable<Address>
{
    public string StreetName;
    public int HouseNumber;
    public string City;     // Dodane dla kompletności przykładu fabryki
    public int Suite;       // Dodane dla kompletności przykładu fabryki

    public Address() { } // Dla XmlSerializer
    public Address(string streetName, int houseNumber)
    {
        StreetName = streetName;
        HouseNumber = houseNumber;
    }

    // Konstruktor kopiujący
    public Address(Address other)
    {
        StreetName = other.StreetName;
        HouseNumber = other.HouseNumber;
        City = other.City;
        Suite = other.Suite;
    }

    public Address DeepCopy() => new Address(this);
}

[Serializable]
public class Person : ICloneable, IDeepCopyable<Person>
{
    public string Name; // Usunięto readonly, by móc wykonać janina.Name = ...
    public Address Address;

    public Person() { } // Dla XmlSerializer
    public Person(string name, Address address)
    {
        Name = name;
        Address = address;
    }

    // Konstruktor kopiujący
    public Person(Person other)
    {
        Name = other.Name;
        Address = new Address(other.Address);
    }

    public object Clone() => MemberwiseClone();

    public Person DeepCopy() => new Person(this);
}

interface IDeepCopyable<T>
{
    T DeepCopy();
}

// Metody rozszerzające do Serializacji
public static class ExtensionMethods
{
    public static T DeepCopy<T>(this T self)
    {
        using (var stream = new MemoryStream())
        {
#pragma warning disable SYSLIB0011 // BinaryFormatter jest przestarzały, ale zachowujemy go zgodnie z tekstem
            BinaryFormatter formatter = new BinaryFormatter();
            formatter.Serialize(stream, self);
            stream.Seek(0, SeekOrigin.Begin);
            return (T)formatter.Deserialize(stream);
#pragma warning restore SYSLIB0011
        }
    }
}

public class EmployeeFactory
{
    private static Person main = new Person(null, new Address("Paderewskiego 123", 0) { City = "Warszawa" });
    private static Person aux = new Person(null, new Address("Paderewskiego 123B", 0) { City = "Warszawa" });

    public static Person NewMainOfficeEmployee(string name, int suite) => NewEmployee(main, name, suite);
    public static Person NewAuxOfficeEmployee(string name, int suite) => NewEmployee(aux, name, suite);

    private static Person NewEmployee(Person proto, string name, int suite)
    {
        var copy = proto.DeepCopy();
        copy.Name = name;
        copy.Address.Suite = suite;
        return copy;
    }
}