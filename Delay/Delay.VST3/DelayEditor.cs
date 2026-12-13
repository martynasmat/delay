using Delay.Core.Presets;
using PluginUI;
using PluginUI.NPlug;
using System.Runtime.Versioning;
using TerraFX.Interop.Windows;

namespace Delay.VST3
{
    [SupportedOSPlatform("windows10.0.17763")]
    public class DelayEditor : PluginEditorView
    {
        private readonly DelayController _controller;

        public DelayEditor(DelayController controller): base(controller, new Size(
            MDelayTheme.EditorWidth,
            MDelayTheme.EditorHeight
            ),
        SizingMode.Fixed)
        {
            _controller = controller;
        }

        protected override UIElement Build()
        {
            var panel = new Canvas();

            void AddSection(string text, int x, int width, Color color)
            {
                var background = new Canvas
                {
                    Background = MDelayTheme.PanelColor,
                    BorderColor = MDelayTheme.BorderColor,
                    BorderThickness = 1,
                    CornerRadius = 10
                };

                background.SetBounds(x, 62, width, 180);

                var heading = new Label(text)
                {
                    Foreground = color
                };

                heading.SetBounds(x + 14, 70, width - 28, 20);

                panel.Add(background, heading);
            }

            AddSection("DELAY", 16, 440, MDelayTheme.AccentColor);

            AddSection("REVERB", 468, 116, MDelayTheme.ReverbColor);

            var title = new Label("mDelay");

            title.TextStyle = MDelayTheme.TitleText;
            title.Foreground = MDelayTheme.AccentColor;

            var delayKnob = new Knob(Parameters[_controller.Model.DelayMs]);
            delayKnob.Label = "DELAY";
            delayKnob.ShowValueBubble = true;

            var feedbackKnob = new Knob(Parameters[_controller.Model.Feedback]);
            feedbackKnob.Label = "FEEDBACK";
            feedbackKnob.ShowValueBubble = true;
            feedbackKnob.Formatter = value => $"{_controller.Model.Feedback.ToPlain(value):0}%";

            var mixKnob = new Knob(Parameters[_controller.Model.Mix]);
            mixKnob.Label = "MIX";
            mixKnob.ShowValueBubble = true;
            mixKnob.Formatter = value => $"{_controller.Model.Mix.ToPlain(value):0}%";

            var driveKnob = new Knob(Parameters[_controller.Model.Drive]);
            driveKnob.Label = "DRIVE";
            driveKnob.ShowValueBubble = true;
            driveKnob.Formatter = value =>
                $"{_controller.Model.Drive.ToPlain(value):0}%";

            var reverbKnob = new Knob(Parameters[_controller.Model.ReverbMix]);
            reverbKnob.Label = "REVERB";
            reverbKnob.ShowValueBubble = true;
            reverbKnob.Formatter = value =>
                $"{_controller.Model.ReverbMix.ToPlain(value):0}%";

            delayKnob.SetBounds(26, 96, 100, 130);
            feedbackKnob.SetBounds(132, 96, 100, 130);
            mixKnob.SetBounds(238, 96, 100, 130);
            driveKnob.SetBounds(344, 96, 100, 130);
            reverbKnob.SetBounds(476, 96, 100, 130);
            delayKnob.Label = "TIME";
            reverbKnob.Label = "MIX";

            panel.Add(
                title,
                delayKnob,
                feedbackKnob,
                mixKnob,
                driveKnob,
                reverbKnob
            );
            foreach (var knob in new[]
                {
                    delayKnob,
                    feedbackKnob,
                    mixKnob,
                    driveKnob,
                    reverbKnob
                })
            {
                knob.DragSensitivity = 800f;
                knob.FineFactor = 0.1f;
            }

            var bypassParameter = _controller.Model.ByPassParameter;

            if (bypassParameter != null)
            {
                var bypassButton = new ToggleButton("BYPASS");
                bypassButton.Parameter = Parameters[bypassParameter];
                bypassButton.ShowLed = true;
                bypassButton.SetBounds(490, 16, 94, 30);

                panel.Add(bypassButton);
            }

            var manager = new PresetManager();

            var presetMenu = new MenuButton
            {
                Text = "Presets",
                Look = MenuButtonStyle.TextWithChevron
            };

            void RunPresetAction(Action action)
            {
                try
                {
                    action();
                }
                catch (Exception ex) when (
                    ex is IOException
                    or UnauthorizedAccessException
                    or ArgumentException
                    or System.Text.Json.JsonException
                    or InvalidDataException)
                {
                    
                }
            }

            void RefreshMenu()
            {
                var items = new List<MenuItem>();

                void AddPreset(string name, bool factory)
                {
                    string group = factory ? "Factory" : "User";

                    items.Add(new MenuItem($"{group} - {name}", () =>
                    {
                        RunPresetAction(() =>
                        {
                            var preset = factory
                                ? manager.LoadFactoryPreset(name)
                                : manager.Load(name);

                            _controller.ApplyPreset(preset, Parameters);

                            presetMenu.Text = name;
                        });
                    }));
                }

                foreach (string name in manager.GetFactoryPresetNames())
                {
                    AddPreset(name, true);
                }

                foreach (string name in manager.GetPresetNames())
                {
                    AddPreset(name, false);
                }

                presetMenu.Items = items.ToArray();
            }

            var saveButton = new Button("Save As", () =>
            {
                RunPresetAction(() =>
                {
                    string? path = FileDialogs.SaveFile(
                        Host,
                        "Save MDelay preset",
                        new[] { new FileFilter("MDelay presets", "*.json") },
                        defaultFileName: "My Preset.json",
                        defaultExtension: "json",
                        initialFolder: manager.PresetDirectory
                    );

                    if (path == null)
                    {
                        return;
                    }

                    string name = Path.GetFileNameWithoutExtension(path);

                    manager.SaveAs(_controller.CapturePreset(name), path);

                    RefreshMenu();

                    presetMenu.Text = name;
                });
            });

            title.SetBounds(20, 16, 100, 28);
            presetMenu.SetBounds(158, 16, 186, 30);
            saveButton.SetBounds(392, 16, 86, 30);

            panel.Add(presetMenu, saveButton);

            RunPresetAction(RefreshMenu);

            return panel;
        }

        protected override void ConfigureHost(UIHost host)
        {
            base.ConfigureHost(host);
            host.Theme = MDelayTheme.Current;
        }

    }
}