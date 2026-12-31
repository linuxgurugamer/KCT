using System.Collections.Generic;
using UnityEngine;

namespace KerbalConstructionTime
{
    /// <summary>
    /// Makes the IMGUI windows follow the game's UI Scale setting (GameSettings.UI_SCALE).
    ///
    /// Sizes are scaled for real instead of through GUI.matrix: fonts get a larger point size and
    /// every pixel dimension is multiplied, so text stays sharp at any scale.
    ///  - Sync() is called once per OnGUI and reports a changed scale,
    ///  - Skin() gives a copy of a skin with its fonts and metrics scaled,
    ///  - Px() scales a pixel dimension,
    ///  - Resize() carries a window rect over to a new scale.
    /// </summary>
    public static class KCT_UIScale
    {
        private const float MinScale = 0.5f;
        private const float MaxScale = 4f;
        private const int FallbackFontSize = 13;

        private static float scale = 1f;
        private static float ratio = 1f;

        // scaled copies of the skins in use, by the skin they were made from
        private static readonly List<GUISkin> sources = new List<GUISkin>();
        private static readonly List<GUISkin> copies = new List<GUISkin>();

        /// <summary>The UI scale as of the last Sync().</summary>
        public static float Scale
        {
            get { return scale; }
        }

        /// <summary>
        /// Reads the UI scale setting. Returns true when it differs from the scale in use so far, in which case
        /// cached styles have to be made again and window rects resized (see Resize).
        /// </summary>
        public static bool Sync()
        {
            float v = GameSettings.UI_SCALE;
            if (!(v > 0f) || float.IsInfinity(v))
                v = 1f;
            v = Mathf.Clamp(v, MinScale, MaxScale);

            if (v == scale)
                return false;

            ratio = v / scale;
            scale = v;
            DropSkins();
            return true;
        }

        /// <summary>A pixel dimension at the current scale, kept on whole pixels.</summary>
        public static float Px(float v)
        {
            if (scale == 1f || v == 0f)
                return v;
            float r = Mathf.Round(v * scale);
            if (r == 0f)
                return v > 0f ? 1f : -1f;
            return r;
        }

        /// <summary>A pixel dimension at the current scale.</summary>
        public static int Px(int v)
        {
            if (scale == 1f || v == 0)
                return v;
            int r = Mathf.RoundToInt(v * scale);
            if (r == 0)
                return v > 0 ? 1 : -1;
            return r;
        }

        /// <summary>
        /// Carries a window rect over from the previous scale to the current one: call it for each window when
        /// Sync() returned true. The window keeps its top edge and its horizontal middle, and stays on screen.
        /// A height of 1 or less means "fit to the content" and is left alone.
        /// </summary>
        public static void Resize(ref Rect window)
        {
            if (ratio == 1f)
                return;

            float width = Mathf.Min(Mathf.Round(window.width * ratio), Screen.width);
            window.x = Mathf.Round(window.x + (window.width - width) / 2f);
            window.width = width;
            if (window.height > 1f)
                window.height = Mathf.Clamp(Mathf.Floor(window.height * ratio), 1f, Screen.height);

            if (window.x + window.width > Screen.width)
                window.x = Screen.width - window.width;
            if (window.x < 0f)
                window.x = 0f;
            if (window.y + window.height > Screen.height)
                window.y = Screen.height - window.height;
            if (window.y < 0f)
                window.y = 0f;
        }

        private static GUISkin lastSkin;

        /// <summary>
        /// True when the skin is another one than at the previous call. Styles made as copies of a skin's styles
        /// (new GUIStyle(GUI.skin.label)) keep the size of the skin they were copied from, so they have to be made
        /// again whenever this returns true.
        /// </summary>
        public static bool SkinChanged(GUISkin skin)
        {
            if (skin == lastSkin)
                return false;
            lastSkin = skin;
            return true;
        }

        /// <summary>HighLogic.Skin at the current scale.</summary>
        public static GUISkin HighLogicSkin
        {
            get { return Skin(HighLogic.Skin); }
        }

