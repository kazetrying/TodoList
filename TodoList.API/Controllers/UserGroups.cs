using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoList.BL;
using TodoList.Model.Model;

namespace TodoList.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserGroups : ControllerBase
    {
        private readonly IBaseBL _bl;
        public UserGroups(IBaseBL bl)
        {
            _bl = bl;
        }
        [HttpPost]
        public async Task<IActionResult> Insert(User_Group usergroup)
        {
            var result = await _bl.InsertOne(usergroup);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _bl.GetAll<User_Group>();
            return Ok(result);
        }
        
    }
}