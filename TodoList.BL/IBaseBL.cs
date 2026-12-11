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
        Task<IEnumerable<T>> GetAll<T>() where T : IBaseModel, new();

        Task<T?> GetById<T>(int id) where T : IBaseModel, new();
        Task<bool> DeleteById<T>(int id) where T : IBaseModel, new();
        Task<bool> UpdateById<T>(int id, T model) where T : IBaseModel, new();
        Task<IEnumerable<Todo>> GetTodosByGroup(int groupId);
        Task<IEnumerable<Group>> GetGroupsByUser(int userId);
        Task<IEnumerable<User>> GetUsersByGroup(int groupId);
        Task<User?> Register(User user);
        Task<User?> Login(string userName, string password);
    }
}