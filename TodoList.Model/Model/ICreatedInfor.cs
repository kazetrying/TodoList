using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TodoList.Model.Model
{
    public interface ICreatedInfor
    {
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
    }
}