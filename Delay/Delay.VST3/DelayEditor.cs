using Delay.Core.Presets;
using PluginUI;
using PluginUI.NPlug;
using System.Runtime.Versioning;
using TerraFX.Interop.Windows;
using PluginUI.Dsp;

namespace Delay.VST3
{
    [SupportedOSPlatform("windows10.0.17763")]
    public class DelayEditor : PluginEditorView
    {
        private readonly DelayController _controller;
        private readonly Oscilloscope _scope = new()
        {
            WindowSamples = 65536,
            Trigger = false,
            ShowGrid = true,
            TraceColor = MDelayTheme.ReverbColor
        };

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

            AddSection("REVERB", 468, 222, MDelayTheme.ReverbColor);

            var title = new Label("mDelay");

            title.TextStyle = MDelayTheme.TitleText;
            title.Foreground = MDelayTheme.AccentColor;

            var delayKnob = new Knob(Parameters[_controller.Model.DelayMs]);
            void UpdateTimeKnob()
            {
                var model = _controller.Model;

                if (model.Sync.Value)
                {
                    delayKnob.Parameter = Parameters[model.Division];
                    delayKnob.DragSensitivity = 150f;
                }
                else
                {
                    delayKnob.Parameter = Parameters[model.DelayMs];
                    delayKnob.DragSensitivity = 800f;
                }
            }
            Parameters[_controller.Model.Sync].Changed += _ => UpdateTimeKnob();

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
            driveKnob.Formatter = value => $"{_controller.Model.Drive.ToPlain(value):0}%";

            var reverbKnob = new Knob(Parameters[_controller.Model.ReverbMix]);
            reverbKnob.Label = "REVERB";
            reverbKnob.ShowValueBubble = true;
            reverbKnob.Formatter = value => $"{_controller.Model.ReverbMix.ToPlain(value):0}%";
            
            var decayKnob = new Knob(Parameters[_controller.Model.DecayMs]);
            decayKnob.Label = "DECAY";
            decayKnob.ShowValueBubble = true;
            decayKnob.SetBounds(582, 96, 100, 130);
            decayKnob.Formatter = value => $"{_controller.Model.DecayMs.ToPlain(value) / 1000.0:0.###} s";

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
                reverbKnob,
                decayKnob
            );
            foreach (var knob in new[]
            {
                delayKnob,
                feedbackKnob,
                mixKnob,
                driveKnob,
                reverbKnob,
                decayKnob
            })
            {
                knob.DragSensitivity = 800f;
                knob.FineFactor = 0.1f;
            }

            UpdateTimeKnob();

            var bypassParameter = _controller.Model.ByPassParameter;

            if (bypassParameter != null)
            {
                var bypassButton = new ToggleButton("BYPASS");
                bypassButton.Parameter = Parameters[bypassParameter];
                bypassButton.ShowLed = true;
                bypassButton.SetBounds(596, 16, 94, 30);

                panel.Add(bypassButton);
            }

            var syncButton = new ToggleButton("SYNC");

            syncButton.Parameter =
                Parameters[_controller.Model.Sync];

            syncButton.ShowLed = true;

            syncButton.ToolTip =
                "Synchronize delay time with the project tempo.";

            syncButton.SetBounds(350, 68, 90, 24);

            panel.Add(syncButton);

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

            var entries = new List<(string Name, bool Factory)>();

            int currentIndex = -1;

            void SelectPreset(int index)
            {
                var entry = entries[index];

                var preset = entry.Factory
                    ? manager.LoadFactoryPreset(entry.Name)
                    : manager.Load(entry.Name);

                _controller.ApplyPreset(preset, Parameters);

                currentIndex = index;

                presetMenu.Text = entry.Name;
            }

            void Navigate(int direction)
            {
                if (entries.Count == 0)
                {
                    return;
                }

                int index;

                if (currentIndex < 0)
                {
                    index = direction > 0 ? 0 : entries.Count - 1;
                }
                else
                {
                    index = (currentIndex + direction + entries.Count)
                            % entries.Count;
                }

                SelectPreset(index);
            }

            void RefreshMenu()
            {
                currentIndex = -1;

                entries.Clear();

                var items = new List<MenuItem>();

                void AddPreset(string name, bool factory)
                {
                    int index = entries.Count;

                    entries.Add((name, factory));

                    string group = factory ? "Factory" : "User";

                    items.Add(new MenuItem($"{group} - {name}", () =>
                    {
                        RunPresetAction(() => SelectPreset(index));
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

            var previous = new Button("<", () =>
            {
                RunPresetAction(() => Navigate(-1));
            });

            var next = new Button(">", () =>
            {
                RunPresetAction(() => Navigate(1));
            });

            previous.SetBounds(122, 16, 30, 30);
            next.SetBounds(350, 16, 30, 30);

            panel.Add(previous, next);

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

                    if (string.Equals(
                        Path.GetDirectoryName(path),
                        manager.PresetDirectory,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        currentIndex = entries.IndexOf((name, false));
                    }

                    presetMenu.Text = name;
                });
            });

            title.SetBounds(20, 16, 100, 28);
            presetMenu.SetBounds(158, 16, 186, 30);
            saveButton.SetBounds(392, 16, 86, 30);

            panel.Add(presetMenu, saveButton);

            RunPresetAction(RefreshMenu);
            _scope.SetBounds(16, 252, 674, 100);

            panel.Add(_scope);

            var randomButton = new Button("Randomize", () =>
            {
                _controller.Randomize(Parameters);

                currentIndex = -1;

                presetMenu.Text = "Randomized";
            });

            randomButton.SetBounds(16, 362, 112, 28);

            panel.Add(randomButton);

            return panel;
        }

        private void ConnectScope()
        {
            _scope.Source =
                _controller.SharedState as AudioRingBuffer;
        }

        protected override void OnAttached()
        {
            base.OnAttached();

            _controller.SharedStateChanged += ConnectScope;

            ConnectScope();
        }

        protected override void OnRemoved()
        {
            _controller.SharedStateChanged -= ConnectScope;

            base.OnRemoved();
        }

        protected override void ConfigureHost(UIHost host)
        {
            base.ConfigureHost(host);
            host.Theme = MDelayTheme.Current;
        }

    }
}