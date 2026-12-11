using ColossalFramework;

namespace ShadowCascadeFit
{
    internal static class Options
    {
        const string FileName = "ShadowCascadeFit";

        public static SavedBool Enabled;
        public static SavedBool ForceFourCascades;
        public static SavedFloat Reach;

        public static void Init()
        {
            if (Enabled != null) return;

            if (GameSettings.FindSettingsFileByName(FileName) == null)
                GameSettings.AddSettingsFile(new SettingsFile[] { new SettingsFile { fileName = FileName } });

            Enabled = new SavedBool("enabled", FileName, true, true);
            ForceFourCascades = new SavedBool("forceFour", FileName, false, true);
            Reach = new SavedFloat("reach", FileName, 1f, true);
        }
    }
}
