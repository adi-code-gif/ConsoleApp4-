using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ConsoleApp4_практика_Тундук.Models;
using Npgsql; 

namespace ConsoleApp4_практика_Тундук.Services
{
    public class UserService : IUserService
    {
        private List<User> _users = new List<User>();

        
        private string connString = "Host=localhost;Username=postgres;Password=1980;Database=postgres";

        public void AddUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name) || user.Age <= 0)
            {
                Console.WriteLine("[Ошибка] Некорректные данные пользователя.");
                return;
            }
            _users.Add(user);
            Console.WriteLine($"[Система] Пользователь {user.Name} добавлен в список.");
        }

        public void ShowAllUsers()
        {
            if (_users.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }
            foreach (var user in _users)
            {
                user.GetInfo();
            }
        }

        // --- ДЕНЬ 6-7: РАБОТА С POSTGRESQL ---

        public void InitializeDatabase()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    string sql = @"
                        CREATE TABLE IF NOT EXISTS Users (
                            Id SERIAL PRIMARY KEY,
                            Name TEXT NOT NULL,
                            Age INT NOT NULL,
                            Role TEXT
                        );";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                Console.WriteLine("[БД] Подключение успешно! Таблица Users готова.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка БД] Не удалось подключиться: {ex.Message}");
            }
        }

        public void SaveToDatabase()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    
                    using (var truncateCmd = new NpgsqlCommand("TRUNCATE TABLE Users", conn))
                    {
                        truncateCmd.ExecuteNonQuery();
                    }

                    foreach (var user in _users)
                    {
                        string sql = "INSERT INTO Users (Name, Age, Role) VALUES (@n, @a, @r)";
                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("n", user.Name);
                            cmd.Parameters.AddWithValue("a", user.Age);
                            cmd.Parameters.AddWithValue("r", user.GetType().Name);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                Console.WriteLine("[БД] Все данные успешно перенесены в PostgreSQL!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Ошибка БД] Ошибка сохранения: {ex.Message}");
            }
        }

        public void SaveToFile(string fileName) {  }
        public void LoadFromFile(string fileName) {  }
    }
}