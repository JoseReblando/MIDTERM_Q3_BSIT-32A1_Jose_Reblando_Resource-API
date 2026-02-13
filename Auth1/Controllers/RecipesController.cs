using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResourceApi.Data;
using ResourceApi.Models;

namespace ResourceApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RecipesController : ControllerBase
    {
        private readonly ResourceDbContext _context;

        public RecipesController(ResourceDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var entities = await _context.Recipes
                .Include(r => r.Ingredients)
                .ToListAsync();

            var responses = entities.Select(e => new RecipeListResponse(
                e.Id,
                e.Title,
                e.Instruction,
                e.Ingredients.Select(i => new IngredientDto(i.Description, i.Quantity, i.UnitOfMeasure)).ToList()
            )).ToList();

            return Ok(responses);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRecipeRequest request)
        {
            if (request is null)
            {
                return BadRequest();
            }

            var entity = new Recipe
            {
                Title = request.Title,
                Instruction = request.Instructions,
                InternalComments = "Created via API",
                Ingredients = request.Ingredients.Select(i => new Ingredient
                {
                    Description = i.Item,
                    Quantity = i.Quantity,
                    UnitOfMeasure = i.Uom
                }).ToList()
            };

            _context.Recipes.Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = entity.Id }, new { Message = "Recipe Created!" });
        }
    }
}