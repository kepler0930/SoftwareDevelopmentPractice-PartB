using RecipeManagement.Core;

namespace RecipeManagement.Tests;

[Trait("Part", "B")]
[Trait("Feature", "IngredientSearch")]
public sealed class IngredientSearchTests
{
    [Fact]
    public void SearchByIngredient_IgnoresCaseAndReturnsEachRecipeOnce()
    {
        IRecipeManager manager = CreateManager();

        IReadOnlyList<Recipe> results = manager.SearchByIngredient("lEmOn");

        Assert.Equal(2, results.Count);
        Assert.Contains(results, recipe => recipe.Id == 1);
        Assert.Contains(results, recipe => recipe.Id == 2);
    }

    [Fact]
    public void SearchByIngredient_MatchesTextFromTheOriginalIngredientLine()
    {
        IRecipeManager manager = CreateManager();

        Recipe match = Assert.Single(manager.SearchByIngredient("1/2 cUp"));

        Assert.Equal(1, match.Id);
    }

    [Fact]
    public void SearchByIngredient_WithNoMatch_ReturnsEmptyList()
    {
        IRecipeManager manager = CreateManager();

        Assert.Empty(manager.SearchByIngredient("Chicken"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \t ")]
    public void SearchByIngredient_WithBlankText_ReturnsAllRecipes(string searchText)
    {
        IRecipeManager manager = CreateManager();

        IReadOnlyList<Recipe> results = manager.SearchByIngredient(searchText);

        Assert.Equal(4, results.Count);
        Assert.Contains(results, recipe => recipe.Id == 4);
    }

    private static IRecipeManager CreateManager()
    {
        Recipe[] recipes =
        {
            new Recipe
            {
                Id = 1,
                Title = "Roast Chicken",
                Ingredients = new List<string> { "1/2 cup lemon juice", "1 tsp lemon zest" }
            },
            new Recipe
            {
                Id = 2,
                Title = "Cake",
                Ingredients = new List<string> { "candied LEMON peel" }
            },
            new Recipe
            {
                Id = 3,
                Title = "Lemon Iced Tea",
                Ingredients = new List<string> { "black tea" }
            },
            new Recipe { Id = 4, Title = "Empty Recipe" }
        };

        return new RecipeManager(recipes);
    }
}
