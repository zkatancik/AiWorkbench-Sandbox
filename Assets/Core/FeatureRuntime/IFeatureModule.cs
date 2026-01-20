namespace GameAI.Core.FeatureRuntime
{
    public interface IFeatureModule
    {
        string Id { get; }

        void Enable(FeatureContext context);

        void Disable(FeatureContext context);
    }
}
