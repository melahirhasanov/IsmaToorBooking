using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories.IRepositories
{
    public interface IUserRepository : IBaseRepository<User>
    {
        User? GetByEmail(string email);
        bool EmailExists(string email);
    }
}
