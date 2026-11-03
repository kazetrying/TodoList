using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TodoList.Model.Model
{
    public class User_Group : IBaseModel, ICreatedInfor
    {
        [Column]
        public int UserId { get; set; }
        [Column]
        public int GroupId { get; set; }
        private DateTime _createdDate;
        private string _createdBy;
        [Column]
        public DateTime CreatedDate { get => _createdDate; set => _createdDate = value; }
        [Column]
        public string CreatedBy { get => _createdBy; set => _createdBy = value; }
        public string GetTableName() => "user_group";
    public void SetPrimaryKey(int id) { } // bảng này không có khóa tự tăng
    }
}