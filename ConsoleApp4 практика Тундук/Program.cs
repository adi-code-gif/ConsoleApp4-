using ConsoleApp4_практика_Тундук.Models;
using ConsoleApp4_практика_Тундук.Services;

IUserService service = new UserService();


service.InitializeDatabase();


service.AddUser(new User { Name = "Adilet", Age = 19 });
service.AddUser(new Admin { Name = "SuperAdmin", Age = 25 });
service.AddUser(new Manager { Name = "Manager_Bishkek", Age = 22 });


service.SaveToDatabase();

Console.WriteLine("\nВсе этапы пройдены. Нажми Enter, чтобы выйти...");
Console.ReadLine();