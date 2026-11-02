using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TodoList.Model.Model;

namespace TodoList.BL
{
    public interface IBaseBL
    {
        Task<T> InsertOne<T>(T model) where T : IBaseModel;
    }
}