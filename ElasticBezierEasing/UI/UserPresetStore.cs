using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ElasticBezierEasing.Core;

namespace ElasticBezierEasing.UI;

/// <summary>
/// エディタウィンドウで「名前を付けて保存」したユーザープリセット。
/// 1プリセット＝1 JSONファイルとして Presets フォルダに保存する。
/// </summary>
internal sealed class UserPreset
{
    public string Name { get; set; } = "新規プリセット";
    public double Amplitude { get; set; }
    public double Oscillation { get; set; }
    public double Damping { get; set; }
    public ElasticMode Mode { get; set; } = ElasticMode.EaseOut;

    public ElasticBezierParameters ToParameters() => new(Amplitude, Oscillation, Damping, Mode);

    public static UserPreset FromParameters(string name, ElasticBezierParameters p)
        => new() { Name = name, Amplitude = p.Amplitude, Oscillation = p.Oscillation, Damping = p.Damping, Mode = p.Mode };
}

internal static class UserPresetStore
{
    private static string GetPresetDirectory()
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string dir = Path.Combine(appData, "ElasticBezierEasing", "Presets");
        try
        {
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
        }
        catch { }
        return dir;
    }

    public static List<UserPreset> LoadAll()
    {
        var result = new List<UserPreset>();
        try
        {
            string dir = GetPresetDirectory();
            if (Directory.Exists(dir))
            {
                foreach (var file in Directory.GetFiles(dir, "*.json").OrderBy(f => f))
                {
                    try
                    {
                        string json = File.ReadAllText(file);
                        var preset = JsonSerializer.Deserialize<UserPreset>(json);
                        if (preset != null && !string.IsNullOrWhiteSpace(preset.Name))
                        {
                            result.Add(preset);
                        }
                    }
                    catch { }
                }
            }
        }
        catch { }
        return result;
    }

    public static void Save(UserPreset preset)
    {
        try
        {
            string dir = GetPresetDirectory();
            var safeName = string.Join("_", preset.Name.Split(Path.GetInvalidFileNameChars()));
            if (string.IsNullOrWhiteSpace(safeName)) safeName = "preset";

            string path = Path.Combine(dir, $"{safeName}.json");
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All)
            };
            File.WriteAllText(path, JsonSerializer.Serialize(preset, options));
        }
        catch { }
    }

    public static void Delete(UserPreset preset)
    {
        try
        {
            string dir = GetPresetDirectory();
            var safeName = string.Join("_", preset.Name.Split(Path.GetInvalidFileNameChars()));
            string path = Path.Combine(dir, $"{safeName}.json");
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch { }
    }
}