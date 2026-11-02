using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TodoList.Model.Model
{
    public interface IModifiedInfor
    {
        public DateTime ModifiedDate { get; set; }
        public string ModifiedBy { get; set; }
    }
}