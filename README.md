Cấu trúc database todolist
Quan hệ giữa các bảng
user ──< user_group >── group ──< todo
Một user thuộc nhiều group, một group có nhiều user (bảng trung gian user_group).
Một group có nhiều todo.
Bảng user
Cột	Kiểu	Ghi chú
UserId	INT	Khóa chính, tự tăng
UserName	VARCHAR(100)	
Password	VARCHAR(250)	
FullName	VARCHAR(250)	
CreatedDate	DATETIME	Code tự gán
CreatedBy	VARCHAR(100)	
Bảng group
Cột	Kiểu	Ghi chú
GroupId	INT	Khóa chính, tự tăng
GroupName	VARCHAR(250)	
CreatedDate	DATETIME	Code tự gán
CreatedBy	VARCHAR(100)	
Bảng user_group
Cột	Kiểu	Ghi chú
UserId	INT	Khóa chính (1/2), khóa ngoại → user
GroupId	INT	Khóa chính (2/2), khóa ngoại → group
CreatedDate	DATETIME	Code tự gán
CreatedBy	VARCHAR(100)	
Bảng todo
Cột	Kiểu	Ghi chú
TodoId	INT	Khóa chính, tự tăng
TodoName	VARCHAR(500)	
StartDate	DATETIME	
EndDate	DATETIME	
GroupId	INT	Khóa ngoại → group
CreatedDate	DATETIME	Code tự gán
CreatedBy	VARCHAR(100)	
ModifiedDate	DATETIME	Code tự gán
ModifiedBy	VARCHAR(100)	
Script tạo database
sql
CREATE DATABASE IF NOT EXISTS todolist;
USE todolist;

CREATE TABLE `user` (
  UserId INT AUTO_INCREMENT PRIMARY KEY,
  UserName VARCHAR(100),
  Password VARCHAR(250),
  FullName VARCHAR(250),
  CreatedDate DATETIME,
  CreatedBy VARCHAR(100)
);

CREATE TABLE `group` (
  GroupId INT AUTO_INCREMENT PRIMARY KEY,
  GroupName VARCHAR(250),
  CreatedDate DATETIME,
  CreatedBy VARCHAR(100)
);

CREATE TABLE user_group (
  UserId INT,
  GroupId INT,
  CreatedDate DATETIME,
  CreatedBy VARCHAR(100),
  PRIMARY KEY (UserId, GroupId),
  FOREIGN KEY (UserId) REFERENCES `user`(UserId),
  FOREIGN KEY (GroupId) REFERENCES `group`(GroupId)
);

CREATE TABLE todo (
  TodoId INT AUTO_INCREMENT PRIMARY KEY,
  TodoName VARCHAR(500),
  StartDate DATETIME,
  EndDate DATETIME,
  GroupId INT,
  CreatedDate DATETIME,
  CreatedBy VARCHAR(100),
  ModifiedDate DATETIME,
  ModifiedBy VARCHAR(100),
  FOREIGN KEY (GroupId) REFERENCES `group`(GroupId)
);
Quy ước khi viết Model
Property nào cần lưu vào DB phải có [Column] (gắn lên property, không gắn lên field private).
Khóa chính tự tăng chỉ có [Key], không có [Column].
Tên cột trong MySQL phải trùng tên property.
GetTableName() trả về tên bảng (`user`, `group` cần backtick vì là từ khóa MySQL).
SetPrimaryKey(int id) gán id vừa sinh vào khóa chính.
Cấu hình

Trong TodoList.API/appsettings.json (đừng đẩy mật khẩu thật lên Git, dùng User Secrets):

json
"ConnectionStrings": {
  "MySql": "Server=127.0.0.1;Port=3306;Database=todolist;Uid=root;Pwd=CHANGE_ME;"
}
Chạy dự án
powershell
dotnet build
dotnet run --project TodoList.API

API lắng nghe tại http://localhost:5062 (xem trong console).

API hiện có
Method	URL	Body mẫu
POST	/api/groups	{ "groupName": "Nhóm 1", "createdBy": "admin" }
POST	/api/users	{ "userName": "an", "password": "123", "fullName": "Nguyễn Văn An", "createdBy": "admin" }
POST	/api/todos	{ "todoName": "Làm bài tập", "startDate": "2026-11-03T08:00:00", "endDate": "2026-11-05T17:00:00", "groupId": 1, "createdBy": "admin", "modifiedBy": "admin" }
POST	/api/usergroups	{ "userId": 1, "groupId": 1, "createdBy": "admin" }
