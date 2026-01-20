using System.Collections.Generic;
using UnityEngine;
using GameAI.Core.FeatureRuntime.Generated;

namespace GameAI.Core.FeatureRuntime
{
    public sealed class FeatureHost : MonoBehaviour
    {
        [SerializeField]
        private List<string> enabledFeatureIds = new List<string>();

        private readonly List<IFeatureModule> activeModules = new List<IFeatureModule>();
        private FeatureContext context;
        private bool isActive;

        private void OnEnable()
        {
            if (isActive)
            {
                return;
            }

            context = new FeatureContext();
            EnableConfiguredFeatures();
            isActive = true;
        }

        private void OnDisable()
        {
            DisableActiveFeatures();
        }

        private void OnDestroy()
        {
            DisableActiveFeatures();
        }

        private void EnableConfiguredFeatures()
        {
            activeModules.Clear();

            foreach (var id in enabledFeatureIds)
            {
                if (string.IsNullOrEmpty(id))
                {
                    continue;
                }

                if (FeatureCatalog.TryCreate(id, out var module))
                {
                    module.Enable(context);
                    activeModules.Add(module);
                    Debug.Log($"Feature enabled: {module.Id}", this);
                }
                else
                {
                    Debug.LogWarning($"Feature id not found: {id}", this);
                }
            }
        }

        private void DisableActiveFeatures()
        {
            if (!isActive && activeModules.Count == 0)
            {
                return;
            }

            for (int i = 0; i < activeModules.Count; i++)
            {
                var module = activeModules[i];
                module.Disable(context);
                Debug.Log($"Feature disabled: {module.Id}", this);
            }

            activeModules.Clear();
            isActive = false;
        }
    }
}
