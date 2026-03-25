using System;
using System.Collections.Generic;
using System.Linq;
using Npgsql;
using ConsoleApp4_практика_Тундук.Models;

namespace ConsoleApp4_практика_Тундук.Services
{
    public class UserService : IUserService
    {
        private List<User> _users = new List<User>();
        private string connString = "Host=localhost;Username=postgres;Password=1980;Database=postgres";

        public void AddUser(User user)
        {
            _users.Add(user);
        }

        public void ShowAllUsers()
        {
            foreach (var user in _users)
            {
                Console.WriteLine($"Имя: {user.Name}, Возраст: {user.Age}");
            }
        }

        // --- НОВЫЕ МЕТОДЫ, КОТОРЫХ НЕ ХВАТАЛО ---

        public void LoadFromDatabase()
        {
            _users.Clear();
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    using (var cmd = new NpgsqlCommand("SELECT Name, Age FROM Users", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            _users.Add(new User { Name = reader.GetString(0), Age = reader.GetInt32(1) });
                        }
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }

        public List<User> GetAllUsers()
        {
            return _users;
        }

        public void InitializeDatabase()
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = "CREATE TABLE IF NOT EXISTS Users (Name TEXT, Age INT)";
                using (var cmd = new NpgsqlCommand(sql, conn)) { cmd.ExecuteNonQuery(); }
            }
        }

        public void SaveToDatabase()
        {
            // Здесь можно оставить пустым или дописать INSERT
        }

        public void DeleteUserFromDb(string name)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("DELETE FROM Users WHERE Name = @n", conn))
                {
                    cmd.Parameters.AddWithValue("n", name);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}