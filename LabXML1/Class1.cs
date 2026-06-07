using System;
using System.ComponentModel;

namespace LabXML
{
    public class Employee
    {
        // Властивості (get - открытый, set - приватный, только для чтения извне)
        [Category("Основна інформація")]
        public string Name { get; private set; }

        [Category("Основна інформація")]
        public int Age { get; private set; }

        [Category("Професія")]
        public bool Programmer { get; private set; }

        // Конструктор
        public Employee(string name, int age, bool programmer)
        {
            Name = name;
            Age = age;
            Programmer = programmer;
        }

        // Переопределение ToString(), чтобы ListBox показывал только Имя
        public override string ToString()
        {
            return Name;
        }
    }
}