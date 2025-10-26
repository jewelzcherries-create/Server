using Microsoft.AspNetCore.Mvc;
using Server.Models;
using Server.Services;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly StudentServices _studentServices;
        public StudentController(StudentServices studentservices) 
        { 
            _studentServices = studentservices;
        }
        [HttpGet("getallstudent")]
        public async Task <IActionResult> Getallstudent()
        {
            var student= await _studentServices.GetAllStudent();
            return Ok(student);
        }

        [HttpPost("addstud")]
        public async Task<IActionResult> AddStudent([FromBody] Studentclass student)
        {
            try
            {
                var result = await _studentServices.AddStudent(student);
                if (result)
                {
                    return Ok(new { message = "Student add successfully" });

                }
              
            }
            catch (Exception ex)
            {
                //throw;
            }
            return Ok();
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateStudent(int id, [FromBody] Studentclass student)
        {
            try
            {
                var result = await _studentServices.UpdateStudent(id, student);

                if (result)
                {
                    return Ok(new { message = "student update succesfully" });

                }
   
            }
            catch (Exception ex)
            {

                //throw;
            }
            return Ok();
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                var result = await _studentServices.DeleteStudent(id);

                if (result)
                {
                    return Ok(new { message = "student delete succesfully" });

                }

            }
            catch (Exception ex)
            {

                //throw;
            }
            return Ok();
        }
    }
}
