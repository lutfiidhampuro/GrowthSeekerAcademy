using GrowthSeekerAcademy.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace GrowthSeekerAcademy.Controllers
{
    [Route("/transactions")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        AppDbContext db;
        public TransactionsController(AppDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public IActionResult getAll(string? courseName = null, string? userEmail = null, int page = 1, int size = 10)
            {
                try
                {
                    var userId = User.FindFirst("userId")?.Value;
                    if (userId == null)
                    {
                        return StatusCode(401, new { message = "Authorization token missing or invalid." });
                    }

                var role = (User.FindFirst("role")?.Value
                ?? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value)
                ?.ToLowerInvariant(); ;

                    if (role == "student")
                    {
                        var persedUserId = Convert.ToInt32(userId);

                        var query = db.Purchases.Include(x => x.User).Include(x => x.Course).Include(x => x.Coupon).Where(x => x.UserId == persedUserId).ToList();
                        int totalCount = query.Count;
                        int totalPages = (totalCount + size - 1) / size;
                        query = query.Skip((page - 1) * size).Take(size).ToList();
                        var data = query.Select(x => new
                        {
                            transactionId = x.Id,
                            courseId = x.Course.Id,
                            courseTitle = x.Course.Title,
                            purchaseDate = x.PurchasedAt,
                            amount = x.Course.Price,
                            couponCode = x.Coupon != null ? x.Coupon.Code : "",
                            paidAmmount = x.PricePaid
                        }).ToList();
                        if (page < 0)
                        {
                            return StatusCode(422, new { message = "Validation error: 'page' must be a positive integer." });
                        }
                        return StatusCode(200, data);

                    }
                
                    else if(role == "admin")
                    {
                    var query = db.Purchases.Include(x => x.User).Include(x => x.Course).Include(x => x.Coupon).ToList();
                    int totalCount = query.Count();
                    int totalPages = (totalCount + size - 1) / size;
                    query = query.Skip((page - 1) * size).Take(size).ToList();

                    var data = query.Select(x => new {
                            transactionId = x.Id,
                            userEmail = x.User.Email,
                            courseId = x.Course.Id,
                            courseTitle = x.Course.Title,
                            purchaseDate = x.PurchasedAt,
                            amount = x.Course.Price,
                            couponCode = x.Coupon != null ? x.Coupon.Code : "",
                            paidAmmount = x.PricePaid
                        }).ToList();
                        if (page < 0)
                        {
                            return StatusCode(422, new { message = "Validation error: 'page' must be a positive integer." });
                        }
                        return StatusCode(200, data);
                    }

                    return StatusCode(403, new { message = "Access denied." });
                }
                catch
                {
                    return StatusCode(401, new { message = "Authorization token missing or invalid." });
                }
            }
    }
}
