using GrowthSeekerAcademy.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Security.Claims;

namespace GrowthSeekerAcademy.Controllers
{
    [Route("/coupons")]
    [ApiController]
    public class CouponManagementController : ControllerBase
    {
        AppDbContext db;
        public CouponManagementController (AppDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public IActionResult getAll(int page = 1, int size = 2)
        {
            var query = db.Coupons.Select(x => new {
                couponId = x.Id,
                couponCode = x.Code,
                discountValue = x.DiscountPct,
                expiryDate = x.ExpiryDate,
                qouta = x.Quota
            }).ToList();

            query = query.Skip((page - 1) * size).Take(size).ToList();
            if (page < 0)
            {
                return StatusCode(422, new { message = "Validation error: 'page' must be a positive integer." });
            }
            return Ok(new { data = query });
        }

        public class couponDto() {
            public string CouponCode { get; set; }
            public decimal DiscountValue { get; set; }
            public DateTime ExpiryDate { get; set; }
            public int Qouta { get; set; }
        }

        [HttpPost]
        public IActionResult CreateCoupon(couponDto dto)
        {
            try
            {
                var userId = User.FindFirst("userId")?.Value;
                if (userId == null)
                {
                    return StatusCode(401, new { message = "Authorization token missing or invalid." });
                }

                var role = User.FindFirst("role")?.Value;

                if (role == "student")
                {
                    return StatusCode(403, new { message = "Access denied. Admin role required." });
                }

                var query = new Coupon();
                query.Code = dto.CouponCode;
                query.DiscountPct = dto.DiscountValue;
                query.ExpiryDate = dto.ExpiryDate;
                query.Quota = dto.Qouta;
                query.CreatedAt = DateTime.UtcNow;
                if (dto.Qouta <= 0)
                {
                    return StatusCode(422, new { message = "Validation error: quota must be a positive integer." });
                }

                db.Coupons.Add(query);
                db.SaveChanges();
                return StatusCode(200, new
                {
                    message = "Coupon created successfully.",
                    data = new
                    {
                        couponId = query.Id,
                        couponCode = query.Code,
                        discountValue = query.DiscountPct,
                        expiryDate = query.ExpiryDate,
                        qouta = query.Quota
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(401, new { message = "Authorization token missing or invalid." });
            }
        }

        [HttpPut("{couponId}")]
        public IActionResult UpdateCoupon(int couponId, couponDto dto )
        {
            try
            {
                var userId = User.FindFirst("userId")?.Value;
                if (userId == null)
                {
                    return StatusCode(401, new { message = "Authorization token missing or invalid." });
                }

                var role = User.FindFirst("role")?.Value;

                if (role == "student")
                {
                    return StatusCode(403, new { message = "Access denied. Admin role required." });
                }

                var query = db.Coupons.FirstOrDefault(x => x.Id == couponId);
                if (query == null)
                {
                    return StatusCode(404, new { message = "Data Not Found" });
                }
                query.Code = dto.CouponCode;
                query.DiscountPct = dto.DiscountValue;
                query.ExpiryDate = dto.ExpiryDate;
                query.Quota = dto.Qouta;
                query.CreatedAt = DateTime.UtcNow;
                if (dto.Qouta <= 0)
                {
                    return StatusCode(422, new { message = "Validation error: quota must be a positive integer." });
                }

                db.SaveChanges();
                return StatusCode(200, new { message = "Coupon Updated Successfully.", data = new {
                    couponId = query.Id,
                    couponCode = query.Code,
                    discountValue = query.DiscountPct,
                    expiryDate = query.ExpiryDate,
                    quota = query.Quota
                } });
            }
            catch
            {
                return StatusCode(401, new { message = "Authorization token missing or invalid." });
            }
        }

    }
}
