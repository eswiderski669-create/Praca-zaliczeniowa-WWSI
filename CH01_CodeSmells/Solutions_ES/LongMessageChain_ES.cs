using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RefactoringToDesignPatterns.CH01_CodeSmells.Solutions_ES
{
    public class Classroom
    {
        public Teacher GetTeacher()
        {
            return new Teacher();
        }
    }

    public class Teacher
    {
        public string GetName()
        {
            return "John Smith";
        }
    }

    public class School
    {
        public string GetTeacherName()
        {
            Classroom classroom = new Classroom();
            // Refaktoryzacja: School ukrywa szczegóły Classroom (zasada Law of Demeter)
            return classroom.GetTeacher().GetName();
        }
    }

    // Twoje wywołanie musi być wewnątrz metody, aby program wiedział, od czego zacząć
    public class Program
    {
        public static void Main()
        {
            // Przykład wywołania
            School school = new School();
            string teacherName = school.GetTeacherName();

            // Dodaję Console.WriteLine, żebyś widział wynik w konsoli
            Console.WriteLine("Nauczyciel: " + teacherName);
        }
    }
}