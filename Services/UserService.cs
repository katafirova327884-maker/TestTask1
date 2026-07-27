using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using TestTask1.Repositories;
using TestTask1.Model;
using System.ComponentModel;

namespace TestTask1.Services
{

    public interface IUserService
    {
        bool RegisterUser(User user);
        List<User> GetEmployees();
    }
    public class UserService : IUserService
    {
        private IUserRepository _userRepository;
        private IAuthService _authService;

        public UserService(IUserRepository userRepository, IAuthService authService)
        {
            _userRepository = userRepository;
            _authService = authService;
        }

        public bool RegisterUser(User user)
        {
            if (_authService.CurrentUser == null)
            {
                return false;
            }
            if (_authService.CurrentUser.Role != UserRole.Manager)
            {
                return false;
            }
            List<User> users = _userRepository.LoadUsers();
            if (users.Exists(u => u.Login == user.Login))
            {
                return false;
            }
            user.Id = users.Max(u => u.Id) + 1;
            users.Add(user);
            _userRepository.SaveUsers(users);
            return true;
        }

        public List<User> GetEmployees()
        {
            List<User> users = _userRepository.LoadUsers();
            List<User> employee = users.FindAll(u => u.Role == UserRole.Employee);
            return employee;
        }
    }
}
