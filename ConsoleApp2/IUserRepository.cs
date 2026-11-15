using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    public interface IUserRepository
    {
        void SaveUser(User user);

        User GetUser();
    }
}
