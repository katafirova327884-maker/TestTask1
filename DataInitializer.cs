using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestTask1.Model;
using TestTask1.Repositories;

namespace TestTask1
{
    public static class DataInitializer
    {
        public static void Initialize(IUserRepository userRepository)
        {
            List<User> users = userRepository.LoadUsers();
            if (users.Count == 0)
            {
                User manager = new User
                {
                    Id = 1,
                    Login = "manager",
                    Password = "password",
                    Role = UserRole.Manager,
                };

                users.Add(manager);
                userRepository.SaveUsers(users);
            }
        }
    }
}
