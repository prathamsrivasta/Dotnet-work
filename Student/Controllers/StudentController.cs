using Microsoft.AspNetCore.Mvc; // it is used to create a controller class that handles HTTP requests and responses in an ASP.NET Core application.

namespace MyApp.Controllers // it is used to organize the code and avoid naming conflicts. It defines a namespace called MyApp.Controllers, which is a common convention for grouping related classes together in an ASP.NET Core application.
{
    [ApiController]
    [Route("api/student")] // it is used to define the base route for the controller. It specifies that all the actions in this controller will be accessible under the /api/students route.
    public class StudentController : ControllerBase
    {
        [HttpGet]
        public string GetStudents()
        {
        return "My name is Pratham";
        }

        [HttpGet("about")]
        public string GetAbout()
        {
            return "I am a student";
 
        }
    }
}