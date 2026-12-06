# Design

## 1. Saved recipe collection

Saved recipes use a `HashSet<int>` of recipe IDs. `Add` returns `false` for an
ID that is already saved. `Contains` checks whether an ID is saved, and
`Remove` removes it by ID. The set suits this feature because IDs must be
unique and their order does not matter. `GetSavedRecipes` returns a list
copy of the IDs.

## 2. Integration

The Part B searches and protein report query the recipe dictionary already
managed by `RecipeManager` in Part A. Adding a favourite checks the same
dictionary for the recipe ID. Removing a favourite leaves the recipe in
the catalogue.

## 3. Basic complexity

| Operation | Structure | Expected complexity | Reason |
| --- | --- | --- | --- |
| Lookup recipe by ID | `Dictionary<int, Recipe>` | Average O(1) | The dictionary looks up the ID by its hash. |
| Traverse cooking plan | `LinkedList<int>` | O(n) | It visits each of the n planned recipes. |
| Complete next instruction | `Queue<string>` | O(1) | `Dequeue` removes the item at the front. |
| LINQ title or ingredient search | Dictionary values | O(n) recipe visits | The search checks up to n recipes. An ingredient search also checks each recipe's ingredient lines until one matches. |
| Check whether a recipe is saved | `HashSet<int>` | Average O(1) | `Contains` finds the ID using its hash. |
| Add a saved recipe | Dictionary and `HashSet<int>` | Average O(1) amortized | Both checks use the ID's hash. An addition may occasionally resize the set. |
| Remove a saved recipe | `HashSet<int>` | Average O(1) | `Remove` locates the ID by its hash. |
