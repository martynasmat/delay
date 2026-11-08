using Delay.Core;
using NPlug;

namespace Delay.VST3
{
    public class DelayProcessor : AudioProcessor<DelayModel>
    {
        private DelayEngine? _engine;

        public static readonly Guid ClassId =
            new Guid("83b63a9d-d353-496a-b63b-aac72c7da854");

        public DelayProcessor()
            : base(
                AudioSampleSizeSupport.Float32,
                0,
                uint.MaxValue,
                AudioProcessContextRequirementFlags.None)
        {
            Model.Mix.Value = 50;
            Model.Feedback.Value = 50;
            Model.DelayMs.Value = 350;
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
            } else
            {
                _engine = null;
            }
        }

        protected override void ProcessMain(in AudioProcessData data)
        {
            if (data.SampleCount <= 0 || data.Output.BusCount == 0)
            {
                return;
            }

            if (_engine is null || data.Input.BusCount == 0 || data.Input[0].ChannelCount != 2 || data.Output[0].ChannelCount != 2)
            {
                for (int channel = 0; channel < data.Output[0].ChannelCount; channel++)
                {
                    data.Output[0].GetChannelSpanAsFloat32(ProcessSetupData, data, channel).Clear();
                    data.Output[0].SetChannelSilence(channel, true);
                }

                return;
            }

            _engine.Mix = (float)(Model.Mix.Value / 100);
            _engine.Feedback = (float)(Model.Feedback.Value / 100);
            _engine.DelayMs = (int)Math.Round(Model.DelayMs.Value);
            var leftInput = data.Input[0].GetChannelSpanAsFloat32(ProcessSetupData, data, 0);
            var rightInput = data.Input[0].GetChannelSpanAsFloat32(ProcessSetupData, data, 1);
            var leftOutput = data.Output[0].GetChannelSpanAsFloat32(ProcessSetupData, data, 0);
            var rightOutput = data.Output[0].GetChannelSpanAsFloat32(ProcessSetupData, data, 1);
            _engine.ProcessBlock(
                leftInput,
                rightInput,
                leftOutput,
                rightOutput);

            return;
        }
    }
}