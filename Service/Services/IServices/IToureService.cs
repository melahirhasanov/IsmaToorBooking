using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Services.IServices
{
    public  interface IToureService
    {
        void Create(Tour tour);
        List<Tour> GetAll();
        Tour GetById(int id);
        void Update(int id, Tour tour);
        void Delete(int id);
    }
}
