using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class UserRepositroy : IUserRepository
    {
        public User GetUser()
        {
            User user = new User();
            user.Id = 1;
            user.Name = "John";
            user.Role = "User";
            user.IsActive = true;
            user.Password = SecurityUtility.HashPassword("Userpassword");
            return user;
        }

        public void SaveUser(User user)
        {
            Console.WriteLine("Save user to DB");
        }


    }
}
