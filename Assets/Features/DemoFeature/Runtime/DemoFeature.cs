using UnityEngine;
using GameAI.Core.FeatureRuntime;

namespace GameAI.Features.DemoFeature
{
    public sealed class DemoFeature : IFeatureModule
    {
        public string Id => "DemoFeature";

        public void Enable(FeatureContext context)
        {
            Debug.Log("DemoFeature Enable");
        }

        public void Disable(FeatureContext context)
        {
            Debug.Log("DemoFeature Disable");
        }
    }
}
