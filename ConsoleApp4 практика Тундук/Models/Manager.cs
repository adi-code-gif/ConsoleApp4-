using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4_практика_Тундук.Models
{
    
    
        // 1. Убедись, что над этой строкой НЕТ другого "public class Manager"
        public class Manager : User
        {
            // 2. Явно указываем, что это конструктор класса
            public Manager() : base()
            {
                Role = "Manager";
            }

            public override void GetInfo()
            {
                Console.WriteLine($"[МЕНЕДЖЕР] Имя: {Name}, Возраст: {Age}, Роль: {Role}");
            }
        }
    }







