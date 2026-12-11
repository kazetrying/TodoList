using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TodoList.BL;
using TodoList.Model.Model;
using Microsoft.AspNetCore.Authorization;
using TodoList.API.Services;

namespace TodoList.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IBaseBL _bl;
        private readonly JwtService _jwt;
        public UsersController(IBaseBL bl, JwtService jwt)
        {
            _bl = bl;
            _jwt = jwt;
        }
        [HttpPost]
         public async Task<IActionResult> Insert(User user)
        {
            var result = await _bl.InsertOne(user);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _bl.GetAll<User>();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _bl.GetById<User>(id);
            if (result == null) return NotFound();
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _bl.DeleteById<User>(id);
            if (!deleted) return NotFound();
            return NoContent();   
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, User user)
        {
            var updated = await _bl.UpdateById(id, user);
            if (!updated) return NotFound();
            return NoContent();
        }
        [HttpGet("by-group/{groupId}")]
        public async Task<IActionResult> GetByGroup(int groupId)
        {
            var result = await _bl.GetUsersByGroup(groupId);
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            var result = await _bl.Register(user);
            if (result == null) return Conflict("Tên đăng nhập đã tồn tại");
            result.Password = "";   // không trả mật khẩu ra ngoài
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _bl.Login(request.UserName, request.Password);
            if (user == null) return Unauthorized("Sai tên đăng nhập hoặc mật khẩu");

            user.Password = "";   // không trả mật khẩu ra ngoài
            var token = _jwt.CreateToken(user);
            return Ok(new { token, user });
}
    }
}