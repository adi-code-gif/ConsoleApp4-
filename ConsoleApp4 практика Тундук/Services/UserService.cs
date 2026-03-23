using ConsoleApp4_практика_Тундук.Models;
using System;
using System.Collections.Generic;
using System.Text;
using ConsoleApp4_практика_Тундук.Models;
using System.IO; // ОБЯЗАТЕЛЬНО добавь это для работы с файлами

namespace ConsoleApp4_практика_Тундук.Services
{
    public class UserService : IUserService
    {
        private List<User> _users = new List<User>();

        public void AddUser(User user)
        {
            if (string.IsNullOrEmpty(user.Name)) return;
            _users.Add(user);
        }

        public void ShowAllUsers()
        {
            foreach (var user in _users) user.GetInfo();
        }

        // СОХРАНЕНИЕ
        public void SaveToFile(string fileName)
        {
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                foreach (var user in _users)
                {
                    // Записываем просто имя и возраст через запятую
                    writer.WriteLine($"{user.Name},{user.Age}");
                }
            }
            Console.WriteLine($"\n[Файл] Данные успешно сохранены в {fileName}");
        }

        // ЗАГРУЗКА
        public void LoadFromFile(string fileName)
        {
            if (!File.Exists(fileName)) return;

            _users.Clear(); // Очищаем текущий список перед загрузкой
            string[] lines = File.ReadAllLines(fileName);

            foreach (var line in lines)
            {
                string[] data = line.Split(',');
                if (data.Length == 2)
                {
                    _users.Add(new User { Name = data[0], Age = int.Parse(data[1]) });
                }
            }
            Console.WriteLine($"[Файл] Данные загружены из {fileName}. Найдено: {lines.Length}");
        }
    }
}


