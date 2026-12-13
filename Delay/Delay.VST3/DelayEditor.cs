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

        public DelayEditor(DelayController controller) : base(controller, new Size(600, 240), SizingMode.Fixed)
        {
            _controller = controller;
        }

        protected override UIElement Build()
        {
            var panel = new Canvas();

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
            driveKnob.SetBounds(360, 60, 100, 130);
            driveKnob.Formatter = value =>
                $"{_controller.Model.Drive.ToPlain(value):0}%";

            var reverbKnob = new Knob(Parameters[_controller.Model.ReverbMix]);
            reverbKnob.Label = "REVERB";
            reverbKnob.ShowValueBubble = true;
            reverbKnob.SetBounds(480, 60, 100, 130);
            reverbKnob.Formatter = value =>
                $"{_controller.Model.ReverbMix.ToPlain(value):0}%";

            delayKnob.SetBounds(15, 60, 100, 130);
            feedbackKnob.SetBounds(130, 60, 100, 130);
            mixKnob.SetBounds(245, 60, 100, 130);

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
                bypassButton.SetBounds(375, 16, 85, 28);

                panel.Add(bypassButton);
            }

            var manager = new PresetManager();

            var presetMenu = new MenuButton
            {
                Text = "Presets",
                Look = MenuButtonStyle.TextWithChevron
            };

            var status = new Label("");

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
                    status.Text = ex.Message;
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
                            status.Text = $"Loaded {name}";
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
                    status.Text = $"Saved {name}";
                });
            });

            title.SetBounds(20, 16, 100, 28);
            presetMenu.SetBounds(125, 16, 145, 28);
            saveButton.SetBounds(280, 16, 85, 28);
            status.SetBounds(40, 196, 400, 22);

            panel.Add(presetMenu, saveButton, status);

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