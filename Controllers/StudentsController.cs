using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using student_api.Models;
using student_api.Services;

namespace student_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentServices _services;

        public StudentsController(IStudentServices services)
        {
            _services = services;
        }




        [HttpGet]

        public async Task<ActionResult<List<Student>>> GetAll()
        {
            return Ok(await _services.GetAllAsync());
        }




        [HttpPost("Add")]

           public async Task<ActionResult<Student>> Create([FromBody] Student student)
        {
            return Ok(await _services.CreateAsync(student));
        }

    }
}