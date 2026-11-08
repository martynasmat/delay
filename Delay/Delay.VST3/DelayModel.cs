using NPlug;

namespace Delay.VST3
{
    public class DelayModel : AudioProcessorModel
    {
        public DelayModel() : base("Delay")
        {
            AddByPassParameter();
        }
    }
}
