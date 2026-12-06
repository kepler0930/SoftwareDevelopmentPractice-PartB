# Recipe Management System

C# console application for Software Development Practice. Part B adds recipe
search, a protein report and favourites to the Part A recipe manager.

## Build and run

Requires the .NET 10 SDK. Run these commands from the project root:

```bash
dotnet build
dotnet test
dotnet run --project RecipeManagement.Application -- data/recipes.json
```

Use an interactive terminal. Menu options 15 and 16 search by title and
ingredient. Option 17 shows the recipes with the most protein. Options 18
to 21 manage saved recipes.

## Tests

xUnit tests cover the Part A collections, the new Part B features and the
workflow from finding a recipe through removing it from favourites.

[Part B design notes](Design.md)
