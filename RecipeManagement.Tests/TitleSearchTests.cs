using RecipeManagement.Core;

namespace RecipeManagement.Tests;

[Trait("Part", "B")]
[Trait("Feature", "TitleSearch")]
public sealed class TitleSearchTests
{
    [Fact]
    public void SearchByTitle_MatchesPartOfTitleIgnoringCase()
    {
        IRecipeManager manager = CreateManager();

        IReadOnlyList<Recipe> results = manager.SearchByTitle("lEmOn");

        Assert.Equal(2, results.Count);
        Assert.Contains(results, recipe => recipe.Id == 1);
        Assert.Contains(results, recipe => recipe.Id == 2);
    }

    [Fact]
    public void SearchByTitle_WithNoMatchingTitle_ReturnsEmptyList()
    {
        IRecipeManager manager = CreateManager();

        Assert.Empty(manager.SearchByTitle("rice"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \t ")]
    public void SearchByTitle_WithBlankText_ReturnsAllRecipes(string searchText)
    {
        IRecipeManager manager = CreateManager();

        IReadOnlyList<Recipe> results = manager.SearchByTitle(searchText);

        Assert.Equal(3, results.Count);
        Assert.Contains(results, recipe => recipe.Id == 1);
        Assert.Contains(results, recipe => recipe.Id == 2);
        Assert.Contains(results, recipe => recipe.Id == 3);
    }

    [Fact]
    public void SearchByTitle_UsesTheCurrentCatalogue()
    {
        IRecipeManager manager = CreateManager();
        Recipe newRecipe = new Recipe { Id = 4, Title = "Lemon Tea" };
        Assert.True(manager.AddRecipe(newRecipe));
        Assert.True(manager.RemoveRecipe(1));
        Assert.True(manager.RemoveRecipe(2));

        Recipe match = Assert.Single(manager.SearchByTitle("lemon"));

        Assert.Same(newRecipe, match);
    }

    private static IRecipeManager CreateManager()
    {
        Recipe[] recipes =
        {
            new Recipe { Id = 1, Title = "Roast Chicken with Lemon and Lemon Zest" },
            new Recipe { Id = 2, Title = "Lemon Yogurt" },
            new Recipe { Id = 3, Title = "Chicken Soup", Ingredients = new List<string> { "Rice" } }
        };

        return new RecipeManager(recipes);
    }
}
