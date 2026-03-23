using ConsoleApp4_практика_Тундук.Models;
using ConsoleApp4_практика_Тундук.Services;

IUserService service = new UserService();
// Указываем путь: три точки помогут файлу появиться в главной папке проекта
string path = "../../../users.txt"; 

// 1. Сначала пробуем загрузить (если файла еще нет, он просто пропустит этот шаг)
service.LoadFromFile(path);

// 2. Добавляем персонажей
service.AddUser(new User { Name = "Adilet", Age = 19 });
service.AddUser(new Admin { Name = "SuperAdmin", Age = 25 });
service.AddUser(new Manager { Name = "Manager_Bishkek", Age = 22 });

// 3. Выводим всех в консоль
service.ShowAllUsers();

// 4. ВАЖНО: Сохраняем всё в файл перед выходом
service.SaveToFile(path);

// Чтобы консоль не закрылась сразу и ты увидел надпись "Данные сохранены"
Console.WriteLine("\nНажми Enter, чтобы выйти...");
Console.ReadLine();