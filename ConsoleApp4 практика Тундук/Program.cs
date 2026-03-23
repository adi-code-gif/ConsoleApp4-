using ConsoleApp4_практика_Тундук.Models;
using ConsoleApp4_практика_Тундук.Services;

IUserService service = new UserService();

// Добавляем разных персонажей
service.AddUser(new User { Name = "Adilet", Age = 19 });
service.AddUser(new Admin { Name = "SuperAdmin", Age = 25 });
service.AddUser(new Manager { Name = "Manager_Bishkek", Age = 22 });

// Проверка валидации (День 4)
service.AddUser(new User { Name = "", Age = 0 });

// Вывод всех
service.ShowAllUsers();
