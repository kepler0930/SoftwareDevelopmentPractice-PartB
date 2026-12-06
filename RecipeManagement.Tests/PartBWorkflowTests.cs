using RecipeManagement.Core;

namespace RecipeManagement.Tests;

[Trait("Part", "B")]
[Trait("Feature", "Workflow")]
public sealed class PartBWorkflowTests
{
    [Fact]
    public void FoundRecipe_CanBeSavedAndRemovedFromFavourites()
    {
        Recipe[] recipes =
        {
            new Recipe
            {
                Id = 1,
                Title = "Lemon Salad",
                Ingredients = new List<string> { "1 tbsp lemon juice" }
            },
            new Recipe { Id = 2, Title = "Roast Chicken" }
        };
        IRecipeManager manager = new RecipeManager(recipes);

        Recipe match = Assert.Single(manager.SearchByIngredient("lemon"));
        Assert.Equal(1, match.Id);
        Assert.True(manager.AddSavedRecipe(match.Id));
        Assert.True(manager.IsRecipeSaved(match.Id));
        Assert.Equal(new[] { match.Id }, manager.GetSavedRecipes());

        Assert.True(manager.RemoveSavedRecipe(match.Id));
        Assert.False(manager.IsRecipeSaved(match.Id));
        Assert.Empty(manager.GetSavedRecipes());
        Assert.Same(match, manager.FindRecipe(match.Id));
        Assert.Same(match, Assert.Single(manager.SearchByTitle("salad")));
    }
}
