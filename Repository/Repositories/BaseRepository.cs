using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Repository.Data;
using Repository.Repositories.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories
{
    public class BaseRepository<T>:IBaseRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;
        public BaseRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        public void Create(T entity)=>_dbSet.Add(entity);
        public List<T> GetAll(params string[] includes)
        {
            IQueryable<T> query = _dbSet;
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return query.ToList();

        }
        public T? GetById(int id, params string[] includes)
        {
            IQueryable<T> query= _dbSet;
            foreach (var include in includes)
            {

                query = query.Include(include);
            }
            return query.FirstOrDefault(e => e.Id == id);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }


     

   

  
    }
}
