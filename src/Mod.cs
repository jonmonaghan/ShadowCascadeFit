using ICities;

namespace ShadowCascadeFit
{
    public class Mod : IUserMod
    {
        public string Name => "Shadow Cascade Fit";
        public string Description => "Sharper sun shadows where you are looking: the shadow cascades follow the zoom. Takes priority over Render It.";

        public void OnEnabled() { Options.Init(); }

        public void OnDisabled() { CascadeHolder.Stop(); }

        public void OnSettingsUI(UIHelperBase helper)
        {
            Options.Init();
            UIHelperBase group = helper.AddGroup("Shadow Cascade Fit");

            group.AddCheckbox("Fit the sun's shadow cascades to the zoom", Options.Enabled.value,
                v => Options.Enabled.value = v);

            group.AddCheckbox("Force four cascades (the fit needs them; costs a little performance if the game uses fewer)",
                Options.ForceFourCascades.value, v => Options.ForceFourCascades.value = v);

            group.AddSlider("First cascade reach (x distance to focus; 1 = ends at the focus)",
                0.5f, 2f, 0.1f, Options.Reach.value, v => Options.Reach.value = v);
        }
    }

    public class Loading : LoadingExtensionBase
    {
        public override void OnLevelLoaded(LoadMode mode) { Options.Init(); CascadeHolder.Start(); }

        public override void OnLevelUnloading() { CascadeHolder.Stop(); }
    }
}
