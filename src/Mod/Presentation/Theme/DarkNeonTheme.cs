using System.Globalization;
using TMPro;
using UnityEngine;

namespace DonQuixoteOverlay
{
    // Compatibility facade for the non-view modules that already consume these names.
    internal static class DarkNeonTheme
    {
        public static readonly Color Card = DQColors.Card;
        public static readonly Color CardRaised = DQColors.CardRaised;
        public static readonly Color Input = DQColors.Input;
        public static readonly Color BorderSoft = DQColors.BorderSoft;
        public static readonly Color PrimaryText = DQColors.Text;
        public static readonly Color MutedText = DQColors.TextMuted;
        public static readonly Color Accent = DQColors.Accent;
        public static readonly Color Danger = DQColors.Danger;
        public const float Body = DQTypography.Body;
        public const float Meta = DQTypography.Meta;
        public const float ButtonText = DQTypography.Control;
        public const int ControlRadius = DQRadii.Control;
        public const int PillRadius = DQRadii.Badge;
        public static TMP_FontAsset FontFor(string value)
        {
            return FontAssetProvider.GmarketSans;
        }
    }
}
