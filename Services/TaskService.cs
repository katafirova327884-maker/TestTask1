using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using TestTask1.Model;
using TestTask1.Repositories;

namespace TestTask1.Services
{
    public interface ITaskService
    {
        bool CreateWorkTask(WorkTask task);
        bool GiveWorkTask(int taskId,int EmployeeId);
        List<WorkTask> GetMyWorkTasks();
        bool ChangeTaskStatus(int taskId, StatusTask status);
        List<WorkTask> GetAllTasks();
    }
    public class TaskService: ITaskService
    {
        private IUserRepository _userRepository;
        private ITaskRepository _taskRepository;
        private IAuthService _authService;

        public TaskService(IUserRepository userRepository, ITaskRepository taskRepository, IAuthService authService)
        {
            _userRepository = userRepository;
            _taskRepository = taskRepository;
            _authService = authService;
        }

        public bool CreateWorkTask(WorkTask task)
        {
            if (_authService.CurrentUser == null) //вошёл?
            {
                return false;
            }
            if (_authService.CurrentUser.Role != UserRole.Manager) //менеджер?
            {
                return false;
            }
            
            if (task.EmployeeId != null) //если сразу задан айди сотрудника, проверяем, есть ли такой сотрудник
            {
                List<User> users = _userRepository.LoadUsers();
                if (!users.Exists(u => u.Id == task.EmployeeId)) //сотрудника нет - увы
                {
                    return false;
                }
            }
            List<WorkTask> tasks = _taskRepository.LoadWorkTasks();
            //внести id задачи!
            if (tasks.Count() == 0)
            {
                task.Id = 1;
            }
            else
            {
                task.Id = tasks.Max(t => t.Id) + 1;
            }
            
            tasks.Add(task);
            _taskRepository.SaveWorkTasks(tasks);
            return true;
        }
        public bool GiveWorkTask(int taskId, int employeeId) 
        {
            if(_authService.CurrentUser == null) //вошёл?
            {
                return false;
            }
            if (_authService.CurrentUser.Role != UserRole.Manager) //менеджер?
            {
                return false;
            }
            List<WorkTask> tasks = _taskRepository.LoadWorkTasks(); //загружаем задачи
            WorkTask? task = tasks.Find(t => t.Id == taskId); // поиск задачи
            if (task == null) { return false; } // задача есть? 
            List<User> users = _userRepository.LoadUsers();//загружаем пользователей
            User? employee = users.Find(u => u.Id == employeeId);// поиск пользователя
            if (employee == null || employee.Role != UserRole.Employee)//пользователя нет или это не сотрудник
            {
                return false;
            }
            if (task.EmployeeId == employeeId) { return true; } // сотрудник уже назначен
            task.EmployeeId = employeeId; //назначение сотрудника
            task.Status = StatusTask.ToDo;//обновление статуса
            _taskRepository.SaveWorkTasks(tasks);// обновляем список
            return true;
        }
        public List<WorkTask> GetMyWorkTasks() 
        {
            if (_authService.CurrentUser == null) //вошёл?
            {
                return new List<WorkTask>();
            }
            List<WorkTask> tasks = _taskRepository.LoadWorkTasks(); //загружаем
            List<WorkTask> currentTasks = tasks.FindAll(t => t.EmployeeId == _authService.CurrentUser.Id);
            return currentTasks; 
        }
        public bool ChangeTaskStatus(int taskId, StatusTask status) 
        {
            if (_authService.CurrentUser == null) //вошёл?
            {
                return false;
            }
            if (_authService.CurrentUser.Role != UserRole.Employee) //не сотрудник?
            {
                return false;
            }
            List<WorkTask> tasks = _taskRepository.LoadWorkTasks(); //загружаем задачи
            WorkTask? task = tasks.Find(t => t.Id == taskId && t.EmployeeId == _authService.CurrentUser.Id); // поиск задачи по айди и текущему пользователю
            if (task == null) { return false; } // увы такой задачи нет
            if (task.Status == status) { return true; } //это и так его статус
            task.Status = status; //смена статуса
            _taskRepository.SaveWorkTasks(tasks); //сохраняем
            return true; 
        }

        public List<WorkTask> GetAllTasks()
        {
            return _taskRepository.LoadWorkTasks();
        }
    }
}
