using System;
using System.Collections.Generic;
using GameAI.Core.FeatureRuntime;

namespace GameAI.Core.FeatureRuntime.Generated
{
    public static class FeatureCatalog
    {
        private static readonly Dictionary<string, Func<IFeatureModule>> Factories =
            new Dictionary<string, Func<IFeatureModule>>(StringComparer.Ordinal)
            {
                // GAMEAI_FEATURE_CATALOG_BEGIN
                { "DemoFeature", () => new GameAI.Features.DemoFeature.DemoFeature() },
                // GAMEAI_FEATURE_CATALOG_END
            };

        public static bool TryCreate(string id, out IFeatureModule module)
        {
            if (string.IsNullOrEmpty(id))
            {
                module = null;
                return false;
            }

            if (Factories.TryGetValue(id, out var factory))
            {
                module = factory();
                return true;
            }

            module = null;
            return false;
        }
    }
}
