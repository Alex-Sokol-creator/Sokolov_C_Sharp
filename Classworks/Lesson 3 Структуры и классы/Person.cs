using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson_3_Структуры_и_классы
{
    internal class Person
    {
        private string name;
        private int age;

        public string Name 
        { 
            get { return name; }
            set { name = value; }
        }
        public int Age 
        { 
            get { return age; }
            set
            {
                if (age < 0) return;
                age = value;
            }
        }

        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
        }
    }
}
