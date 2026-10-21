using Content.Client.UserInterface.Controls;
using Content.Shared.Construction;
using Content.Client.Construction.UI.DTO;
using Content.Shared.Construction.Conditions;
using Content.Shared.Construction.Prototypes;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;
using System.Collections.Immutable;


namespace Content.Client.Construction.UI.Building;


// TEMPOARY HERE //
public enum Tool : byte
{
    Erase,
    Pipette,
}

/// <summary>
/// This is the interface for a UI View of the construction window. The point of it is to abstract away the actual
/// UI controls and just provide higher level operations on the entire window. This View is completely passive and
/// just raises events to the outside world. This class is controlled by the <see cref="LegacyConstructionMenuPresenter"/>.
/// </summary>
public interface IBuildingMenuView : IConstructionMenuView
{
    #region Tools
    event Action<Tool>? ToolSelected;
    event Action? ClearAllGhostsRequested;
    event Action? RotateClockwiseRequested;
    event Action? RotateCounterClockwiseRequested;
    #endregion
}
