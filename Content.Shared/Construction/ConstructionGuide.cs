using Content.Shared.Construction.Steps;
using Robust.Shared.Serialization;
using Robust.Shared.Utility;
using System.Linq;
using System.Runtime.InteropServices;

namespace Content.Shared.Construction;

/// <summary>
/// A set of instructions on how to construct (or deconstruct) something.
/// </summary>
[Serializable, NetSerializable]
public sealed class ConstructionGuide(IReadOnlyList<ConstructionGuideEntry> entries)
{
    /// <summary>
    /// The set of entries (a step or a condition) describing how to build this.
    /// </summary>
    public readonly IReadOnlyList<ConstructionGuideEntry> Entries = entries;
}

/// <summary>
/// An individual entry in a set of instructions to build something.
/// May represent a condition ("the tile this is on must be empty"),
/// or an action ("add 2 steel sheets").
/// </summary>
[Serializable, NetSerializable]
public sealed class ConstructionGuideEntry
{
    public IReadOnlyList<ConstructionGuideStepInfo> Steps { get; }
    public IReadOnlyList<ConstructionGuideConditionInfo> Conditions { get; }

    public ConstructionGuideEntry(
        IEnumerable<ConstructionGuideStepInfo> steps,
        IEnumerable<ConstructionGuideConditionInfo> conditions)
    {
        Steps = Enumerable.ToArray(steps);
        Conditions = Enumerable.ToArray(conditions);
    }

    #region legacy
    [Obsolete] public ConstructionGuideEntry() : this([], []) { }

    /// <summary>
    /// The number to display with this entry.
    /// Normally 1-indexed.
    /// </summary>
    [Obsolete] public int? EntryNumber { get; set; } = null;

    /// <summary>
    /// The number of spaces to prefix this text with.
    /// </summary>
    [Obsolete] public int Padding { get; set; } = 0;

    /// <summary>
    /// The localization ID of the string to print out for this entry.
    /// </summary>
    [Obsolete] public LocId Localization { get; set; } = string.Empty;

    /// <summary>
    /// A set of arbitrary key/value data relating to this entry.
    /// </summary>
    [Obsolete] public (string, object)[]? Arguments { get; set; } = null;

    /// <summary>
    /// An optional sprite to represent this entry.
    /// </summary>
    [Obsolete] public SpriteSpecifier? Icon { get; set; } = null;

    /// <summary>
    /// Returns true if this entry contains no actual information.
    /// </summary>
    [Obsolete]
    public bool Empty()
    {
        return EntryNumber == null
            && Padding == 0
            && Localization == string.Empty
            && Arguments == null
            && Icon == null;
    }
    #endregion
}

[Serializable, NetSerializable]
public readonly struct ConstructionGuideStepInfo
{
    /// <summary>
    /// Can have several icons, like if it is <see cref="MaterialConstructionGraphStep"/>
    /// with defined <c>Wood: 4</c>, <c>Steel: 2</c>.
    /// </summary>
    public SpriteSpecifier? Icon { get; init; }
    public required LocId DescriptionLoc { get; init; }
    public IReadOnlyList<(string, object)>? DescriptionArgs { get; init; }

    public string GetDescription(
        ILocalizationManager loc,
        IReadOnlyList<(string, object)>? extraArgs = null)
    {
        return loc.GetString(DescriptionLoc, [.. DescriptionArgs ?? [], .. extraArgs ?? []]);
    }

    /// <summary>For back-support</summary>
    /// <returns>
    ///     Return new <see cref="ConstructionGuideStepInfo"/> created from
    ///     <see cref="ConstructionGuideEntry"/>
    ///     (like DescriptionLoc = entry.Localization).
    /// </returns>
    internal static ConstructionGuideStepInfo? FromEntry(ConstructionGuideEntry? entry)
    {
        if (entry is null)
            return null;

        return new()
        {
#pragma warning disable CS0618
            Icon = entry.Icon,
            DescriptionLoc = entry.Localization,
            DescriptionArgs = entry.Arguments
#pragma warning restore CS0618
        };
    }
}


[Serializable, NetSerializable]
public readonly struct ConstructionGuideConditionInfo
{
    public SpriteSpecifier? Icon { get; init; }

    public required LocId DescriptionLoc { get; init; }
    public IReadOnlyList<(string, object)>? DescriptionArgs { get; init; }

    public string GetDescription(
        ILocalizationManager loc,
        IReadOnlyList<(string, object)>? extraArgs = null)
    {
        return loc.GetString(DescriptionLoc, [.. DescriptionArgs ?? [], .. extraArgs ?? []]);
    }

    /// <summary>For back-support</summary>
    /// <returns>
    ///     Return new <see cref="ConstructionGuideConditionInfo"/> created from
    ///     <see cref="ConstructionGuideEntry"/>
    ///     (like <code>DescriptionLoc = entry.Localization</code>).
    /// </returns>
    internal static ConstructionGuideConditionInfo? FromEntry(ConstructionGuideEntry? entry)
    {
        if (entry is null)
            return null;

        return new()
        {
#pragma warning disable CS0618
            Icon = entry.Icon,
            DescriptionLoc = entry.Localization,
            DescriptionArgs = entry.Arguments
#pragma warning restore CS0618
        };
    }
}
