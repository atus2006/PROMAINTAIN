using System;
using System.Collections.Generic;
using System.Linq;
using ProMaintain.Data;
using ProMaintain.Models;

namespace ProMaintain.Business
{
    public class UserService : IUserService
    {
        private readonly ProMaintainDbContext _dbContext;

        public UserService(ProMaintainDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public User ValidateUser(string email, string password)
        {
            return _dbContext.Users.FirstOrDefault(user =>
                user.Email == email &&
                user.Password == password);
        }

        public User GetByEmail(string email)
        {
            return _dbContext.Users.FirstOrDefault(user => user.Email == email);
        }

        public IEnumerable<User> GetUsers()
        {
            return _dbContext.Users.OrderBy(user => user.Name).ToList();
        }

        public IEnumerable<User> GetTechnicians()
        {
            return _dbContext.Users
                .OrderBy(user => user.Name)
                .ToList()
                .Where(user => user.Role == UserRole.Technician);
        }

        public void Save(User user)
        {
            user.Id = NextUserId();
            user.CreatedAt = DateTime.Now;
            _dbContext.Users.Add(user);
            _dbContext.SaveChanges();
        }

        private int NextUserId()
        {
            return (_dbContext.Users.Select(user => (int?)user.Id).Max() ?? 0) + 1;
        }
    }
}
