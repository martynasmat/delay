using NPlug;
using System.Runtime.CompilerServices;

namespace Delay.VST3
{
    public static class DelayPlugin
    {
        public static AudioPluginFactory GetFactory()
        {
            var factory = new AudioPluginFactory(
                new AudioPluginFactoryInfo(
                    "MartynasM",
                    "",
                    ""));

            factory.RegisterPlugin<DelayProcessor>(
                new AudioProcessorClassInfo(
                    DelayProcessor.ClassId,
                    "MDelay",
                    AudioProcessorCategory.Effect));

            factory.RegisterPlugin<DelayController>(
                new AudioControllerClassInfo(
                    DelayController.ClassId,
                    "MDelay Controller"));

            return factory;
        }

        [ModuleInitializer]
        internal static void InitializePlugin()
        {
            AudioPluginFactoryExporter.Instance = GetFactory();
        }
    }
}