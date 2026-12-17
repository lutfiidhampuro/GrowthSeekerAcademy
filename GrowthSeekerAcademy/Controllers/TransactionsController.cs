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
        public IActionResult getAll(string? courseName = null,string? sortBy = "asc", string? userEmail = null, int page = 1, int size = 10)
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

                        if (!string.IsNullOrWhiteSpace(sortBy) && sortBy.Equals("desc", StringComparison.OrdinalIgnoreCase))
                        {
                            query = query.OrderByDescending(x => x.PurchasedAt).ToList();
                        }
                        else
                        {
                            query = query.OrderBy(x => x.PurchasedAt).ToList();
                        }

                        if (!string.IsNullOrWhiteSpace(courseName))
                        {
                            query = query.Where(x => x.Course.Title != null && x.Course.Title.Contains(courseName, StringComparison.OrdinalIgnoreCase)).ToList();
                        }

                        if (page < 0)
                        {
                            return StatusCode(422, new { message = "Validation error: 'page' must be a positive integer." });
                        }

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
                            paidAmount = x.PricePaid
                        }).ToList();  
                        return StatusCode(200, new { data, pagination = new {page = page, size = size, totalPages = totalPages } });

                    }
                
                    else if(role == "admin")
                    {
                    var query = db.Purchases.Include(x => x.User).Include(x => x.Course).Include(x => x.Coupon).ToList();

                    if (!string.IsNullOrWhiteSpace(courseName))
                    {
                        query = query.Where(x => x.Course.Title != null && x.Course.Title.Contains(courseName, StringComparison.OrdinalIgnoreCase)).ToList();
                    }

                    if (!string.IsNullOrWhiteSpace(userEmail))
                    {
                        query = query.Where(x => x.User.Email != null && x.User.Email.Contains(userEmail, StringComparison.OrdinalIgnoreCase)).ToList();
                    }

                    if (page < 0)
                    {
                        return StatusCode(422, new { message = "Validation error: 'page' must be a positive integer." });
                    }
                    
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
                            paidAmount = x.PricePaid
                        }).ToList();

                    return StatusCode(200, new { data, pagination = new { page = page, size = size, totalPages = totalPages} });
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
