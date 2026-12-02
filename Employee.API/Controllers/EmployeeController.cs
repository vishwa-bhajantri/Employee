using Microsoft.AspNetCore.Mvc;

namespace Employee.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")] 
    public class EmployeeController : ControllerBase
    {

        [HttpGet("GetEmployees")]
        public IActionResult GetEmployees()
        {
            return Ok(new List<string> { "Employee 1", "Employee 2", "Employee 3" });
        }
    }
}
