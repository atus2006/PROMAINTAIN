using System.Collections.Generic;
using ProMaintain.Models;

namespace ProMaintain.Business
{
    public interface IUserService
    {
        User ValidateUser(string email, string password);
        User GetByEmail(string email);
        IEnumerable<User> GetUsers();
        IEnumerable<User> GetTechnicians();
        void Save(User user);
    }
}
