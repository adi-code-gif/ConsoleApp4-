using ConsoleApp4_практика_Тундук.Models;

namespace ConsoleApp4_практика_Тундук.Services
{
    public interface IUserService
    {
        void AddUser(User user);
        void ShowAllUsers();

       
        void InitializeDatabase();
        void SaveToDatabase();

        void SaveToFile(string fileName);
        void LoadFromFile(string fileName);
    }
}