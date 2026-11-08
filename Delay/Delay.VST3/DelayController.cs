using NPlug;

namespace Delay.VST3
{
    public class DelayController : AudioController<DelayModel>
    {
        public static readonly Guid ClassId =
            new Guid("e5b7fd2a-f871-452f-af03-80bfeaf9201b");
    }
}