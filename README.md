# Recipe Management System

C# console application for Software Development Practice. Part B starts from
the completed Part A project.
It supports a recipe catalogue, shopping list, cooking plan, removal history
and cooking instructions using the five required collections.

## Build and run

Requires the .NET 10 SDK. Run these commands from the project root:

```bash
dotnet build
dotnet test
dotnet run --project RecipeManagement.Application -- data/recipes.json
```

Use an interactive terminal to run the console menu.

## Tests

The 90 Part A xUnit tests pass, covering the five collections and component interactions.

Part B menu options 15 and 16 search by title and ingredient.
Option 17 lists the recipes with the most protein.
Options 18 to 21 add, remove, list and check saved recipes.
