using RecipeManagement.Core;

namespace RecipeManagement.Tests;

[Trait("Part", "B")]
[Trait("Feature", "SavedRecipes")]
public sealed class SavedRecipeTests
{
    [Fact]
    public void GetSavedRecipes_InitiallyReturnsEmptyList()
    {
        IRecipeManager manager = CreateManager();

        Assert.Empty(manager.GetSavedRecipes());
        Assert.False(manager.IsRecipeSaved(1));
    }

    [Fact]
    public void AddSavedRecipe_SavesExistingRecipeOnlyOnce()
    {
        IRecipeManager manager = CreateManager();

        Assert.True(manager.AddSavedRecipe(1));
        Assert.False(manager.AddSavedRecipe(1));
        Assert.True(manager.IsRecipeSaved(1));
        Assert.Equal(new[] { 1 }, manager.GetSavedRecipes());
    }

    [Fact]
    public void AddSavedRecipe_RejectsMissingRecipe()
    {
        IRecipeManager manager = CreateManager();

        Assert.False(manager.AddSavedRecipe(99));
        Assert.False(manager.IsRecipeSaved(99));
        Assert.Empty(manager.GetSavedRecipes());
    }

    [Fact]
    public void RemoveSavedRecipe_RemovesOnlyTheRequestedFavourite()
    {
        IRecipeManager manager = CreateManager();
        Assert.True(manager.AddSavedRecipe(1));
        Assert.True(manager.AddSavedRecipe(2));

        Assert.True(manager.RemoveSavedRecipe(1));
        Assert.False(manager.RemoveSavedRecipe(1));
        Assert.False(manager.IsRecipeSaved(1));
        Assert.True(manager.IsRecipeSaved(2));
        Assert.Equal(new[] { 2 }, manager.GetSavedRecipes());
        Assert.NotNull(manager.FindRecipe(1));
    }

    [Fact]
    public void GetSavedRecipes_ReturnsACopyOfTheSavedIds()
    {
        IRecipeManager manager = CreateManager();
        Assert.True(manager.AddSavedRecipe(1));

        IReadOnlyList<int> saved = manager.GetSavedRecipes();
        Assert.True(manager.RemoveSavedRecipe(1));
        Assert.True(manager.AddSavedRecipe(2));

        Assert.Equal(new[] { 1 }, saved);
        Assert.Equal(new[] { 2 }, manager.GetSavedRecipes());
    }

    private static IRecipeManager CreateManager()
    {
        Recipe[] recipes =
        {
            new Recipe { Id = 1, Title = "Apple Salad" },
            new Recipe { Id = 2, Title = "Lentil Soup" }
        };

        return new RecipeManager(recipes);
    }
}
