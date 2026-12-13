using System;
using System.Collections.Generic;
using System.Text;

namespace Delay.Core.Presets;

public static class PresetValidator
{
    public static void Validate(DelayPreset preset)
    {
        if (preset == null)
        {
            throw new ArgumentNullException(nameof(preset));
        }

        ValidateName(preset.Name);

        if (preset.Version != 1)
        {
            throw new ArgumentException("Unsupported preset version.");
        }

        if (preset.DelayMs < 1 || preset.DelayMs > DelayEngine.MaxDelayMs)
        {
            throw new ArgumentException($"Invalid delay value: {preset.DelayMs}");
        }

        if (preset.Feedback < 0 || preset.Feedback > 95)
        {
            throw new ArgumentException($"Invalid feedback value: {preset.Feedback}");
        }

        if (preset.Mix < 0 || preset.Mix > 100)
        {
            throw new ArgumentException($"Invalid mix value: {preset.Mix}");
        }

        if (preset.Drive < 0 || preset.Drive > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(preset.Drive));
        }

        if (preset.ReverbMix < 0 || preset.ReverbMix > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(preset.ReverbMix));
        }

        if (preset.Division < 0 || preset.Division > 3)
        {
            throw new ArgumentOutOfRangeException(nameof(preset.Division));
        }

        if (preset.DecayMs < 200 || preset.DecayMs > 10000)
        {
            throw new ArgumentOutOfRangeException(nameof(preset.DecayMs));
        }
    }
    public static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Preset name cannot be empty.");
        }

        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            throw new ArgumentException("Invalid preset name.");
        }
    }
}
