using System;
using System.Collections.Generic;
using System.Linq;

namespace RecipeManagement.Core;

/// <summary>
/// Implement this class using the five Part A collections as private fields:
/// Dictionary&lt;int, Recipe&gt;, List&lt;string&gt;, LinkedList&lt;int&gt;,
/// Stack&lt;int&gt; and Queue&lt;string&gt;.
/// </summary>
public sealed class RecipeManager : IRecipeManager
{
    private readonly Dictionary<int, Recipe> _recipes = new Dictionary<int, Recipe>();
    private readonly List<string> _shoppingList = new List<string>();
    private readonly LinkedList<int> _cookingPlan = new LinkedList<int>();
    private readonly Stack<int> _removedRecipes = new Stack<int>();
    private readonly Queue<string> _instructions = new Queue<string>();
    private readonly HashSet<int> _savedRecipeIds = new HashSet<int>();

    public RecipeManager(IEnumerable<Recipe> recipes)
    {
        if (recipes == null)
        {
            throw new ArgumentNullException(nameof(recipes));
        }

        foreach (Recipe recipe in recipes)
        {
            if (recipe == null)
            {
                throw new ArgumentException("Recipes cannot contain null entries.", nameof(recipes));
            }

            bool added = AddRecipe(recipe);
            if (!added)
            {
                throw new ArgumentException(
                    "Recipes must have positive, unique IDs and non-blank titles.",
                    nameof(recipes));
            }
        }
    }

    public int RecipeCount
    {
        get { return _recipes.Count; }
    }

    public int ShoppingItemCount
    {
        get { return _shoppingList.Count; }
    }

    public int CookingPlanCount
    {
        get { return _cookingPlan.Count; }
    }

    public int PendingInstructionCount
    {
        get { return _instructions.Count; }
    }

    public int RemovedRecipeCount
    {
        get { return _removedRecipes.Count; }
    }

    public bool AddRecipe(Recipe recipe)
    {
        if (recipe == null)
        {
            throw new ArgumentNullException(nameof(recipe));
        }

        if (recipe.Id <= 0 || string.IsNullOrWhiteSpace(recipe.Title))
        {
            return false;
        }

        if (_recipes.ContainsKey(recipe.Id))
        {
            return false;
        }

        _recipes.Add(recipe.Id, recipe);
        return true;
    }

    public Recipe? FindRecipe(int recipeId)
    {
        if (_recipes.ContainsKey(recipeId))
        {
            return _recipes[recipeId];
        }

        return null;
    }

    public bool RemoveRecipe(int recipeId)
    {
        if (!_recipes.ContainsKey(recipeId))
        {
            return false;
        }

        if (_cookingPlan.Contains(recipeId))
        {
            return false;
        }

        _recipes.Remove(recipeId);
        return true;
    }

    public int AddIngredientsToShoppingList(int recipeId)
    {
        Recipe? recipe = FindRecipe(recipeId);
        if (recipe == null)
        {
            return 0;
        }

        foreach (string ingredient in recipe.Ingredients)
        {
            _shoppingList.Add(ingredient);
        }

        return recipe.Ingredients.Count;
    }

    public IReadOnlyList<string> GetShoppingList()
    {
        // Return a copy so callers cannot change the internal shopping list.
        List<string> copy = new List<string>();
        foreach (string ingredient in _shoppingList)
        {
            copy.Add(ingredient);
        }

        return copy;
    }

    public void ClearShoppingList()
    {
        _shoppingList.Clear();
    }

    public bool AddRecipeToCookingPlan(int recipeId)
    {
        if (!_recipes.ContainsKey(recipeId))
        {
            return false;
        }

        if (_cookingPlan.Contains(recipeId))
        {
            return false;
        }

        _cookingPlan.AddLast(recipeId);
        return true;
    }

    public bool RemoveRecipeFromCookingPlan(int recipeId)
    {
        bool removed = _cookingPlan.Remove(recipeId);
        if (!removed)
        {
            return false;
        }

        _removedRecipes.Push(recipeId);
        return true;
    }

    public bool RestoreLastRemovedRecipe()
    {
        if (_removedRecipes.Count == 0)
        {
            return false;
        }

        // Each restore attempt removes exactly one entry from the history.
        int recipeId = _removedRecipes.Pop();
        return AddRecipeToCookingPlan(recipeId);
    }

    public int? PeekLastRemovedRecipe()
    {
        if (_removedRecipes.Count == 0)
        {
            return null;
        }

        return _removedRecipes.Peek();
    }

    public IReadOnlyList<int> GetCookingPlan()
    {
        List<int> copy = new List<int>();
        foreach (int recipeId in _cookingPlan)
        {
            copy.Add(recipeId);
        }

        return copy;
    }

    public bool StartCooking(int recipeId)
    {
        Recipe? recipe = FindRecipe(recipeId);
        if (recipe == null || recipe.Instructions.Count == 0)
        {
            return false;
        }

        _instructions.Clear();
        foreach (string instruction in recipe.Instructions)
        {
            _instructions.Enqueue(instruction);
        }

        return true;
    }

    public string? PeekNextInstruction()
    {
        if (_instructions.Count == 0)
        {
            return null;
        }

        return _instructions.Peek();
    }

    public string? CompleteNextInstruction()
    {
        if (_instructions.Count == 0)
        {
            return null;
        }

        return _instructions.Dequeue();
    }

    public IReadOnlyList<Recipe> SearchByTitle(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return _recipes.Values.ToList();
        }

        return _recipes.Values
            .Where(recipe => recipe.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public IReadOnlyList<Recipe> SearchByIngredient(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return _recipes.Values.ToList();
        }

        return _recipes.Values
            .Where(recipe => recipe.Ingredients.Any(ingredient =>
                ingredient.Contains(searchText, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    public IReadOnlyList<Recipe> GetHighestProteinRecipes(int count)
    {
        if (count <= 0)
        {
            return Array.Empty<Recipe>();
        }

        return _recipes.Values
            .Where(recipe => recipe.Nutrition?.ProteinG != null)
            .OrderByDescending(recipe => recipe.Nutrition?.ProteinG)
            .Take(count)
            .ToList();
    }

    public bool AddSavedRecipe(int recipeId)
    {
        if (!_recipes.ContainsKey(recipeId))
        {
            return false;
        }

        return _savedRecipeIds.Add(recipeId);
    }

    public bool RemoveSavedRecipe(int recipeId)
    {
        return _savedRecipeIds.Remove(recipeId);
    }

    public bool IsRecipeSaved(int recipeId)
    {
        return _savedRecipeIds.Contains(recipeId);
    }

    public IReadOnlyList<int> GetSavedRecipes()
    {
        return _savedRecipeIds.ToList();
    }
}
