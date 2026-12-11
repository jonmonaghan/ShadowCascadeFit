using UnityEngine;

namespace ShadowCascadeFit
{
    /// <summary>
    /// Pure math: where the sun's four shadow cascades should end for a given zoom.
    ///
    /// The game's split puts the first cascade a fixed share of the shadow distance out (about
    /// 134 m of 2 km), however close the camera is. Zoomed in on a street that wastes the sharpest
    /// shadow-map texels on ground the player is not looking at. Here the first cascade ends at
    /// the camera's focus (the point it orbits), and the second and third come in with it.
    /// The fourth always ends at the shadow distance.
    /// </summary>
    internal static class CascadeFit
    {
        /// <summary>Metres: the first cascade never ends nearer than this.</summary>
        public const float Nearest = 10f;

        /// <summary>
        /// The second and third cascades come in as the first cascade's shrink factor raised to these
        /// powers. Starting values taken from the bench figures in the RealLight snippet
        /// (35 m first cascade -> roughly 61 m and 216 m of a 2 km distance).
        /// </summary>
        public const float SecondPower = 0.88f;
        public const float ThirdPower = 0.57f;

        /// <summary>The shrink factor moves in steps of an eighth of an octave, so the shadows do not swim while zooming.</summary>
        public const float StepsPerOctave = 8f;

        /// <param name="game">The baseline split (each cascade's end as a share of the shadow distance).</param>
        /// <param name="focus">Metres from the camera to the point it orbits.</param>
        /// <param name="shadowDistance">QualitySettings.shadowDistance, metres.</param>
        /// <param name="reach">First cascade ends at reach * focus. 1 = at the focus.</param>
        public static Vector3 Split(Vector3 game, float focus, float shadowDistance, float reach)
        {
            if (!(focus > 0f) || !(shadowDistance > 0f) || !(reach > 0f))
                return game;
            if (!(game.x > 0f) || game.y <= game.x || game.z <= game.y)
                return game;

            float first = Mathf.Max(Nearest, reach * focus) / shadowDistance;
            if (first >= game.x)
                return game;   // already ends at or before the focus: leave it alone

            float shrink = first / game.x;
            float steps = Mathf.Round(Mathf.Log(shrink, 2f) * StepsPerOctave);
            shrink = Mathf.Pow(2f, steps / StepsPerOctave);
            if (shrink >= 1f)
                return game;

            return new Vector3(
                game.x * shrink,
                game.y * Mathf.Pow(shrink, SecondPower),
                game.z * Mathf.Pow(shrink, ThirdPower));
        }
    }
}
