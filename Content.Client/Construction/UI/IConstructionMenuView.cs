using Content.Client.UserInterface.Controls;
using Content.Shared.Construction;
using Content.Client.Construction.UI.DTO;
using Content.Shared.Construction.Conditions;
using Content.Shared.Construction.Prototypes;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;
using System.Collections.Immutable;

namespace Content.Client.Construction.UI;


/// <summary>
/// "Base" interface for crafting & building. I mean, they both has catalog, search and more other.
/// </summary>
public interface IConstructionMenuView : IDisposable
{
    // I use Category & RecipeInfo as ids instead raw strings 
    // just for readabillity. It's equals to "Category.Id" & "RecipeInfo.Id"

    #region Categories
    void SetCategories(IEnumerable<Category> categories);

    /// <summary>
    /// Called when some category is selected
    /// </summary>
    /// <remarks>
    /// <para>
    /// <see langword="null"/> means "All" category.
    /// </para>
    /// <para>
    /// Favorites can be displayed as category, but handled by other event:
    /// <see cref="FavoritesSelected"/>
    /// </para>
    /// </remarks>
    event Action<Category?>? CategorySelected;
    event Action? FavoritesIsSelected;
    event Action? HistoryIsSelected;
    #endregion

    #region Recipes
    void SetRecipes(IEnumerable<RecipeInfo> recipes);
    event Action<string>? SearchTextUpdated;
    /// <summary>
    /// <see cref="CurrentSelectedRecipe"/> is this <see cref="RecipeInfo"/> now.
    /// </summary>
    event Action<RecipeInfo>? RecipeSelected;
    /// <summary>
    /// Current recipe de-selected by any reason, but is not select other recipe:
    /// second click to recipe btn, close recipe info window — any reason, but not re-select.
    /// <see cref="CurrentSelectedRecipe"/> is <see langword="null"/> now. Deselected recipe
    /// given as arg.
    /// </summary>
    event Action<RecipeInfo>? RecipeDeselected;
    RecipeInfo? CurrentSelectedRecipe { get; }

    /// <summary>
    /// Sets extra info about current recipe to info-panel.
    /// </summary>
    void ShowRecipeInfo(RecipeFullInfo info);

    event Action<RecipeInfo>? RecipeFavorited;
    event Action<RecipeInfo>? RecipeUnfavorited;

    /// <summary>
    /// Update recipe is favorite.
    /// </summary>
    /// <param name="recipe">Needs for internal check.</param>
    /// <param name="isFavorite"></param>
    void UpdateRecipeIsFavorite(RecipeInfo recipe, bool isFavorite);

    /// <summary>
    /// Set previous recipe (from history) is requested
    /// </summary>
    event Action? SetPreviousRecipeRequested;

    /// <summary>
    /// Set next recipe from history is requested
    /// </summary>
    event Action? SetNextRecipeRequested;

    /// <summary>
    /// Set given recipe to <see cref="CurrentSelectedRecipe"/>, raise
    /// <see cref="RecipeSelected"/> event.
    /// </summary>
    /// <param name="recipe">RecipeInfo to set</param>
    /// <param name="categoryToOpen">Category what will be opened</param>
    void SelectRecipe(RecipeInfo recipe, Category categoryToOpen);

    /// <summary>
    /// Give info about previous recipe in the history.
    /// For show icon-button, for example.
    /// </summary>
    /// <param name="prevRecipe"></param>
    void SetPreviousRecipeDisplay(RecipeInfo prevRecipe);
#endregion

    #region Window controlling
    //event Action? OnClose;
    //event Action? OnOpen;

    void Close();

    void Open();
    #endregion
}
