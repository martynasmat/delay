using PluginUI;
using PluginUI.NPlug;
using System.Runtime.Versioning;

namespace Delay.VST3
{
    [SupportedOSPlatform("windows10.0.17763")]
    public class DelayEditor : PluginEditorView
    {
        private readonly DelayController _controller;

        public DelayEditor(DelayController controller) : base(controller, new Size(480, 240), SizingMode.Fixed)
        {
            _controller = controller;
        }

        protected override UIElement Build()
        {
            var panel = new Canvas();

            var title = new Label("mDelay");
            title.SetBounds(40, 16, 200, 28);
            title.TextStyle = MDelayTheme.TitleText;
            title.Foreground = MDelayTheme.AccentColor;

            var delayKnob = new Knob(Parameters[_controller.Model.DelayMs]);
            delayKnob.Label = "DELAY";
            delayKnob.ShowValueBubble = true;
            delayKnob.SetBounds(40, 60, 100, 130);

            var feedbackKnob = new Knob(Parameters[_controller.Model.Feedback]);
            feedbackKnob.Label = "FEEDBACK";
            feedbackKnob.ShowValueBubble = true;
            feedbackKnob.SetBounds(190, 60, 100, 130);
            feedbackKnob.Formatter = value => $"{_controller.Model.Feedback.ToPlain(value):0}%";

            var mixKnob = new Knob(Parameters[_controller.Model.Mix]);
            mixKnob.Label = "MIX";
            mixKnob.ShowValueBubble = true;
            mixKnob.SetBounds(340, 60, 100, 130);
            mixKnob.Formatter = value => $"{_controller.Model.Mix.ToPlain(value):0}%";

            panel.Add(title, delayKnob, feedbackKnob, mixKnob);
            foreach (var knob in new[] { delayKnob, feedbackKnob, mixKnob })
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
                bypassButton.SetBounds(340, 16, 100, 38);

                panel.Add(bypassButton);
            }

            return panel;
        }

        protected override void ConfigureHost(UIHost host)
        {
            base.ConfigureHost(host);
            host.Theme = MDelayTheme.Current;
        }

    }
}