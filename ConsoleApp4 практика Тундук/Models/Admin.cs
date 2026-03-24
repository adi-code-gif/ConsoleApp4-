using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4_практика_Тундук.Models
{
   
    
       
        public class Admin : User
        {
            public Admin()
            {
                Role = "Admin";
            }

           
            public override void GetInfo()
            {
                Console.WriteLine($"[АДМИНИСТРАТОР] Имя: {Name}, Возраст: {Age}, Доступ: Полный");
            }
        }
    
}

