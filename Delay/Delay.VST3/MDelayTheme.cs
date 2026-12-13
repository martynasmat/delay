using PluginUI;
using System.Runtime.Versioning;

namespace Delay.VST3
{
    [SupportedOSPlatform("windows10.0.17763")]
    public static class MDelayTheme
    {
        public const int EditorWidth = 600;
        public const int EditorHeight = 368;
        public static readonly Color ReverbColor =
            Color.FromRgb(0x71D8C0);
        public static readonly Color BackgroundColor =
            Color.FromRgb(0x15171C);

        public static readonly Color PanelColor =
            Color.FromRgb(0x20242D);

        public static readonly Color RaisedPanelColor =
            Color.FromRgb(0x2C323E);

        public static readonly Color BorderColor =
            Color.FromRgb(0x3C4554);

        public static readonly Color AccentColor =
            Color.FromRgb(0xFFB454);

        public static readonly Color TextColor =
            Color.FromRgb(0xF2F4F8);

        public static readonly Color SecondaryTextColor =
            Color.FromRgb(0xA7B0C0);

        public static readonly TextStyle TitleText =
            new TextStyle("Arial", 24, FontWeight.Bold);

        public static readonly Theme Current = CreateTheme();

        private static Theme CreateTheme()
        {
            var palette = Palette.Dark with
            {
                Background = BackgroundColor,
                Surface = PanelColor,
                SurfaceRaised = RaisedPanelColor,
                Border = BorderColor,
                Accent = AccentColor,
                Text = TextColor,
                TextDim = SecondaryTextColor,
                Focus = AccentColor.WithAlpha(0.8f),
                Selection = AccentColor.WithAlpha(0.25f)
            };

            var typography = new Typography(
                Family: "Arial",
                SmallSize: 11,
                NormalSize: 13,
                LargeSize: 16,
                TitleSize: 24);

            var metrics = new Metrics(
                CornerRadius: 8,
                Spacing: 12,
                TrackWidth: 5);

            return new Theme("MDelay", palette, typography, metrics);
        }
    }
}