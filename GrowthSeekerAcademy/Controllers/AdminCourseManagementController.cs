using GrowthSeekerAcademy.Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace GrowthSeekerAcademy.Controllers
{
    [Route("/course")]
    [ApiController]
    public class AdminCourseManagementController : ControllerBase
    {
        AppDbContext db;
        public AdminCourseManagementController(AppDbContext db)
        {
            this.db = db;
        }

        //public class courseDto() 
        //{ 
        //    public string Title { get; set; }
        //    public string Description { get; set; }
        //    public decimal Price { get; set; }
        //    public int Duration { get; set; }
        //    public List<string> Modules { get; set; }
        //}

        //[HttpPost]
        //public IActionResult newCourse(courseDto dto)
        //{
        //    try
        //    {
        //        var userId = User.FindFirst("userId")?.Value;
        //        if (userId == null)
        //        {
        //            return StatusCode(401, new { message = "Authorization token missing or invalid." });
        //        }

        //        var role = User.FindFirst("role")?.Value;

        //        if (role == "student")
        //        {
        //            return StatusCode(403, new { message = "Access denied. Admin role required." });
        //        }

        //        var query = new Course();

        //    }
        //    catch
        //    {

        //    }
        //}
    }
}
