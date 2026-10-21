using Content.Shared.Examine;

namespace Content.Shared.Construction.Steps
{
    [Serializable]
    [ImplicitDataDefinitionForInheritors]
    public abstract partial class ConstructionGraphStep
    {
        [DataField("completed", serverOnly: true)] private IGraphAction[] _completed = Array.Empty<IGraphAction>();

        [DataField("doAfter")] public float DoAfter { get; private set; }

        public IReadOnlyList<IGraphAction> Completed => _completed;

        public abstract void DoExamine(ExaminedEvent examinedEvent);

        [Obsolete($"Use {nameof(GenerateGuideStepInfo)} instead")]
        public abstract ConstructionGuideEntry GenerateGuideEntry();

        public virtual ConstructionGuideStepInfo? GenerateGuideStepInfo()
        {
#pragma warning disable CS0618
            var entry = GenerateGuideEntry();
#pragma warning restore CS0618
            return ConstructionGuideStepInfo.FromEntry(entry);
        }
    }
}
