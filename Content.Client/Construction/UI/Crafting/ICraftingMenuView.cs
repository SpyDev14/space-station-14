using Content.Client.Construction.UI.DTO;


namespace Content.Client.Construction.UI.Crafting;


public interface ICraftingMenuView : IConstructionMenuView
{
    event Action<RecipeInfo>? CraftItemRequested;
}
