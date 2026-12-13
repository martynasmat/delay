using System;
using System.Collections.Generic;
using System.Text;

namespace Delay.Core.Presets;
public class DelayPreset
{
    public string Name { get; set; } = string.Empty;
    public int Version { get; set; } = 1;
    public int DelayMs { get; set; }
    public int Feedback { get; set; }
    public int Mix { get; set; }
    public int Drive { get; set; }
    public int ReverbMix { get; set; }
    public bool Sync { get; set; }
    public int Division { get; set; }
    public int DecayMs { get; set; } = 1500;
}