        /// <summary>
        /// The given skin at the current scale: the skin itself at scale 1, otherwise a copy of it with scaled
        /// fonts, paddings, margins and fixed sizes. Copies are kept until the scale changes.
        /// </summary>
        public static GUISkin Skin(GUISkin source)
        {
            if (source == null || scale == 1f)
                return source;

            for (int i = 0; i < sources.Count; i++)
            {
                if (sources[i] == source)
                {
                    if (copies[i] != null)
                        return copies[i];
                    sources.RemoveAt(i);
                    copies.RemoveAt(i);
                    break;
                }
            }

            GUISkin copy = Object.Instantiate(source);
            copy.name = source.name + " (KCT x" + scale + ")";
            copy.hideFlags = HideFlags.HideAndDontSave;

            Font skinFont = source.font;
            int defaultSize = DefaultFontSize(source.label, skinFont);
            ScaleStyle(copy.box, skinFont, defaultSize);
            ScaleStyle(copy.label, skinFont, defaultSize);
            ScaleStyle(copy.textField, skinFont, defaultSize);
            ScaleStyle(copy.textArea, skinFont, defaultSize);
            ScaleStyle(copy.button, skinFont, defaultSize);
            ScaleStyle(copy.toggle, skinFont, defaultSize);
            ScaleStyle(copy.window, skinFont, defaultSize);
            ScaleStyle(copy.horizontalSlider, skinFont, defaultSize);
            ScaleStyle(copy.horizontalSliderThumb, skinFont, defaultSize);
            ScaleStyle(copy.verticalSlider, skinFont, defaultSize);
            ScaleStyle(copy.verticalSliderThumb, skinFont, defaultSize);
            ScaleStyle(copy.horizontalScrollbar, skinFont, defaultSize);
            ScaleStyle(copy.horizontalScrollbarThumb, skinFont, defaultSize);
            ScaleStyle(copy.horizontalScrollbarLeftButton, skinFont, defaultSize);
            ScaleStyle(copy.horizontalScrollbarRightButton, skinFont, defaultSize);
            ScaleStyle(copy.verticalScrollbar, skinFont, defaultSize);
            ScaleStyle(copy.verticalScrollbarThumb, skinFont, defaultSize);
            ScaleStyle(copy.verticalScrollbarUpButton, skinFont, defaultSize);
            ScaleStyle(copy.verticalScrollbarDownButton, skinFont, defaultSize);
            ScaleStyle(copy.scrollView, skinFont, defaultSize);
            GUIStyle[] custom = copy.customStyles;
            if (custom != null)
            {
                for (int i = 0; i < custom.Length; i++)
                    ScaleStyle(custom[i], skinFont, defaultSize);
            }

            sources.Add(source);
            copies.Add(copy);
            return copy;
        }

        private static void DropSkins()
        {
            for (int i = 0; i < copies.Count; i++)
            {
                if (copies[i] != null)
                    Object.Destroy(copies[i]);
            }
            sources.Clear();
            copies.Clear();
        }

        private static void ScaleStyle(GUIStyle style, Font skinFont, int defaultSize)
        {
            if (style == null)
                return;

            int size = style.fontSize;
            if (size <= 0)
            {
                // 0 stands for the font's own size
                Font font = style.font != null ? style.font : skinFont;
                size = font != null ? font.fontSize : 0;
                if (size <= 0)
                    size = defaultSize;
            }
            style.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * scale));

            style.padding = Scaled(style.padding);
            style.margin = Scaled(style.margin);
            style.fixedWidth = Mathf.Round(style.fixedWidth * scale);
            style.fixedHeight = Mathf.Round(style.fixedHeight * scale);
            style.contentOffset = style.contentOffset * scale;
        }

        private static RectOffset Scaled(RectOffset o)
        {
            return new RectOffset(
                Mathf.RoundToInt(o.left * scale), Mathf.RoundToInt(o.right * scale),
                Mathf.RoundToInt(o.top * scale), Mathf.RoundToInt(o.bottom * scale));
        }

        /// <summary>
        /// The point size text is drawn at when neither the style nor its font names one (Unity's built-in skin
        /// and font): the size that gives the same line height as the style does by itself.
        /// </summary>
        private static int DefaultFontSize(GUIStyle style, Font skinFont)
        {
            if (style == null)
                return FallbackFontSize;
            if (style.fontSize > 0)
                return style.fontSize;
            Font font = style.font != null ? style.font : skinFont;
            if (font != null && font.fontSize > 0)
                return font.fontSize;

            float lineHeight = style.lineHeight;
            if (!(lineHeight > 0f))
                return FallbackFontSize;

            GUIStyle probe = new GUIStyle(style);
            for (int step = 0; step <= 12; step++)
            {
                // nearest to the usual 13 first: 13, 12, 14, 11, 15, ...
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    int candidate = FallbackFontSize + sign * step;
                    if (candidate < 6)
                        continue;
                    probe.fontSize = candidate;
                    if (Mathf.Abs(probe.lineHeight - lineHeight) < 0.01f)
                        return candidate;
                    if (step == 0)
                        break;
                }
            }
            return FallbackFontSize;
        }
    }
}
