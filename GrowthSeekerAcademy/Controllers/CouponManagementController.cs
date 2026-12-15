using GrowthSeekerAcademy.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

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


    }
}
