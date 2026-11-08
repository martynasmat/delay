using NPlug;
using PluginUI.NPlug;
using System.Runtime.Versioning;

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
        }

        [SupportedOSPlatform("windows10.0.17763")]
        protected override PluginEditorView CreateEditor()
        {
            return new DelayEditor(this);
        }

    }
}