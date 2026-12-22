using MelonLoader;
using UnityEngine;

namespace InvertedMouse
{
    public static class BuildInfo
    {
        public const string Name = "Inverted Mouse Mod";
        public const string Description = "Adds an option to invert mouse in both X and Y axes";
        public const string Author = "jollyname";
        public const string Company = null;
        public const string Version = "1.1.0";
        public const string DownloadLink = null;
    }

    public class InvertedMouse : MelonMod
    {
        const float ScanInterval = 2f;
        float _nextScan;

        public override void OnInitializeMelon()
        {
            Settings.Init();   
        }

        public override void OnUpdate()
        {
            if (InputInverter.AllApplied) return;

            if (Time.unscaledTime < _nextScan) return;

            _nextScan = Time.unscaledTime + ScanInterval;
            InputInverter.Apply();
        }
    }
}