using Delay.Core;
using NPlug;
using Delay.Core.Reverb;
using PluginUI.NPlug;
using PluginUI.Dsp;

namespace Delay.VST3
{
    public class DelayProcessor : PluginUIProcessor<DelayModel>,
    IAudioProcessor
    {
        private DelayEngine? _engine;
        private ReverbEngine? _reverb;
        uint IAudioProcessor.TailSamples => uint.MaxValue;
        AudioProcessContextRequirementFlags IAudioProcessor.ProcessContextRequirementFlags =>
            base.ProcessContextRequirementFlags |
            AudioProcessContextRequirementFlags.NeedTempo;
        private double _bpm = 120;
        private readonly AudioRingBuffer _scope = new(131072);
        protected override object CreateSharedState()
        {
            return _scope;
        }

        public static readonly Guid ClassId =
            new Guid("83b63a9d-d353-496a-b63b-aac72c7da854");

        public DelayProcessor(): base(AudioSampleSizeSupport.Float32)
        {
            Model.Mix.Value = 50;
            Model.Feedback.Value = 50;
            Model.DelayMs.Value = 350;
            Model.DecayMs.Value = 1500;
        }

        public override Guid ControllerClassId
        {
            get { return DelayController.ClassId; }
        }

        protected override bool Initialize(AudioHostApplication host)
        {
            AddDefaultStereoAudioInput();
            AddDefaultStereoAudioOutput();
            return true;
        }

        protected override void OnActivate(bool isActive)
        {
            if (isActive)
            {
                _engine = new DelayEngine(
                    (int)ProcessSetupData.SampleRate,
                    (int)Math.Round(Model.DelayMs.Value),
                    (float)(Model.Mix.Value / 100),
                    (float)(Model.Feedback.Value / 100));
                _reverb = new ReverbEngine(
                    (int)ProcessSetupData.SampleRate);
            } else
            {
                _engine = null;
                _reverb = null;
            }
        }

        private void UpdateTempo(in AudioProcessData data)
        {
            if (!data.HasContext)
            {
                return;
            }

            var context = data.GetContext();

            if ((context.Flags & AudioProcessContextFlags.TempoValid) != 0
                && double.IsFinite(context.Tempo)
                && context.Tempo > 0)
            {
                _bpm = context.Tempo;
            }
        }

        protected override void ProcessMain(in AudioProcessData data)
        {
            if (data.SampleCount <= 0 || data.Output.BusCount == 0)
            {
                return;
            }

            if (_engine is null ||
                _reverb is null ||
                data.Input.BusCount == 0 ||
                data.Input[0].ChannelCount != 2 ||
                data.Output[0].ChannelCount != 2)
            {
                return;
            }

            _engine.Drive = (float)(Model.Drive.Value / 100.0);

            _engine.Mix = (float)(Model.Mix.Value / 100);
            _engine.Feedback = (float)(Model.Feedback.Value / 100);
            UpdateTempo(data);

            if (Model.Sync.Value)
            {
                double divisor = Model.Division.SelectedItem switch
                {
                    0 => 1,
                    1 => 2,
                    2 => 4,
                    3 => 8,
                    _ => 1
                };

                double timeMs = 60000.0 / _bpm / divisor;

                _engine.SetSyncedDelay(timeMs);
            }
            else
            {
                _engine.DelayMs = (int)Math.Round(Model.DelayMs.Value);
            }
            var leftInput = data.Input[0].GetChannelSpanAsFloat32(ProcessSetupData, data, 0);
            var rightInput = data.Input[0].GetChannelSpanAsFloat32(ProcessSetupData, data, 1);
            var leftOutput = data.Output[0].GetChannelSpanAsFloat32(ProcessSetupData, data, 0);
            var rightOutput = data.Output[0].GetChannelSpanAsFloat32(ProcessSetupData, data, 1);
            _engine.ProcessBlock(
                leftInput,
                rightInput,
                leftOutput,
                rightOutput);
            _reverb.SetDecay((int)Model.DecayMs.Value);
            float reverbMix = (float)(Model.ReverbMix.Value / 100.0);

            for (int i = 0; i < data.SampleCount; i++)
            {
                var wet = _reverb.ProcessSample(
                    leftOutput[i],
                    rightOutput[i]);

                leftOutput[i] = leftOutput[i] * (1f - reverbMix)
                              + wet.Left * reverbMix;

                rightOutput[i] = rightOutput[i] * (1f - reverbMix)
                               + wet.Right * reverbMix;
            }
            _scope.WriteMono(leftOutput, rightOutput);
            return;
        }
    }
}