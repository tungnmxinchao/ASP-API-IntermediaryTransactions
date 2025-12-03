using IntermediaryTransactionsApp.Db.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IntermediaryTransactionsApp.Controllers.Category
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public CategoryController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("tree")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCategoryTree()
        {
            var categories = await _db
                .Categories.Where(c => c.IsActive)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();

            var dict = categories.ToDictionary(c => c.Id);

            var roots = new List<CategoryDto>();

            foreach (var cat in categories)
            {
                var dto = new CategoryDto
                {
                    Id = cat.Id,
                    Name = cat.Name,
                    Description = cat.Description,
                    SortOrder = cat.SortOrder,
                    Children = new List<CategoryDto>(),
                };

                if (cat.ParentId.HasValue && dict.ContainsKey(cat.ParentId.Value))
                {
                    if (dict[cat.ParentId.Value].Children == null)
                        dict[cat.ParentId.Value].Children =
                            new List<IntermediaryTransactionsApp.Db.Models.Category>();

                    dict[cat.ParentId.Value].Children.Add(cat);
                }
                else
                {
                    roots.Add(dto);
                }
            }

            var result = BuildTree(categories);

            return Ok(result);
        }

        private List<CategoryDto> BuildTree(
            List<IntermediaryTransactionsApp.Db.Models.Category> categories,
            int? parentId = null
        )
        {
            return categories
                .Where(c => c.ParentId == parentId)
                .OrderBy(c => c.SortOrder)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    SortOrder = c.SortOrder,
                    Children = BuildTree(categories, c.Id),
                })
                .ToList();
        }

        public class CategoryDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public int SortOrder { get; set; }
            public List<CategoryDto> Children { get; set; } = new List<CategoryDto>();
        }
    }
}
