using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using TestTask1.Model;
using TestTask1.Repositories;

namespace TestTask1.Services
{
    public interface IAuthService
    {
        User? Authenticate(string login, string password);
        User? CurrentUser { get;  }
        void Logout();
    }

    public class AuthService : IAuthService
    {
        private IUserRepository _userRepository;
        private User? _currentUser;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        
        public User? Authenticate(string login, string password)
        {
            List<User> users = _userRepository.LoadUsers();
            User? foundUser = users.Find(u => u.Login == login);
            if (foundUser == null)
            {
                return null;
            }
            if (password == foundUser.Password) // или "если не совпадает, то null". если совпадает, то просто дальше выполнение.
            {
                _currentUser = foundUser;
                return foundUser;
            }
            else
            {
                return null;
            }  
            
        }

        public void Logout()
        {
            _currentUser = null;
        }

        public User? CurrentUser
        {
            get { return _currentUser; } // можно просто public User? CurrentUser => _currentUser;
        }
    }
}
