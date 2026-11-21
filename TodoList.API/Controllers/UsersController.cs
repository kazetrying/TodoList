using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TodoList.BL;
using TodoList.Model.Model;

namespace TodoList.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IBaseBL _bl;
        public UsersController(IBaseBL bl)
        {
            _bl = bl;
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
        
        
    }
}