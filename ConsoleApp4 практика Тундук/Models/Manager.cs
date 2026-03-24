using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4_практика_Тундук.Models
{
    
    
        
        public class Manager : User
        {
           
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







