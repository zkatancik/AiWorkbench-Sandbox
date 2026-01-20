namespace GameAI.Core.FeatureRuntime.Ports
{
    public sealed class NullInputPort : IInputPort
    {
        public static readonly NullInputPort Instance = new NullInputPort();

        private NullInputPort()
        {
        }
    }
}
