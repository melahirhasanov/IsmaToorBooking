using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories.IRepositories
{
    public  interface IBaseRepository<T> where  T : BaseEntity
    {
        void Create(T entity);
        List<T> GetAll(params string[] includes);
        T? GetById(int id, params string[] includes);
        void Update(T entity);
        void Delete(T entity);


    }
}
