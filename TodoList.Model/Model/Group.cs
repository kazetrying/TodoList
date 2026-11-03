using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace TodoList.Model.Model
{
    public class Group : IBaseModel, ICreatedInfor
    {
        [Key]
        public int GroupId { get; set; }
        [Column]
        public string GroupName { get; set; }
        private DateTime _createdDate;
        private string _createdBy;
        [Column]
        public DateTime CreatedDate { get => _createdDate; set => _createdDate = value; }
        [Column]
        public string CreatedBy { get => _createdBy; set => _createdBy = value; }
        public string GetTableName() => "`group`";
    public void SetPrimaryKey(int id) => GroupId = id;
    }
}