using System.Text.Json;// для чтения и записи джсона
using TestTask1.Model;//для доступа к папке модель, где лежат классы и перечисления

namespace TestTask1.Repositories; //использует пространство папки репозитория?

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

public class JsonRepository : IUserRepository, ITaskRepository //объявление класса
{
    readonly string _userPath = "users.json"; //собирает путь
    readonly string _workTaskPath = "worktasks.json";
    
    public List<User> LoadUsers() // метод загрузки (чтения) пользователей
    {
        if (!File.Exists(_userPath))
        {
            //вынести отдельно для задания начального значения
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
        string json = File.ReadAllText(_userPath); //читаем в строку весь текст из файла
        return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>(); // это подсмотрела, нужна помощь! напомни, что такое листы, я не могу сформулироватЬ, а значит, плохо знаю. сериализация - сохранение данных в файл (в плане, например, в играх, считывают текущее количество жизней персонажа, а если прервать сессию, то оно сохраняется, чтобы при следующем заходе не было чудесного хилла до фулл хп), десериализация - чтение из файла (снова как с играми, оно считывает значения, которые были сохранены перед выходом из игры, а не делает начальные)
    }

    public void SaveUsers(List<User> users) // метод сохранения пользователей
    {
        string json = JsonSerializer.Serialize(users);
        File.WriteAllText(_userPath, json);// запись в файл, сохранение. фактически идёт перезапись всего файла, правильно ведь?
    }

    public List<WorkTask> LoadWorkTasks() // метод загрузки (чтения) задач
    {
        if (!File.Exists(_workTaskPath))
        {
            return new List<WorkTask>();
        }
        string json = File.ReadAllText(_workTaskPath); //читаем в строку весь текст из файла
        return JsonSerializer.Deserialize<List<WorkTask>>(json) ?? new List<WorkTask>(); // сериализация - сохранение данных в файл , десериализация - чтение из файла
    }

    public void SaveWorkTasks(List<WorkTask>  workTasks) // метод сохранения задач
    {
        string json = JsonSerializer.Serialize(workTasks);//сюда надо загрузить данные? тут затуп
        File.WriteAllText(_workTaskPath, json);// запись в файл, сохранение. фактически идёт перезапись всего файла, правильно ведь?
    }
}

