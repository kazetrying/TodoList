using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace TodoList.DL
{
    public interface IBaseDL
    {
        IDbConnection GetConnection(string connectionString);   
        Task<T> ExecuteScallarCommandText<T>(string commandText, IDictionary<string, object> param, IDbConnection? connection = null, IDbTransaction? transaction = null);
        Task<IEnumerable<T>> QueryAsync<T>(string commandText, IDictionary<string, object>? param = null, IDbConnection? connection = null);
        Task<int> ExecuteAsync(string commandText, IDictionary<string, object>? param = null, IDbConnection? connection = null);
        
}
}