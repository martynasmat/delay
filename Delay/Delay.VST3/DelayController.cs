using NPlug;
using PluginUI.NPlug;
using System.Runtime.Versioning;
using Delay.Core.Presets;
using PluginUI;

namespace Delay.VST3
{
    public class DelayController : PluginUIController<DelayModel>
    {
        public static readonly Guid ClassId =
            new Guid("e5b7fd2a-f871-452f-af03-80bfeaf9201b");
    
        public DelayController()
        {
            Model.Mix.Value = 50;
            Model.Feedback.Value = 50;
            Model.DelayMs.Value = 350;
            Model.DecayMs.Value = 1500;
        }

        public DelayPreset CapturePreset(string name)
        {
            var preset = new DelayPreset
            {
                Name = name,
                DelayMs = (int)Model.DelayMs.Value,
                Feedback = (int)Model.Feedback.Value,
                Mix = (int)Model.Mix.Value,
                Drive = (int)Model.Drive.Value,
                ReverbMix = (int)Model.ReverbMix.Value,
                Sync = Model.Sync.Value,
                Division = Model.Division.SelectedItem,
                DecayMs = (int)Model.DecayMs.Value,
            };

            PresetValidator.Validate(preset);

            return preset;
        }

        [SupportedOSPlatform("windows10.0.17763")]
        protected override PluginEditorView CreateEditor()
        {
            return new DelayEditor(this);
        }

        [SupportedOSPlatform("windows10.0.17763")]
        public void ApplyPreset(
            DelayPreset preset,
            NPlugParameterSet parameters)
        {
            PresetValidator.Validate(preset);

            parameters[Model.DelayMs].SetValue(Model.DelayMs.ToNormalized(preset.DelayMs));
            parameters[Model.Feedback].SetValue(Model.Feedback.ToNormalized(preset.Feedback));
            parameters[Model.Mix].SetValue(Model.Mix.ToNormalized(preset.Mix));
            parameters[Model.Drive].SetValue(Model.Drive.ToNormalized(preset.Drive));
            parameters[Model.ReverbMix].SetValue(Model.ReverbMix.ToNormalized(preset.ReverbMix));
            parameters[Model.Sync].SetValue(preset.Sync ? 1.0 : 0.0);
            parameters[Model.Division].SetValue(Model.Division.ToNormalized(preset.Division));
            parameters[Model.DecayMs].SetValue(Model.DecayMs.ToNormalized(preset.DecayMs));
        }

        [SupportedOSPlatform("windows10.0.17763")]
        public void Randomize(NPlugParameterSet parameters)
        {
            var preset = CapturePreset("Randomized");

            var random = Random.Shared;

            if (preset.Sync)
            {
                preset.Division = random.Next(4);
            }
            else
            {
                preset.DelayMs = random.Next(60, 751);
            }

            preset.Feedback = random.Next(10, 66);
            preset.Mix = random.Next(15, 51);
            preset.Drive = random.Next(0, 36);
            preset.ReverbMix = random.Next(0, 41);
            preset.DecayMs = random.Next(4, 41) * 100;

            ApplyPreset(preset, parameters);
        }

    }
}