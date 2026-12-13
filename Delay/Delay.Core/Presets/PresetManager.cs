using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Delay.Core.Presets;

public class PresetManager
{
    private readonly string _presetDirectory;
    public string PresetDirectory => _presetDirectory;
    private readonly string _factoryDirectory;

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

        _factoryDirectory = Path.Combine(_presetDirectory, "Factory");

        Directory.CreateDirectory(_factoryDirectory);

        ExtractFactoryPresets();

    }

    public void SaveAs(DelayPreset preset, string path)
    {
        PresetValidator.Validate(preset);

        if (!path.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Choose a .json file.");
        }

        if (Path.GetFullPath(path).StartsWith(
            _factoryDirectory + Path.DirectorySeparatorChar,
            StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Cannot overwrite factory presets.");
        }

        using var file = File.Open(
            path,
            FileMode.CreateNew,
            FileAccess.Write);

        JsonSerializer.Serialize(file, preset, _jsonOptions);
    }

    private void ExtractFactoryPresets()
    {
        var assembly = typeof(PresetManager).Assembly;

        string prefix = "Delay.Core.Presets.FactoryPresets.";

        foreach (string resource in assembly.GetManifestResourceNames())
        {
            if (!resource.StartsWith(prefix) ||
                !resource.EndsWith(".json"))
            {
                continue;
            }

            string fileName = resource.Substring(prefix.Length);

            string filePath = Path.Combine(
                _factoryDirectory,
                fileName
            );

            if (File.Exists(filePath))
            {
                continue;
            }

            using Stream? stream =
                assembly.GetManifestResourceStream(resource);

            if (stream == null)
            {
                continue;
            }

            using FileStream file = File.Open(
                filePath, FileMode.CreateNew);

            stream.CopyTo(file);
        }
    }

    public void Save(DelayPreset preset)
    {
        PresetValidator.Validate(preset);

        string filePath = Path.Combine(
            _presetDirectory,
            preset.Name + ".json"
        );

        SaveAs(preset, filePath);
    }

    public DelayPreset Load(string name)
    {
        return LoadFromDirectory(_presetDirectory, name);
    }

    public DelayPreset LoadFactoryPreset(string name)
    {
        return LoadFromDirectory(_factoryDirectory, name);
    }

    private DelayPreset LoadFromDirectory(string directory, string name)
    {
        PresetValidator.ValidateName(name);

        string filePath = Path.Combine(
            directory,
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

    public bool Exists(string name)
    {
        PresetValidator.ValidateName(name);

        string filePath = Path.Combine(
            _presetDirectory,
            name + ".json"
        );

        return File.Exists(filePath);
    }

    private static string[] GetNamesFromDirectory(string directory)
    {
        return Directory.GetFiles(directory, "*.json")
            .Select(file => Path.GetFileNameWithoutExtension(file))
            .OrderBy(name => name)
            .ToArray();
    }

    public string[] GetPresetNames()
    {
        return GetNamesFromDirectory(_presetDirectory);
    }

    public string[] GetFactoryPresetNames()
    {
        return GetNamesFromDirectory(_factoryDirectory);
    }

    public void Delete(string name)
    {
        PresetValidator.ValidateName(name);

        if (!Exists(name))
        {
            throw new FileNotFoundException(
                $"Preset '{name}' does not exist.");
        }

        string filePath = Path.Combine(
            _presetDirectory,
            name + ".json"
        );

        File.Delete(filePath);
    }

    public void Rename(string oldName, string newName)
    {
        PresetValidator.ValidateName(oldName);
        PresetValidator.ValidateName(newName);

        if (!Exists(oldName))
        {
            throw new FileNotFoundException(
                $"Preset '{oldName}' does not exist.");
        }

        if (Exists(newName))
        {
            throw new IOException(
                $"Preset '{newName}' already exists.");
        }

        DelayPreset preset = Load(oldName);

        preset.Name = newName;

        Save(preset);
        Delete(oldName);
    }

}
