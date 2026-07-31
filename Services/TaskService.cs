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
            if (_authService.CurrentUser == null) 
            {
                return false;
            }
            if (_authService.CurrentUser.Role != UserRole.Manager) 
            {
                return false;
            }
            
            if (task.EmployeeId != null) 
            {
                List<User> users = _userRepository.LoadUsers();
                if (!users.Exists(u => u.Id == task.EmployeeId)) 
                {
                    return false;
                }
            }
            List<WorkTask> tasks = _taskRepository.LoadWorkTasks();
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
            if(_authService.CurrentUser == null) 
            {
                return false;
            }
            if (_authService.CurrentUser.Role != UserRole.Manager) 
            {
                return false;
            }
            List<WorkTask> tasks = _taskRepository.LoadWorkTasks(); 
            WorkTask? task = tasks.Find(t => t.Id == taskId); 
            if (task == null) { return false; } 
            List<User> users = _userRepository.LoadUsers();
            User? employee = users.Find(u => u.Id == employeeId);
            if (employee == null || employee.Role != UserRole.Employee)
            {
                return false;
            }
            if (task.EmployeeId == employeeId) { return true; } 
            task.EmployeeId = employeeId; 
            task.Status = StatusTask.ToDo;
            _taskRepository.SaveWorkTasks(tasks);
            return true;
        }
        public List<WorkTask> GetMyWorkTasks() 
        {
            if (_authService.CurrentUser == null) 
            {
                return new List<WorkTask>();
            }
            List<WorkTask> tasks = _taskRepository.LoadWorkTasks(); 
            List<WorkTask> currentTasks = tasks.FindAll(t => t.EmployeeId == _authService.CurrentUser.Id);
            return currentTasks; 
        }
        public bool ChangeTaskStatus(int taskId, StatusTask status) 
        {
            if (_authService.CurrentUser == null) 
            {
                return false;
            }
            if (_authService.CurrentUser.Role != UserRole.Employee) 
            {
                return false;
            }
            List<WorkTask> tasks = _taskRepository.LoadWorkTasks(); 
            WorkTask? task = tasks.Find(t => t.Id == taskId && t.EmployeeId == _authService.CurrentUser.Id); 
            if (task == null) { return false; } 
            if (task.Status == status) { return true; } 
            task.Status = status; 
            _taskRepository.SaveWorkTasks(tasks); 
            return true; 
        }

        public List<WorkTask> GetAllTasks()
        {
            return _taskRepository.LoadWorkTasks();
        }
    }
}
