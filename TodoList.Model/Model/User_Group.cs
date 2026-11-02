using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TodoList.Model.Model
{
    public class User_Group : IBaseModel, ICreatedInfor
    {
        [ForeignKey("User")]
        public int UserId { get; set; }
        [ForeignKey("Group")]
        public int GroupId { get; set; }
        private DateTime _createdDate;
        private string _createdBy;
        public DateTime CreatedDate { get => _createdDate; set => _createdDate = value; }
        public string CreatedBy { get => _createdBy; set => _createdBy = value; }
        public string GetTableName() => "user_group";
    public void SetPrimaryKey(int id) { } // bảng này không có khóa tự tăng
    }
}