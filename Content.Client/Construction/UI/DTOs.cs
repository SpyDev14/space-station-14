using Content.Shared.Construction;
using Content.Shared.Construction.Prototypes;
using Robust.Shared.Prototypes;
using Robust.Shared.RichText;

namespace Content.Client.Construction.UI.DTO;


// All this stuff represent buldings & items


/// <summary>
/// Data about category what needs for show
/// </summary>
/// <param name="Id">
///     Unique ID for work middle presenter and view.
///     Equals to LocId for <paramref name="Name"/>, but you use as it is forbidden.
/// </param>
/// <param name="Name">Localed displayed name</param>
public readonly record struct Category(
    string Id,
    string Name
);

/// <summary>
/// Main info about recipe, what needs for showing it in list.
/// <paramref name="Name"/> and <paramref name="Description"/>
/// also used in info panel.
/// </summary>
/// <param name="Id">
///     Unique ID for work middle presenter and view.
///     Equals to <see cref="ConstructionPrototype.ID"/>, but you use as it is forbidden.
/// </param>
/// <param name="Name">Displayed name locale key</param>
/// <param name="Description">Displayed desc loc key</param>
/// <param name="EntityProtoId">Entity prototype for show icon</param>
public readonly record struct RecipeInfo(
    string Id,
    string Name,
    string Description,
    EntProtoId EntityProtoId
);

/// <summary>
/// Extra info for show recipe in information panel.
/// Complements <see cref="RecipeInfo"/>.
/// </summary>
public readonly record struct RecipeExtraInfo(
    ConstructionGuide ConstructionGuide,
    bool IsFavorited
);


public readonly struct RecipeFullInfo(RecipeInfo mainInfo, RecipeExtraInfo extraInfo)
{
    public string Id => mainInfo.Id;
    public string Name => mainInfo.Name;
    public string Description => mainInfo.Description;
    public EntProtoId EntityProtoId => mainInfo.EntityProtoId;
    public ConstructionGuide ConstructionGuide => extraInfo.ConstructionGuide;
    public bool IsFavorited => extraInfo.IsFavorited;
}
