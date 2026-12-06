using RecipeManagement.Core;

namespace RecipeManagement.Tests;

[Trait("Part", "B")]
[Trait("Feature", "ProteinRanking")]
public sealed class ProteinRankingTests
{
    [Fact]
    public void GetHighestProteinRecipes_ReturnsRequestedCountInDescendingOrder()
    {
        IRecipeManager manager = CreateManager();

        IReadOnlyList<Recipe> results = manager.GetHighestProteinRecipes(2);

        Assert.Equal(new[] { 5, 2 }, results.Select(recipe => recipe.Id));
    }

    [Fact]
    public void GetHighestProteinRecipes_SkipsMissingValuesAndKeepsZeroProtein()
    {
        IRecipeManager manager = CreateManager();

        IReadOnlyList<Recipe> results = manager.GetHighestProteinRecipes(10);

        Assert.Equal(new[] { 5, 2, 1, 6 }, results.Select(recipe => recipe.Id));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-4)]
    public void GetHighestProteinRecipes_WithNonPositiveCount_ReturnsEmptyList(int count)
    {
        IRecipeManager manager = CreateManager();

        Assert.Empty(manager.GetHighestProteinRecipes(count));
    }

    [Fact]
    public void GetHighestProteinRecipes_WithNoProteinValues_ReturnsEmptyList()
    {
        Recipe[] recipes =
        {
            new Recipe { Id = 1, Title = "Soup" },
            new Recipe { Id = 2, Title = "Salad", Nutrition = new NutritionInfo() }
        };
        IRecipeManager manager = new RecipeManager(recipes);

        Assert.Empty(manager.GetHighestProteinRecipes(3));
    }

    private static IRecipeManager CreateManager()
    {
        Recipe[] recipes =
        {
            new Recipe { Id = 1, Title = "Apple Salad", Nutrition = new NutritionInfo { ProteinG = 8.5 } },
            new Recipe { Id = 2, Title = "Lentil Soup", Nutrition = new NutritionInfo { ProteinG = 20.1 } },
            new Recipe { Id = 3, Title = "Vegetable Soup" },
            new Recipe { Id = 4, Title = "Fruit Salad", Nutrition = new NutritionInfo { CaloriesKcal = 100 } },
            new Recipe { Id = 5, Title = "Roast Chicken", Nutrition = new NutritionInfo { ProteinG = 20.9 } },
            new Recipe { Id = 6, Title = "Herbal Tea", Nutrition = new NutritionInfo { ProteinG = 0 } }
        };

        return new RecipeManager(recipes);
    }
}
