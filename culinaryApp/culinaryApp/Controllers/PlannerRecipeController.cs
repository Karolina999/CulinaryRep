using Microsoft.AspNetCore.Mvc;
using culinaryApp.Models;
using culinaryApp.Interfaces;
using AutoMapper;
using culinaryApp.Dto;
using culinaryApp.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace culinaryApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlannerRecipeController : ControllerBase
    {
        private readonly IPlannerRecipeRepository _plannerRecipeRepository;
        private readonly IPlannerRepository _plannerRepository;
        private readonly IMapper _mapper;
       
        public PlannerRecipeController(IPlannerRecipeRepository plannerRecipeRepository, IPlannerRepository plannerRepository, IMapper mapper)
        {
            _plannerRecipeRepository = plannerRecipeRepository;
            _plannerRepository = plannerRepository;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(200, Type = typeof(IEnumerable<PlannerRecipe>))]
        public IActionResult GePlannersRecipes()
        {
            var plannersRecipes = _mapper.Map<List<PlannerRecipeDto>>(_plannerRecipeRepository.GetPlannerRecipes());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            return Ok(plannersRecipes);
        }

        [Authorize]
        [HttpPost]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        public IActionResult CreateWatchedRecipes([FromQuery] int recipeId, [FromQuery] int plannerId, [FromQuery] MealTypes mealType)
        {

            if (_plannerRepository.GetOwnerId(plannerId) != User.GetId())
                return Forbid();

            var plannerRecipe = _plannerRecipeRepository.GetPlannerRecipes()
                .Where(x => x.PlannerId == plannerId)
                .Where(x => x.RecipeId == recipeId)
                .Where(x => x.MealType == mealType)
                .FirstOrDefault();

            if (plannerRecipe != null)
            {
                ModelState.AddModelError("", "Planner Recipe already exists");
                return StatusCode(422, ModelState);
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_plannerRecipeRepository.CreatePlannerRecipe(recipeId, plannerId, mealType))
            {
                ModelState.AddModelError("", "Something went wrong while saving");
                return StatusCode(500, ModelState);
            }

            return Ok("Successfully created");

        }

        [Authorize]
        [HttpDelete]
        [ProducesResponseType(400)]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public IActionResult DeletePlannerRecipe(int plannerRecipeId)
        {
            if (!_plannerRecipeRepository.PlannerRecipeExists(plannerRecipeId))
                return NotFound();

            var plannerRecipeToDelete = _plannerRecipeRepository.GetPlannerRecipe(plannerRecipeId);

            if (_plannerRecipeRepository.GetOwnerId(plannerRecipeId) != User.GetId())
                return Forbid();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_plannerRecipeRepository.DeletePlannerRecipe(plannerRecipeToDelete))
            {
                ModelState.AddModelError("", "Something went wrong while deleting");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }
    }
}
