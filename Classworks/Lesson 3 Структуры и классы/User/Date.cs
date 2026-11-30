using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson_3_Структуры_и_классы.User
{
    internal struct Date
    {
        public int day;
        public int month;
        public int year;

        public Date()
        {
            day = 1;
            month = 1;
            year = 1990;
        }

        public Date(int day, int month, int year)
        {
            this.day = day;
            this.month = month;
            this.year = year;
        }

        public void PrintDate()
        {
            Console.WriteLine($"{day}.{month}.{year}");
        }

    }
}
