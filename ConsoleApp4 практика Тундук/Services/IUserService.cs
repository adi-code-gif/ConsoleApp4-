using ConsoleApp4_практика_Тундук.Models;
using System.Collections.Generic;

namespace ConsoleApp4_практика_Тундук.Services
{
    public interface IUserService
    {
        void AddUser(User user);
        void ShowAllUsers();

      
        void LoadFromDatabase();
        List<User> GetAllUsers();

        void InitializeDatabase();
        void SaveToDatabase();
        void DeleteUserFromDb(string name);
    }
}