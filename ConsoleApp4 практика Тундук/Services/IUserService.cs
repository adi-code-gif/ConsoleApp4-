using ConsoleApp4_практика_Тундук.Models;
using System;
using System.Collections.Generic;
using System.Text;


        namespace ConsoleApp4_практика_Тундук.Services
    {
        public interface IUserService
        {
            void AddUser(User user);
            void ShowAllUsers();
            void SaveToFile(string filename);
            // Новый метод
            void LoadFromFile(string filename);
            //Новый метод
        }
    }

