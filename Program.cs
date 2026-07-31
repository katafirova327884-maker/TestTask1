using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestTask1;
using TestTask1.Model;
using TestTask1.Repositories;
using TestTask1.Services;
using TestTask1.Menu;

public class Program
{
    static void Main()
    {  
        JsonRepository repository = new JsonRepository();
        DataInitializer.Initialize(repository);
        IAuthService authService = new AuthService(repository);
        IUserService userService = new UserService(repository, authService);
        ITaskService taskService = new TaskService(repository, repository, authService);
        while (true) 
        {
            Console.WriteLine("=== Главное меню ===");
            Console.WriteLine("1 - Войти");
            Console.WriteLine("0 - Завершить программу");
            Console.Write("Ваш выбор: ");
            string? choise = Console.ReadLine(); 
            switch(choise)
            {
                case "0":
                    {
                        return;
                    }
                case "1":
                    {
                        break;
                    }
                default:
                    Console.WriteLine("Такого действия нет");
                    continue;
            }

            User? currentUser = LoginMenu.Login(authService);

            if (currentUser == null)
            {
                continue;
            }

            if (currentUser.Role == UserRole.Manager)
            {
                ManagerMenu.ShowManagerMenu(taskService, userService, authService);
            }

            if (currentUser.Role == UserRole.Employee)
            {
                EmployeeMenu.ShowEmployeeMenu(taskService, userService, authService);
            }
        }
    }

    

    public static int ReadInt(string message)
    {
        while(true)
        { 
            Console.WriteLine(message); 
            if (int.TryParse(Console.ReadLine(), out int value))
            {
                return value;
            }
            Console.WriteLine("Ошибка. Введите целое число");
        }
    }
}
