using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using MySqlConnector;

namespace TodoList.DL;

public class BaseDL : IBaseDL
{
    public IDbConnection GetConnection(string connectionString)
    {
        var connStr = string.IsNullOrEmpty(connectionString)
            ? DatabaseConstant.ConnectionString
            : connectionString;
        return new MySqlConnection(connStr);
    }
    
    

    public async Task<T> ExecuteScallarCommandText<T>(string commandText, IDictionary<string, object> param, IDbConnection? connection = null, IDbTransaction? transaction = null)
    {
       var conn = transaction?.Connection ?? connection
                   ?? throw new ArgumentNullException(nameof(connection));

        if (conn.State != ConnectionState.Open) conn.Open();

        return await conn.ExecuteScalarAsync<T>(commandText, param, transaction);
    }
    public async Task<IEnumerable<T>> QueryAsync<T>(string commandText, IDictionary<string, object>? param = null, IDbConnection? connection = null)
    {
        var conn = connection ?? throw new ArgumentNullException(nameof(connection));
        if (conn.State != ConnectionState.Open) conn.Open();
        return await conn.QueryAsync<T>(commandText, param);
    }
    public async Task<int> ExecuteAsync(string commandText, IDictionary<string, object>? param = null, IDbConnection? connection = null)
    {
        var conn = connection ?? throw new ArgumentNullException(nameof(connection));
        if (conn.State != ConnectionState.Open) conn.Open();
        return await conn.ExecuteAsync(commandText, param);
    }
}