using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using TestTask1.Model;
using TestTask1.Services;

namespace TestTask1.Menu
{
    public class ManagerMenu
    {
        public static void ShowManagerMenu(ITaskService taskService, IUserService userService, IAuthService authService)
        {
            bool exit = false;
            while (!exit)
            {
                Console.Write(
               "Что хотите сделать?\n" +
               "1 - Добавить задачу\n" +
               "2 - Назначить задачу сотруднику\n" +
               "3 - Зарегистрировать сотрудника\n" +
               "0 - Выйти из аккаунта\n" +
               "Введите номер действия: ");
                string i = Console.ReadLine();
                switch (i)
                {
                    case "1":
                        {
                            Console.WriteLine("===Создаём новую задачу===");
                            int projectId = Program.ReadInt("Введите ID проекта :");
                            Console.Write("Введите название задачи: ");
                            string name = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(name))
                            {
                                Console.WriteLine("Название не может быть пустым");
                                break;
                            }
                            Console.Write("Введите описание задачи: ");
                            string description = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(description))
                            {
                                Console.WriteLine("Описание не может быть пустым");
                                break;
                            }
                            WorkTask workTask = new WorkTask
                            {
                                ProjectId = projectId,
                                Name = name,
                                Description = description,
                                Status = StatusTask.ToDo,
                                EmployeeId = null,
                            };
                            if (taskService.CreateWorkTask(workTask)) { Console.WriteLine("Задача успешно создана"); }
                            else { Console.WriteLine("Не удалось создать задачу"); }
                            break;
                        }

                    case "2":
                        {
                            Console.WriteLine("===Назначаем задачу сотруднику===");
                            Console.WriteLine(" = Список задач = ");
                            Console.WriteLine("ID задачи | ID проекта | Название задачи");
                            Console.WriteLine();
                            foreach (WorkTask task in taskService.GetAllTasks())
                            {
                                Console.WriteLine($"{task.Id}  | {task.ProjectId}  | {task.Name}");
                            }
                            int taskId = Program.ReadInt("Введите ID задачи: ");
                            Console.WriteLine(" = Список сотрудников = ");
                            Console.WriteLine("ID сотрудника | Логин");
                            Console.WriteLine();
                            foreach (User employee in userService.GetEmployees())
                            {
                                Console.WriteLine($"{employee.Id}  | {employee.Login}");
                            }
                            int employeeId = Program.ReadInt("Введите ID сотрудника: ");
                            if (taskService.GiveWorkTask(taskId, employeeId))
                            {
                                Console.WriteLine("Задача назначена.");
                            }
                            else
                            {
                                Console.WriteLine("Не удалось назначить задачу");
                            }
                            break;
                        }

                    case "3":
                        {
                            Console.WriteLine("===Регистрируем нового пользователя===");
                            Console.Write("Введите логин пользователя: ");
                            string login = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(login))
                            {
                                Console.WriteLine("Логин не может быть пустым");
                                break;
                            }
                            Console.Write("Введите пароль пользователя: ");
                            string password = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(password))
                            {
                                Console.WriteLine("Пароль не может быть пустым");
                                break;
                            }
                            User user = new User
                            {
                                Login = login,
                                Password = password,
                                Role = UserRole.Employee,
                            };
                            if (userService.RegisterUser(user)) { Console.WriteLine("Пользователь успешно зарегистрирован"); }
                            else { Console.WriteLine("Не удалось зарегистрировать пользователя"); }
                            break;
                        }
                    case "0":
                        {
                            authService.Logout();
                            exit = true;
                            break;
                        }
                    default:
                        Console.WriteLine("Такого действия нет");
                        break;
                }
            }
        }
    }
}
