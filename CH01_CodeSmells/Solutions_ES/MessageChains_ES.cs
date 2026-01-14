using System;

// ==========================================================
// 1. LOGIKA WYWOŁANIA (Instrukcje najwyższego poziomu)
// ==========================================================

// Przykład wywołania po refaktoryzacji
var car = new RefactoringToDesignPatterns.CH01_CodeSmells.Solutions_ES.Car();
string cylinderSize = car.GetCylinderSize();

Console.WriteLine($"Rozmiar cylindra: {cylinderSize}");


// ==========================================================
// 2. DEKLARACJA PRZESTRZENI NAZW I TYPÓW
// ==========================================================

namespace RefactoringToDesignPatterns.CH01_CodeSmells.Solutions_ES
{
    public class Engine
    {
        public Cylinder GetCylinder()
        {
            return new Cylinder();
        }
    }

    public class Cylinder
    {
        public string GetSize()
        {
            return "2.0L";
        }
    }

    public class Car
    {
        // Refaktoryzacja: Wprowadzenie metody ukrywającej delegowanie (Hide Delegate)
        // Zamiast wywoływać car.GetEngine().GetCylinder().GetSize() na zewnątrz,
        // klasa Car bierze odpowiedzialność za dostarczenie tej informacji.
        public string GetCylinderSize()
        {
            Engine engine = new Engine();
            // Łańcuch wiadomości został zamknięty wewnątrz klasy, 
            // co jest zgodne z Prawem Demeter.
            return engine.GetCylinder().GetSize();
        }
    }
}