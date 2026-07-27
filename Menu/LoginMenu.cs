using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestTask1.Model;
using TestTask1.Services;

namespace TestTask1.Menu
{
    public class LoginMenu
    {
        public static User? Login(IAuthService authService)
        {
            Console.Write("Логин: ");
            string? login = Console.ReadLine(); //ввод логина
            Console.Write("Пароль: ");
            string? password = Console.ReadLine(); //ввод пароля

            User? currentUser = authService.Authenticate(login, password);

            if (currentUser == null)
            {
                Console.WriteLine("Неуспешная попытка входа. Попробуйте ещё раз");
            }
            else
            {
                Console.WriteLine("Добро пожаловать, " + currentUser.Login);
            }
            return currentUser;
        }

    }
}
