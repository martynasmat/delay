using Delay.Core;
using NPlug;
using System.Security.Cryptography.X509Certificates;

namespace Delay.VST3
{
    public class DelayModel : AudioProcessorModel
    {
        public AudioRangeParameter Mix { get; }
        public AudioRangeParameter Feedback { get; }
        public AudioRangeParameter DelayMs { get; }
        public DelayModel() : base("Delay"){
            AddByPassParameter();
            Mix = AddParameter(new AudioRangeParameter(
                "Mix",
                id: 1001,
                minValue: 0.0,
                maxValue: 1.0,
                defaultPlainValue: 0.5
                ));
            Feedback = AddParameter(new AudioRangeParameter(
                "Feedback",
                id: 1002,
                minValue: 0.0,
                maxValue: 0.95,
                defaultPlainValue: 0.5
                ));
            DelayMs = AddParameter(new AudioRangeParameter(
                "Delay",
                units: "ms",
                id: 1003,
                minValue: 1.0,
                maxValue: DelayEngine.MaxDelayMs,
                defaultPlainValue: 350
                ));
        }
    }
}
