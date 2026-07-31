using System.Text.Json;
using TestTask1.Model;

namespace TestTask1.Repositories; 

public interface IUserRepository
{

    List<User> LoadUsers();
    void SaveUsers(List<User> users);
}

public interface ITaskRepository
{
    List<WorkTask> LoadWorkTasks();
    void SaveWorkTasks(List<WorkTask> workTasks);
}

public class JsonRepository : IUserRepository, ITaskRepository 
{
    readonly string _userPath = "users.json"; 
    readonly string _workTaskPath = "worktasks.json";
    
    public List<User> LoadUsers() 
    {
        if (!File.Exists(_userPath))
        {          
            List<User> users = new List<User>();
            User user = new User
            {
                Id = 1,
                Login = "manager",
                Password = "password",
                Role = UserRole.Manager
            };
            users.Add(user);
            SaveUsers(users);
            return users;
        }    
        string json = File.ReadAllText(_userPath); 
        return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
    }

    public void SaveUsers(List<User> users) 
    {
        string json = JsonSerializer.Serialize(users);
        File.WriteAllText(_userPath, json);
    }

    public List<WorkTask> LoadWorkTasks() 
    {
        if (!File.Exists(_workTaskPath))
        {
            return new List<WorkTask>();
        }
        string json = File.ReadAllText(_workTaskPath); 
        return JsonSerializer.Deserialize<List<WorkTask>>(json) ?? new List<WorkTask>();
    }

    public void SaveWorkTasks(List<WorkTask>  workTasks) 
    {
        string json = JsonSerializer.Serialize(workTasks);
        File.WriteAllText(_workTaskPath, json);
    }
}

