using AutoMapper;
using culinaryApp.Dto;
using culinaryApp.Models;

namespace culinaryApp.Helper
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Ingredient, IngredientDto>();
            CreateMap<IngredientDto, Ingredient>();

            CreateMap<Planner, PlannerDto>();
            CreateMap<PlannerDto, Planner>();
            CreateMap<Planner, GetPlannerDto>();

            CreateMap<PlannerRecipe, PlannerRecipeDto>();
            CreateMap<PlannerRecipeDto, PlannerRecipe>();
            CreateMap<PlannerRecipe, GetPlannerRecipeDto>();

            CreateMap<ProductFromList, ProductFromListDto>();
            CreateMap<ProductFromListDto, ProductFromList>();
            CreateMap<ProductFromList, ProductFromListGetDto>();

            CreateMap<ProductFromPlanner, ProductFromPlannerDto>();
            CreateMap<ProductFromPlannerDto, ProductFromPlanner>();
            CreateMap<ProductFromPlanner, GetProductFromPlannerDto>();

            CreateMap<ProductFromRecipe, ProductFromRecipeDto>();
            CreateMap<ProductFromRecipeDto, ProductFromRecipe>();
            CreateMap<ProductFromRecipeCreateDto, ProductFromRecipe>();
            CreateMap<ProductFromRecipe, ProductFromRecipeGetDto>();

            CreateMap<Recipe, RecipeDto>();
            CreateMap<RecipeDto, Recipe>();
            CreateMap<RecipeProductsStepsDto, Recipe>();
            CreateMap<Recipe, RecipeProductsStepsDto> ();

            CreateMap<ShoppingList, ShoppingListDto>();
            CreateMap<ShoppingListDto, ShoppingList>();


            CreateMap<Step, StepDto>();
            CreateMap<StepDto, Step>();

            CreateMap<UserComment, UserCommentDto>();
            CreateMap<UserCommentDto, UserComment>();

            CreateMap<User, UserDto>()
                .ForMember(x => x.Password, o => o.Ignore());
            CreateMap<UserDto, User>();

            CreateMap<WatchedRecipe, WatchedRecipeDto>();
            CreateMap<WatchedRecipeDto, WatchedRecipe>();
        }
    }
}
