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
        public AudioRangeParameter Drive { get; }
        public AudioRangeParameter ReverbMix { get; }
        public AudioBoolParameter Sync { get; }
        public AudioStringListParameter Division { get; }
        public AudioRangeParameter DecayMs { get; }


        public DelayModel() : base("Delay"){
            AddByPassParameter();
            Mix = AddParameter(new AudioRangeParameter(
                "Mix",
                units: "%",
                id: 1001,
                minValue: 0,
                maxValue: 100,
                defaultPlainValue: 50,
                stepCount: 100
                ));
            Feedback = AddParameter(new AudioRangeParameter(
                "Feedback",
                units: "%",
                id: 1002,
                minValue: 0,
                maxValue: 95,
                defaultPlainValue: 50,
                stepCount: 95
                ));
            DelayMs = AddParameter(new AudioRangeParameter(
                "Delay",
                units: "ms",
                id: 1003,
                minValue: 1,
                maxValue: DelayEngine.MaxDelayMs,
                defaultPlainValue: 350,
                stepCount: DelayEngine.MaxDelayMs - 1
                ));
            Drive = AddParameter(new AudioRangeParameter(
                "Drive",
                units: "%",
                id: 1004,
                minValue: 0,
                maxValue: 100,
                defaultPlainValue: 0,
                stepCount: 100
            ));
            ReverbMix = AddParameter(new AudioRangeParameter(
                "Reverb Mix",
                units: "%",
                id: 1005,
                minValue: 0,
                maxValue: 100,
                defaultPlainValue: 0,
                stepCount: 100
            ));
            Sync = AddParameter(new AudioBoolParameter(
                "Sync",
                id: 1006
            ));
            Division = AddParameter(new AudioStringListParameter(
                "Division",
                ["1/4", "1/8", "1/16", "1/32"],
                id: 1007
            ));
            DecayMs = AddParameter(new AudioRangeParameter(
                "Reverb Decay",
                units: "ms",
                id: 1008,
                minValue: 200,
                maxValue: 10000,
                defaultPlainValue: 1500,
                stepCount: 9800
            ));
        }
    }
}
