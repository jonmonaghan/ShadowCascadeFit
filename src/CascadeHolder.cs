using UnityEngine;

namespace ShadowCascadeFit
{
    /// <summary>
    /// Applies <see cref="CascadeFit"/> to QualitySettings.shadowCascade4Split.
    ///
    /// Why Camera.onPreCull: Render It, the game and other lighting mods write quality settings from
    /// their own Update/LateUpdate code or Harmony patches. onPreCull fires after every one of those,
    /// right before the main camera is rendered, so the value written here is the one drawn.
    /// Whatever split someone else wrote last is treated as the baseline and fitted, not fought.
    /// </summary>
    internal static class CascadeHolder
    {
        static bool hooked;
        static bool held;
        static Vector3 baseline;     // the split as everyone else left it
        static Vector3 written;      // the split this mod last set
        static bool forced;
        static int cascadesBefore;
        static CameraController controller;

        public static void Start()
        {
            if (hooked) return;
            hooked = true;
            Camera.onPreCull += OnPreCull;
        }

        public static void Stop()
        {
            if (!hooked) return;
            hooked = false;
            Camera.onPreCull -= OnPreCull;
            Release();
            controller = null;
        }

        static void OnPreCull(Camera cam)
        {
            if (cam == null || cam != Camera.main) return;   // other cameras: leave alone

            if (!Options.Enabled.value) { Release(); return; }

            if (Options.ForceFourCascades.value && QualitySettings.shadowCascades != 4)
            {
                if (!forced) { forced = true; cascadesBefore = QualitySettings.shadowCascades; }
                QualitySettings.shadowCascades = 4;
            }

            if (QualitySettings.shadowCascades != 4) { Release(); return; }   // the 4-way split is unused

            if (controller == null)
                controller = Object.FindObjectOfType<CameraController>();
            if (controller == null || !controller.enabled) { Release(); return; }

            Vector3 now = QualitySettings.shadowCascade4Split;
            if (!held)
            {
                held = true;
                baseline = now;
                Debug.Log("[ShadowCascadeFit] Fitting the sun's cascades to the zoom (baseline split "
                          + now.x.ToString("F3") + "/" + now.y.ToString("F3") + "/" + now.z.ToString("F3") + ")");
            }
            else if (now != written)
            {
                baseline = now;      // someone else wrote a split; use theirs as the baseline
            }

            float focus = Vector3.Distance(cam.transform.position, controller.m_currentPosition);
            float reach = Mathf.Clamp(Options.Reach.value, 0.25f, 4f);
            Vector3 split = CascadeFit.Split(baseline, focus, QualitySettings.shadowDistance, reach);

            if (split != now)
                QualitySettings.shadowCascade4Split = split;
            written = split;
        }

        static void Release()
        {
            if (held)
            {
                held = false;
                if (QualitySettings.shadowCascade4Split == written)
                    QualitySettings.shadowCascade4Split = baseline;
                Debug.Log("[ShadowCascadeFit] Cascades released.");
            }
            if (forced)
            {
                forced = false;
                QualitySettings.shadowCascades = cascadesBefore;
            }
        }
    }
}
