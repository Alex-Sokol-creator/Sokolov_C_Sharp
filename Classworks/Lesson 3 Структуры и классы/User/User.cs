using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson_3_Структуры_и_классы.User
{
    internal class User
    {
        private const string planet = "Earth";

        private static int nextId = 1;

        private readonly int id;
        private string username;
        private string email;
        private readonly DateTime registrationDate;
        private DateTime birthDate;

        public User()
        {
            username = "";
            email = "";
            registrationDate = new System.DateTime();
            birthDate = new System.DateTime();
        }
        public User(string username, string email, DateTime registrationDate, DateTime birthDay)
        {
            this.id = nextId++;
            this.username = username;
            this.email = email;
            this.registrationDate = registrationDate;
            this.birthDate = birthDay;
        }

        public static string GetPlanet()
        {
            return planet;
        }

        public void PrintUserInfo()
        {
            // registrationDate = new DateTime(2003, 3, 12);
            Console.WriteLine($"{id}. {username}\n{email}\n{registrationDate}\n{birthDate}\nPlaner: {planet}");
        }
    }
}
