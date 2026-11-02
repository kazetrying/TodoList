using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TodoList.Model.Model
{
    public interface IBaseModel
    {
        string GetTableName();
        void SetPrimaryKey(int id);
    }
}