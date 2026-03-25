using Microsoft.AspNetCore.Mvc;
using ConsoleApp4_практика_Тундук.Models;
using ConsoleApp4_практика_Тундук.Services;

namespace UserWebApi2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        public UsersController()
        {
            _service = new UserService();
            _service.InitializeDatabase(); // Проверит таблицу в Postgres
        }

        // Этот метод сработает при запуске в браузере
        [HttpGet]
        public IActionResult Get()
        {
            _service.LoadFromDatabase(); // Качаем юзеров из базы
            var users = _service.GetAllUsers();
            return Ok(users); // Выводим их как JSON
        }
    }
}