using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4_практика_Тундук.Models
{
   
    
        // Наследование: Admin получает всё, что есть у User
        public class Admin : User
        {
            public Admin()
            {
                Role = "Admin";
            }

            // Полиморфизм: переопределяем метод GetInfo под админа
            public override void GetInfo()
            {
                Console.WriteLine($"[АДМИНИСТРАТОР] Имя: {Name}, Возраст: {Age}, Доступ: Полный");
            }
        }
    
}

