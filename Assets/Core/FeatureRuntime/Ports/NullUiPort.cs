namespace GameAI.Core.FeatureRuntime.Ports
{
    public sealed class NullUiPort : IUiPort
    {
        public static readonly NullUiPort Instance = new NullUiPort();

        private NullUiPort()
        {
        }
    }
}
