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

    }

}