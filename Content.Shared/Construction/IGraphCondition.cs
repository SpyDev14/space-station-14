using Content.Shared.Examine;

namespace Content.Shared.Construction
{
    [ImplicitDataDefinitionForInheritors]
    public partial interface IGraphCondition
    {
        bool Condition(EntityUid uid, IEntityManager entityManager);
        bool DoExamine(ExaminedEvent args);

        [Obsolete($"Use {nameof(GenerateGuideCondifionInfo)} instead")]
        IEnumerable<ConstructionGuideEntry> GenerateGuideEntry();
        IEnumerable<ConstructionGuideConditionInfo> GenerateGuideCondifionInfo()
        {
#pragma warning disable CS0618
            foreach (var entry in GenerateGuideEntry())
#pragma warning restore CS0618
            {
                var condInfo = ConstructionGuideConditionInfo.FromEntry(entry);
                if (condInfo.HasValue)
                    yield return condInfo.Value;
            }
        }
    }
}
