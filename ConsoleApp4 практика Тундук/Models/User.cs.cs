using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4_практика_Тундук.Models
{
     public class User
    {
       
        private string _name = string.Empty;
        private int _age;

        public string Name
        {
            get => _name;
            set
            {
                
                    if(!
string.IsNullOrWhiteSpace(value))
                    _name = value;
            }
        }
        public int Age
        {
            get => _age;
            set
            {
                
                    if (value > 0 && value
                    <120)
                    _age = value;
            }
        }
        public string Role { get;
            protected set; } = "User"; 


            public virtual void GetInfo()
        {
            Console.WriteLine($"[Пользователь] Имя:{Name}, Возраст :{Age},Роль:{Role}");
        }
    }
}
