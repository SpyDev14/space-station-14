using Robust.Shared.Map;

namespace Content.Shared.Construction.Conditions
{
    public interface IConstructionCondition
    {
        [Obsolete($"Use {nameof(GenerateGuideCondifionInfo)} instead")]
        ConstructionGuideEntry? GenerateGuideEntry();
        ConstructionGuideConditionInfo? GenerateGuideCondifionInfo()
        {
#pragma warning disable CS0618
            var entry = GenerateGuideEntry();
#pragma warning restore CS0618
            return ConstructionGuideConditionInfo.FromEntry(entry);
        }
        bool Condition(EntityUid user, EntityCoordinates location, Direction direction);
    }
}
