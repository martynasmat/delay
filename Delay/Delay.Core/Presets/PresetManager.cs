using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Delay.Core.Presets;

public class PresetManager
{
    private readonly string _presetDirectory;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public PresetManager()
    {
        _presetDirectory = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData),
            "MDelay",
            "Presets"
        );

        Directory.CreateDirectory(_presetDirectory);
    }

    public void Save(DelayPreset preset)
    {
        PresetValidator.Validate(preset);

        string filePath = Path.Combine(
            _presetDirectory,
            preset.Name + ".json"
        );

        string json = JsonSerializer.Serialize(preset, _jsonOptions);

        File.WriteAllText(filePath, json);
    }

    public DelayPreset Load(string name)
    {
        PresetValidator.ValidateName(name);

        string filePath = Path.Combine(
            _presetDirectory,
            name + ".json"
        );

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                $"Preset '{name}' does not exist.");
        }

        string json = File.ReadAllText(filePath);

        DelayPreset? preset = JsonSerializer.Deserialize<DelayPreset>(
            json, _jsonOptions);

        if (preset == null)
        {
            throw new InvalidDataException("Invalid preset file.");
        }

        PresetValidator.Validate(preset);

        return preset;
    }

}
