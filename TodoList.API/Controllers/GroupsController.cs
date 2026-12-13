using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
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
    public class GroupsController : ControllerBase
    {
        private readonly IBaseBL _bl;

        public GroupsController(IBaseBL bl)
        {
            _bl = bl;
        }

        [HttpPost]
        public async Task<IActionResult> Insert(Group group)
        {
            var result = await _bl.InsertOne(group);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _bl.GetAll<Group>();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _bl.GetById<Group>(id);
            if (result == null) return NotFound();
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _bl.DeleteById<Group>(id);
            if (!deleted) return NotFound();
            return NoContent();   
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Group group)
        {
            var updated = await _bl.UpdateById(id, group);
            if (!updated) return NotFound();
            return NoContent();
        }
        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var result = await _bl.GetGroupsByUser(userId);
            return Ok(result);
        }
        [HttpGet("mine")]
        public async Task<IActionResult> GetMine()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = int.Parse(userIdClaim);
            var result = await _bl.GetGroupsByUser(userId);
            return Ok(result);
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create(Group group)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.FindFirstValue(ClaimTypes.Name);
            if (userIdClaim == null || userName == null) return Unauthorized();

            var result = await _bl.CreateGroupWithOwner(group, int.Parse(userIdClaim), userName);
            return Ok(result);
        }
    }
}