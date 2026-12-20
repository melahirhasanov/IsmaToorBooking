using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }
        public User? GetByEmail(string email)
        {
            return _dbSet.FirstOrDefault(u => u.Email == email);
        }

        public bool EmailExists(string email)
        {
            return _dbSet.Any(u => u.Email == email);
        }
    }
}
