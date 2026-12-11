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
    public class TodosController : ControllerBase
    {
        private readonly IBaseBL _bl;
        public TodosController(IBaseBL bl)
        {
            _bl = bl;
        }

        [HttpPost]
        public async Task<IActionResult> Insert(Todo todo)
        {
            var result = await _bl.InsertOne(todo);
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _bl.GetAll<Todo>();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _bl.GetById<Todo>(id);
            if (result == null) return NotFound();
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _bl.DeleteById<Todo>(id);
            if (!deleted) return NotFound();
            return NoContent();   
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Todo todo)
        {
            var updated = await _bl.UpdateById(id, todo);
            if (!updated) return NotFound();
            return NoContent();
        }
        [HttpGet("by-group/{groupId}")]
        public async Task<IActionResult> GetByGroup(int groupId)
        {
            var result = await _bl.GetTodosByGroup(groupId);
            return Ok(result);
        }

    }

}