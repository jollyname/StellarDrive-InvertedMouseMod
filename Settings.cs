using MelonLoader;

namespace InvertedMouse
{
    internal static class Settings
    {
        public static MelonPreferences_Entry<bool> InvertX;
        public static MelonPreferences_Entry<bool> InvertY;

        public static void Init()
        {
            // cat :)
            var cat = MelonPreferences.CreateCategory("InvertedMouse");
            InvertX = cat.CreateEntry("InvertX", false, "Invert mouse X");
            InvertY = cat.CreateEntry("InvertY", false, "Invert mouse Y");
        }
    }
}
