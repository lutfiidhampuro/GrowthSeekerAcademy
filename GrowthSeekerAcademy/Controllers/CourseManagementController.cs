using GrowthSeekerAcademy.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography.Xml;
using static GrowthSeekerAcademy.Controllers.CourseManagementController;

namespace GrowthSeekerAcademy.Controllers
{
    [Route("/courses")]
    [ApiController]
    public class CourseManagementController : ControllerBase
    {
        AppDbContext db;
        public CourseManagementController(AppDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public IActionResult getAll(string? title = null, int page = 1, int size = 10)
        {
            var query = db.Courses.Select(x => new { 
                id = x.Id,
                title = x.Title,
                description = x.Description,
                price = x.Price
            }).ToList();


            if(!string.IsNullOrWhiteSpace(title) )
            {
                query = query.Where(x => x.title != null && x.title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            
            int totalCount = query.Count;
            int totalPages = (totalCount + size -1 )/ size;  
            query = query.Skip((page - 1) * size).Take(size).ToList();
            if (page < 0)
            {
                return StatusCode(422, new { message = "Validation error: 'page' must be a positive integer." });
            }
            return Ok(new {data = query, pagination = new { page = page, size = size, totalPages = totalPages} });

        }

        [HttpGet("{courseId}")]
        public IActionResult getById(string courseId)
        {
            if (!courseId.ToString().All(x => char.IsDigit(x)))
            {
                return StatusCode(422, new { message = "Validation error: courseId must be numeric." });
            }

            var query = db.Courses.Include(x => x.Modules).FirstOrDefault(x => x.Id == Convert.ToInt32(courseId));

            if (query == null)
            {
                return StatusCode(404, new { message = "Course not found." });
            }

            var module = query.Modules.Select(x => x.Title.Substring(10));
            return Ok(new
            {
                data = new
                {
                    id = query.Id,
                    title = query.Title,
                    description = query.Description,
                    price = query.Price,
                    duration = $"{query.Duration} minutes",
                    module
                }
            });
        }

        public class purchaseDto() 
        {
            public string PaymentMethod { get; set; }
            public string CouponCode { get; set; }
        }

       
        [HttpPost("{courseId}/purchase")]
        public IActionResult postPurchase(int courseId ,purchaseDto dto)
        {
            try
            {
                var userId = User.FindFirst("userId")?.Value;
                if(userId == null)
                {
                    return StatusCode(403, new { message = "Please login/register to purchase the course" }); 
                }

                var allowedPaymentMethod = new[] { "debit_card", "credit_card", "paypal" };
                if (string.IsNullOrEmpty(dto.PaymentMethod) || !allowedPaymentMethod.Contains(dto.PaymentMethod.ToLower()))
                {
                    return StatusCode(422, new { message = "Payment Method that accepted only debit_card, credit_card, or paypal" });
                }

                var course = db.Courses.FirstOrDefault(x => x.Id == courseId);
                if (course == null)
                {
                    return StatusCode(404, new { message = "Course Not Found" });
                }

                decimal discount = 0;
                int? couponId = null;

                if (!string.IsNullOrEmpty(dto.CouponCode))
                {
                    var coupon = db.Coupons.FirstOrDefault(x => x.Code == dto.CouponCode);
                    if (coupon == null || coupon.ExpiryDate < DateTime.UtcNow || coupon.Quota <= 0)
                    {
                        return StatusCode(422, new { message = "Validation error: coupon code has expired or quota exceeded." });
                    }

                    couponId = coupon.Id;
                    discount = coupon.DiscountPct;
                    coupon.Quota -= 1;
                }
                var paidAmmount = course.Price - discount;

                var query = new Purchase();
                query.UserId = Convert.ToInt32(userId);
                query.PurchasedAt = DateTime.UtcNow;
                query.CourseId = courseId;
                query.CouponId = couponId;
                query.PricePaid = paidAmmount;
                query.PaymentMethod = dto.PaymentMethod.ToLower();
                db.Purchases.Add(query);
                db.SaveChanges();

                return StatusCode(200, new
                {
                    message = "Course purchased successfully.",
                    data = new
                    {
                        purchaseId = query.Id.ToString(),
                        course = query.CourseId,
                        userId = query.UserId,
                        purchaseDate = query.PurchasedAt,
                        paymentMethod = query.PaymentMethod,
                        originalPrice = course.Price,
                        discountApplied = discount,
                        paidAmount = paidAmmount
                    }
                });

            }
            catch
            {
                return StatusCode(403, new { message = "Please login/register to purchase the course" });
            }
        }
    }
}
