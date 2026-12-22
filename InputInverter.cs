using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InvertedMouse
{
    internal static class InputInverter
    {
        // Original processors per binding, so we never stack processors twice
        static readonly Dictionary<Guid, string> _original = new Dictionary<Guid, string>();

        static readonly HashSet<string> LookActions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Walking/Look",
            "Piloting/ChangeDirection"
        };

        static readonly HashSet<string> _done = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public static bool AllApplied => _done.Count == LookActions.Count;

        public static void Apply()
        {
            // Build the string once
            string invert = BuildInvertString();

            foreach (var asset in Resources.FindObjectsOfTypeAll<InputActionAsset>())
            {
                foreach (var map in asset.actionMaps)
                {
                    foreach (var action in map.actions)
                    {
                        string key = map.name + "/" + action.name;
                        if (!LookActions.Contains(key)) continue;

                        bool found = false;
                        for (int i = 0; i < action.bindings.Count; i++)
                        {
                            var binding = action.bindings[i];
                            if (binding.isComposite) continue; // Ig
                            // If it ends with "/delta", it's a pointer action
                            if (!binding.effectivePath.EndsWith("/delta")) continue;

                            ApplyToBinding(action, i, binding, invert);
                            found = true;
                        }

                        if (found) _done.Add(key);
                    }
                }
            }
        }

        static void ApplyToBinding(InputAction action, int index, InputBinding binding, string invert)
        {
            // Remember the original processors
            if (!_original.TryGetValue(binding.id, out var orig))
                _original[binding.id] = orig = binding.effectiveProcessors ?? "";

            string combined = string.Join(";", new[] { orig, invert }.Where(s => !string.IsNullOrEmpty(s)));
            if (combined == (binding.effectiveProcessors ?? "")) return;

            // Overrides REPLACE path, interactions and processors
            action.ApplyBindingOverride(index, new InputBinding
            {
                overridePath = binding.overridePath,
                overrideInteractions = binding.overrideInteractions,
                overrideProcessors = combined
            });
        }

        static string BuildInvertString()
        {
            bool x = Settings.InvertX.Value, y = Settings.InvertY.Value;
            if (!x && !y) 
                return "";

            return $"invertVector2(invertX={x.ToString().ToLower()},invertY={y.ToString().ToLower()})";
        }
    }
}
