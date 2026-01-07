using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TreatTraderApi.Data;
using TreatTraderApi.Dtos;
using TreatTraderApi.Models;

namespace TreatTraderApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ReviewsController(AppDbContext db)
        {
            _db = db;
        }

        // 取得某商品的評論（含簡單分頁）
        // GET: api/reviews/product/3?page=1&pageSize=5
        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetByProduct(
            int productId,
            int page = 1,
            int pageSize = 5)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 5;

            var query = _db.Reviews
                .Where(r => r.ProductId == productId)
                .OrderByDescending(r => r.CreatedAt);

            var total = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new
                {
                    r.Id,
                    r.UserName,
                    r.Rating,
                    r.Content,
                    Date = r.CreatedAt.ToString("yyyy/MM/dd")
                })
                .ToListAsync();

            return Ok(new { total, items });
        }

        // 新增評論
        // POST: api/reviews
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateReviewDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            //（簡化）這裡沒有多做 Product / User 是否存在的檢查
            var review = new Review
            {
                ProductId = dto.ProductId,
                UserId = dto.UserId,
                UserName = dto.UserName,
                Rating = dto.Rating,
                Content = dto.Content,
                CreatedAt = DateTime.Now
            };

            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                review.Id,
                review.ProductId,
                review.UserName,
                review.Rating,
                review.Content,
                Date = review.CreatedAt.ToString("yyyy/MM/dd")
            });
        }
    }
}

