using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TodoList.DL;
using TodoList.Model.Model;
using System.Reflection;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoList.BL
{

    public class BaseBL : IBaseBL
    {
        protected readonly IBaseDL _dl;
        public BaseBL(IBaseDL dl)
        {
            _dl = dl;
        }
        public async Task<T> InsertOne<T>(T model) where T : IBaseModel
        {
            if(model is ICreatedInfor created) created.CreatedDate = DateTime.Now;
            if(model is IModifiedInfor modified) modified.ModifiedDate = DateTime.Now;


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

        using var conn = _dl.GetConnection("");
        var id = await _dl.ExecuteScallarCommandText<int>(sql, param, conn);
        model.SetPrimaryKey(id);

        return model;
            
        }
        
    }
}
