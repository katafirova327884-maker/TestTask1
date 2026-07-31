using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestTask1.Model;
using TestTask1.Services;

namespace TestTask1.Menu
{
    public class EmployeeMenu
    {
        public static void ShowEmployeeMenu(ITaskService taskService, IUserService userService, IAuthService authService)
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine(
               "Что хотите сделать?\n" +
               "1 - Посмотреть свои задачи\n" +
               "2 - Изменить статус задачи\n" +
               "0 - Выйти из аккаунта");
                Console.Write("Введите номер действия: ");
                string i = Console.ReadLine();
                switch (i)
                {
                    case "1":
                        {
                            Console.WriteLine("===Список задач===");
                            List<WorkTask> myTask = taskService.GetMyWorkTasks();
                            Console.WriteLine("ID задачи | ID проекта | Название | Описание | Статус");
                            Console.WriteLine();
                            foreach (WorkTask task in myTask)
                            {
                                Console.WriteLine($"{task.Id} | {task.ProjectId}  | {task.Name}  | {task.Description}  | {task.Status}");

                            }
                            break;
                        }

                    case "2":
                        {
                            Console.WriteLine("===Изменяем статус задачи===");
                            Console.WriteLine(" = Список задач = ");
                            Console.WriteLine("ID задачи | ID проекта | Название задачи | Статус");
                            Console.WriteLine();
                            foreach (WorkTask task in taskService.GetMyWorkTasks())
                            {
                                Console.WriteLine($"{task.Id} | {task.ProjectId}  | {task.Name}  | {task.Status}");
                            }
                            int taskId = Program.ReadInt("Введите ID задачи: ");
                            Console.WriteLine("Статусы");
                            Console.WriteLine("0 - To do");
                            Console.WriteLine("1 - In progress");
                            Console.WriteLine("2 - Done");
                            int newStatus = Program.ReadInt("Какой статус поставить? ");
                            if (newStatus == 0 || newStatus == 1 || newStatus == 2)
                            {
                                if (taskService.ChangeTaskStatus(taskId, (StatusTask)newStatus))
                                {
                                    Console.WriteLine("Статус успешно изменён");
                                }
                                else { Console.WriteLine("Не удалось изменить статус"); }              
                            }
                            else { Console.WriteLine("Такого статуса не существует");  }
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
