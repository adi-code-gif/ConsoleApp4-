using ConsoleApp4_практика_Тундук.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4_практика_Тундук.Services
{
    public class UserService :
        IUserService

    {
         
        private List<User> _users = new List<User>();

        public void AddUser(User user)
        {
            if (string.IsNullOrEmpty(user.Name))
            {
                Console.WriteLine("[Ошибка] Имя не может быть пустым!");
                return;
            }
            _users.Add(user);
            Console.WriteLine($"[Система] Пользователь {user.Name} добавлен.");
        }

        public void ShowAllUsers()
        {
            Console.WriteLine("\n--- ТЕКУЩИЙ СПИСОК ПОЛЬЗОВАТЕЛЕЙ ---");
            foreach (var user in _users)
            {
                user.GetInfo(); // Магия полиморфизма: каждый выведет своё
            }
        }
    }
}
    

