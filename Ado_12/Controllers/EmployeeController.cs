using Ado_12.Models;
using Ado_12.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ado_12.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _repo;

        public EmployeeController(IEmployeeRepository repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _repo.GetAll();
            return Ok(data);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var data = _repo.GetById(id);
            if (data == null)
            {
                return NotFound();
            }
            return Ok(data);
        }
        [HttpPost]
        public IActionResult Add(Employee employee)
        {
            if (employee == null)
            {
                return BadRequest();
            }
            _repo.Add(employee);
            return Ok();
        }
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Employee employee)
        {
            if (employee == null)
            {
                return BadRequest();
            }
            employee.EmpID = id;
            _repo.Update(employee);
            return Ok();

        }
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var emp= _repo.GetById(id);
            if (emp == null)
            {
                return NotFound();
            }
            _repo.Delete(id);
            return Ok();    
        }

    }
}
