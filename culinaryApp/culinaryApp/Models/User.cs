using System.Text.Json.Serialization;

namespace culinaryApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        /* Models are returned by some endpoints, so these two never leave the API this way. */
        [JsonIgnore]
        public string? Email { get; set; }
        [JsonIgnore]
        public string? Password { get; set; }
        public string? Photo { get; set; }
        public ICollection<Recipe>? Recipes { get; set; }
        public ICollection<WatchedRecipe>? WatchedRecipes { get; set; }

        /*public ICollection<Recipe>? OwnRecipes { get; set; }*/
        /*public ICollection<UserComment>? Comments { get; set; }*/
        /*public ICollection<Planner>? Planners { get; set; }*/
        /*public ICollection<ShoppingList>? ShoppingLists { get; set; }*/

    }
} 
