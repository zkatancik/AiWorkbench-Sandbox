using GameAI.Core.FeatureRuntime.Ports;

namespace GameAI.Core.FeatureRuntime
{
    public sealed class FeatureContext
    {
        public IInputPort Input { get; }
        public IUiPort Ui { get; }

        public FeatureContext(IInputPort input = null, IUiPort ui = null)
        {
            Input = input ?? NullInputPort.Instance;
            Ui = ui ?? NullUiPort.Instance;
        }
    }
}
