using Delay.Core;
using Delay.Core.Presets;
using Delay.Core.Reverb;

var engine = new DelayEngine(1000, 3, 0.5f, 0.5f);

float[] leftInput = {1f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f};
float[] rightInput = new float[leftInput.Length];

float[] leftOutput = new float[leftInput.Length];
float[] rightOutput = new float[rightInput.Length];

engine.ProcessBlock(leftInput, rightInput, leftOutput, rightOutput);

Console.WriteLine();

for (int i = 0; i < leftOutput.Length; i++)
{
    Console.WriteLine((leftOutput[i], rightOutput[i]));
}


var manager = new PresetManager();

var preset = new DelayPreset
{
    Name = "Vocal Echo",
    DelayMs = 450,
    Feedback = 35,
    Mix = 25
};

manager.Save(preset);

var loadedPreset = manager.Load("Vocal Echo");

Console.WriteLine(loadedPreset.Name);
Console.WriteLine(loadedPreset.DelayMs);
Console.WriteLine(loadedPreset.Feedback);
Console.WriteLine(loadedPreset.Mix);

Console.WriteLine(manager.Exists(loadedPreset.Name));

manager.Rename(loadedPreset.Name, "New name");

loadedPreset = manager.Load("New name");

Console.WriteLine(loadedPreset.Name);

var presets = manager.GetPresetNames();

foreach (string name in presets)
{
    Console.WriteLine(name);
}

manager.Delete(loadedPreset.Name);

Console.WriteLine(manager.Exists(loadedPreset.Name));


Console.WriteLine("Factory presets:");

foreach (string name in manager.GetFactoryPresetNames())
{
    DelayPreset factoryPreset = manager.LoadFactoryPreset(name);

    Console.WriteLine(factoryPreset.Name);
    Console.WriteLine($"Delay: {factoryPreset.DelayMs} ms");
    Console.WriteLine($"Feedback: {factoryPreset.Feedback}%");
    Console.WriteLine($"Mix: {factoryPreset.Mix}%");
    Console.WriteLine();
}

var comb = new CombFilter(3, 0.5f, 0f);

Console.WriteLine("Comb filter test:");

for (int i = 0; i < 10; i++)
{
    float input = i == 0 ? 1f : 0f;

    float output = comb.ProcessSample(input);

    Console.WriteLine($"{i}: {output}");
}

var allPass = new AllPassFilter(3, 0.5f);

Console.WriteLine("All-pass filter test:");

for (int i = 0; i < 10; i++)
{
    float input = i == 0 ? 1f : 0f;

    float output = allPass.ProcessSample(input);

    Console.WriteLine($"{i}: {output}");
}

var preDelay = new PreDelay(5);

preDelay.DelaySamples = 3;

Console.WriteLine("Pre-delay test:");

for (int i = 0; i < 10; i++)
{
    float input = i == 0 ? 1f : 0f;

    float output = preDelay.ProcessSample(input);

    Console.WriteLine($"{i}: {output}");
}