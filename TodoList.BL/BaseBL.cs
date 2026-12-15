using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TodoList.DL;
using TodoList.Model.Model;
using System.Reflection;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace TodoList.BL
{

    public class BaseBL : IBaseBL
    {
        protected readonly IBaseDL _dl;
        public BaseBL(IBaseDL dl)
        {
            _dl = dl;
        }

        public async Task<IEnumerable<T>> GetAll<T>() where T : IBaseModel, new()
        {
            var sql = $"SELECT * FROM {new T().GetTableName()}";
            using var conn = _dl.GetConnection("");
            return await _dl.QueryAsync<T>(sql, null, conn);
        }

        public async Task<T> InsertOne<T>(T model, IDbConnection? connection = null, IDbTransaction? transaction = null) where T : IBaseModel
        {
            if (model is ICreatedInfor created) created.CreatedDate = DateTime.Now;
            if (model is IModifiedInfor modified) modified.ModifiedDate = DateTime.Now;

            var columns = new List<string>();
            var param = new Dictionary<string, object>();

            foreach (var prop in model.GetType().GetProperties())
            {
                if (prop.GetCustomAttribute<ColumnAttribute>() == null) continue;
                columns.Add(prop.Name);
                param.Add(prop.Name, prop.GetValue(model) ?? DBNull.Value);
            }

            var cols = string.Join(", ", columns.Select(c => $"`{c}`"));
            var pars = string.Join(", ", columns.Select(c => $"@{c}"));
            var sql = $"INSERT INTO {model.GetTableName()} ({cols}) VALUES ({pars}); SELECT LAST_INSERT_ID();";

            var conn = connection ?? _dl.GetConnection("");
            try
            {
                var id = await _dl.ExecuteScallarCommandText<int>(sql, param, conn, transaction);
                model.SetPrimaryKey(id);
            }
            finally
            {
                if (connection == null) conn.Dispose();   // chỉ đóng kết nối do chính hàm này tạo
            }

            return model;
        }
        public async Task<T?> GetById<T>(int id) where T : IBaseModel, new()
        {
    
            var keyProp = typeof(T).GetProperties()
            .FirstOrDefault(p => p.GetCustomAttribute<KeyAttribute>() != null)
            ?? throw new InvalidOperationException("Model chưa có thuộc tính [Key]");

    
            var sql = $"SELECT * FROM {new T().GetTableName()} WHERE `{keyProp.Name}` = @Id";
            var param = new Dictionary<string, object> { { "Id", id } };

            using var conn = _dl.GetConnection("");
            var list = await _dl.QueryAsync<T>(sql, param, conn);
            return list.FirstOrDefault();
        }
        public async Task<bool> DeleteById<T>(int id) where T : IBaseModel, new()
        {
            var keyProp = typeof(T).GetProperties()
                .FirstOrDefault(p => p.GetCustomAttribute<KeyAttribute>() != null)
                ?? throw new InvalidOperationException("Model chưa có thuộc tính [Key]");

            var sql = $"DELETE FROM {new T().GetTableName()} WHERE `{keyProp.Name}` = @Id";
            var param = new Dictionary<string, object> { { "Id", id } };

            using var conn = _dl.GetConnection("");
            var rows = await _dl.ExecuteAsync(sql, param, conn);
            return rows > 0;   
        }
        public async Task<bool> UpdateById<T>(int id, T model) where T : IBaseModel, new()
        {
            if (model is IModifiedInfor modified) modified.ModifiedDate = DateTime.Now;

            var keyProp = typeof(T).GetProperties()
                .FirstOrDefault(p => p.GetCustomAttribute<KeyAttribute>() != null)
                ?? throw new InvalidOperationException("Model chưa có thuộc tính [Key]");

            var skip = new[] { "CreatedDate", "CreatedBy" };   // không cho sửa
            var sets = new List<string>();
            var param = new Dictionary<string, object>();

            foreach (var prop in typeof(T).GetProperties())
            {
                if (prop.GetCustomAttribute<ColumnAttribute>() == null) continue;
                if (skip.Contains(prop.Name)) continue;

                sets.Add($"`{prop.Name}` = @{prop.Name}");
                param.Add(prop.Name, prop.GetValue(model) ?? DBNull.Value);
            }

            param.Add("KeyId", id);

            var sql = $"UPDATE {model.GetTableName()} SET {string.Join(", ", sets)} WHERE `{keyProp.Name}` = @KeyId";

            using var conn = _dl.GetConnection("");
            var rows = await _dl.ExecuteAsync(sql, param, conn);
            return rows > 0;
        }
        public async Task<IEnumerable<Todo>> GetTodosByGroup(int groupId)
        {
            var sql = "SELECT * FROM todo WHERE GroupId = @GroupId";
            var param = new Dictionary<string, object> { { "GroupId", groupId } };

            using var conn = _dl.GetConnection("");
            return await _dl.QueryAsync<Todo>(sql, param, conn);
        }
        public async Task<IEnumerable<Group>> GetGroupsByUser(int userId)
        {
            var sql = @"SELECT g.*
                        FROM `group` g
                        JOIN user_group ug ON ug.GroupId = g.GroupId
                        WHERE ug.UserId = @UserId";
            var param = new Dictionary<string, object> { { "UserId", userId } };

            using var conn = _dl.GetConnection("");
            return await _dl.QueryAsync<Group>(sql, param, conn);
        }
        public async Task<IEnumerable<User>> GetUsersByGroup(int groupId)
        {
            var sql = @"SELECT u.*
                        FROM `user` u
                        JOIN user_group ug ON ug.UserId = u.UserId
                        WHERE ug.GroupId = @GroupId";
            var param = new Dictionary<string, object> { { "GroupId", groupId } };

            using var conn = _dl.GetConnection("");
            return await _dl.QueryAsync<User>(sql, param, conn);
        }
        public async Task<User?> Register(User user)
        {

            user.CreatedBy = user.UserName;
    // 1. Kiểm tra trùng userName
            var sql = "SELECT * FROM `user` WHERE UserName = @UserName";
            var param = new Dictionary<string, object> { { "UserName", user.UserName } };

            using var conn = _dl.GetConnection("");
            var existing = (await _dl.QueryAsync<User>(sql, param, conn)).FirstOrDefault();
            if (existing != null) return null;   // đã tồn tại

    // 2. Mã hóa mật khẩu
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

    // 3. Lưu
            return await InsertOne(user);
        }
        public async Task<User?> Login(string userName, string password)
        {
            var sql = "SELECT * FROM `user` WHERE UserName = @UserName";
            var param = new Dictionary<string, object> { { "UserName", userName } };

            using var conn = _dl.GetConnection("");
            var user = (await _dl.QueryAsync<User>(sql, param, conn)).FirstOrDefault();

            if (user == null) return null;                                   // không có user
            if (!BCrypt.Net.BCrypt.Verify(password, user.Password)) return null;   // sai mật khẩu

            return user;
        }
        public async Task<Group> CreateGroupWithOwner(Group group, int userId, string userName)
        {
            group.CreatedBy = userName;   // lấy từ token, không tin client gửi

            using var conn = _dl.GetConnection("");
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                await InsertOne(group, conn, tran);   // 1. tạo group, có group.GroupId

                var userGroup = new User_Group
            {
                UserId = userId,
                GroupId = group.GroupId,
                CreatedBy = userName
            };
            await InsertOne(userGroup, conn, tran);   // 2. thêm người tạo vào group

            tran.Commit();   // cả hai cùng thành công
            return group;
            }
            catch
            {
                tran.Rollback();   // có lỗi thì hủy cả hai
                throw;
            }
        }
    }
}
