using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;

namespace ElasticBezierEasing.UI;

/// <summary>
/// YMM4 のテーマ（ダークモード／ライトモード）およびテーマカラー（アクセントカラー）を検出し、
/// エディタウィンドウのリソースに動的パレットを注入するマネージャー。
/// </summary>
internal static class ThemeManager
{
    public static bool IsDarkMode { get; private set; } = true;
    public static Color AccentColor { get; private set; } = Color.FromRgb(0x25, 0x63, 0xEB);

    public static void ApplyTheme(Window window)
    {
        try
        {
            DetectTheme();
            InjectThemeResources(window);
        }
        catch { }
    }

    private static void DetectTheme()
    {
        bool themeDetected = false;
        bool isDark = true; // YMM4 の標準・主流はダークテーマ

        // ─────────────────────────────────────────────────────────
        // 1. YMM4 メインウィンドウおよびアクティブウィンドウの Foreground/Background 判定
        // ─────────────────────────────────────────────────────────
        try
        {
            if (Application.Current != null)
            {
                foreach (Window win in Application.Current.Windows)
                {
                    if (win == null || win is ElasticBezierEditorWindow) continue;

                    // Foreground が白・明るい色ならダークテーマ、黒・暗い色ならライトテーマ
                    if (win.Foreground is SolidColorBrush fgBrush)
                    {
                        double fgB = (0.299 * fgBrush.Color.R + 0.587 * fgBrush.Color.G + 0.114 * fgBrush.Color.B) / 255.0;
                        isDark = fgB > 0.5; // 明るい文字＝ダークモード
                        themeDetected = true;
                        break;
                    }
                    if (win.Background is SolidColorBrush bgBrush)
                    {
                        double bgB = (0.299 * bgBrush.Color.R + 0.587 * bgBrush.Color.G + 0.114 * bgBrush.Color.B) / 255.0;
                        isDark = bgB < 0.5; // 暗い背景＝ダークモード
                        themeDetected = true;
                        break;
                    }
                }
            }
        }
        catch { }

        // ─────────────────────────────────────────────────────────
        // 2. YMM4 の YMMSettings クラスからのリフレクション判定
        // ─────────────────────────────────────────────────────────
        if (!themeDetected)
        {
            try
            {
                var ymmSettingsType = Type.GetType("YukkuriMovieMaker.Settings.YMMSettings, YukkuriMovieMaker.Settings")
                                   ?? Type.GetType("YukkuriMovieMaker.Settings.YMMSettings, YukkuriMovieMaker.Plugin")
                                   ?? Type.GetType("YukkuriMovieMaker.Settings.YMMSettings, YukkuriMovieMaker");

                if (ymmSettingsType == null)
                {
                    // ロード済みアセンブリから探索
                    foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        var t = asm.GetType("YukkuriMovieMaker.Settings.YMMSettings");
                        if (t != null) { ymmSettingsType = t; break; }
                    }
                }

                if (ymmSettingsType != null)
                {
                    var defaultProp = ymmSettingsType.GetProperty("Default", BindingFlags.Public | BindingFlags.Static)
                                   ?? ymmSettingsType.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
                    object? settingsObj = defaultProp?.GetValue(null);
                    if (settingsObj != null)
                    {
                        var themeProp = ymmSettingsType.GetProperty("Theme", BindingFlags.Public | BindingFlags.Instance);
                        object? themeVal = themeProp?.GetValue(settingsObj);
                        if (themeVal != null)
                        {
                            string themeStr = themeVal.ToString() ?? "";
                            if (themeStr.Contains("Dark", StringComparison.OrdinalIgnoreCase) ||
                                themeStr.Contains("Black", StringComparison.OrdinalIgnoreCase))
                            {
                                isDark = true;
                                themeDetected = true;
                            }
                            else if (themeStr.Contains("Light", StringComparison.OrdinalIgnoreCase) ||
                                     themeStr.Contains("White", StringComparison.OrdinalIgnoreCase))
                            {
                                isDark = false;
                                themeDetected = true;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        // ─────────────────────────────────────────────────────────
        // 3. MergedDictionaries の走査判定
        // ─────────────────────────────────────────────────────────
        if (!themeDetected && Application.Current != null)
        {
            try
            {
                foreach (var dict in Application.Current.Resources.MergedDictionaries)
                {
                    string src = dict.Source?.ToString() ?? "";
                    if (src.Contains("Dark", StringComparison.OrdinalIgnoreCase) ||
                        src.Contains("Black", StringComparison.OrdinalIgnoreCase))
                    {
                        isDark = true;
                        themeDetected = true;
                        break;
                    }
                    if (src.Contains("Light", StringComparison.OrdinalIgnoreCase) ||
                        src.Contains("White", StringComparison.OrdinalIgnoreCase))
                    {
                        isDark = false;
                        themeDetected = true;
                        break;
                    }
                }
            }
            catch { }
        }

        // ─────────────────────────────────────────────────────────
        // 4. YMM4 設定ファイル（setting.json）の直接探索
        // ─────────────────────────────────────────────────────────
        if (!themeDetected)
        {
            try
            {
                string exeDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "";
                string userSettingDir = Path.Combine(exeDir, "..", "..", "user", "setting");
                if (!Directory.Exists(userSettingDir))
                {
                    userSettingDir = @"C:\YMM4\user\setting";
                }

                if (Directory.Exists(userSettingDir))
                {
                    var ymmJson = Directory.GetFiles(userSettingDir, "*YMMSettings.json", SearchOption.AllDirectories)
                                           .OrderByDescending(File.GetLastWriteTime)
                                           .FirstOrDefault();
                    if (ymmJson != null)
                    {
                        string json = File.ReadAllText(ymmJson);
                        using var doc = JsonDocument.Parse(json);
                        if (doc.RootElement.TryGetProperty("Theme", out var themeElem))
                        {
                            string themeStr = themeElem.GetString() ?? "";
                            if (themeStr.Contains("Dark", StringComparison.OrdinalIgnoreCase) ||
                                themeStr.Contains("Black", StringComparison.OrdinalIgnoreCase))
                            {
                                isDark = true;
                                themeDetected = true;
                            }
                            else if (themeStr.Contains("Light", StringComparison.OrdinalIgnoreCase))
                            {
                                isDark = false;
                                themeDetected = true;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        // ─────────────────────────────────────────────────────────
        // 5. Windows OS レジストリ判定 (最後のフォールバック)
        // ─────────────────────────────────────────────────────────
        if (!themeDetected)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
                if (key?.GetValue("AppsUseLightTheme") is int light)
                {
                    isDark = light == 0;
                }
            }
            catch { }
        }

        IsDarkMode = isDark;

        // ─────────────────────────────────────────────────────────
        // アクセントカラー（テーマカラー）の取得
        // ─────────────────────────────────────────────────────────
        Color detectedAccent = Color.FromRgb(0x25, 0x63, 0xEB);
        try
        {
            if (Application.Current?.Resources["AccentColor"] is Color appAccent)
            {
                detectedAccent = appAccent;
            }
            else if (Application.Current?.Resources["AccentBrush"] is SolidColorBrush appBrush)
            {
                detectedAccent = appBrush.Color;
            }
            else if (SystemParameters.WindowGlassBrush is SolidColorBrush glassBrush)
            {
                detectedAccent = glassBrush.Color;
            }
        }
        catch { }

        // 明度調整
        double brightness = (0.299 * detectedAccent.R + 0.587 * detectedAccent.G + 0.114 * detectedAccent.B) / 255.0;
        if (IsDarkMode && brightness < 0.35)
        {
            detectedAccent = Color.FromRgb(
                (byte)Math.Min(255, detectedAccent.R + 50),
                (byte)Math.Min(255, detectedAccent.G + 70),
                (byte)Math.Min(255, detectedAccent.B + 110));
        }
        else if (!IsDarkMode && brightness > 0.82)
        {
            detectedAccent = Color.FromRgb(
                (byte)Math.Max(0, detectedAccent.R - 50),
                (byte)Math.Max(0, detectedAccent.G - 50),
                (byte)Math.Max(0, detectedAccent.B - 50));
        }

        AccentColor = detectedAccent;
    }

    private static void InjectThemeResources(Window window)
    {
        var res = window.Resources;

        var accentBrush = new SolidColorBrush(AccentColor);
        accentBrush.Freeze();
        res["AccentColor"] = AccentColor;
        res["AccentBrush"] = accentBrush;

        if (IsDarkMode)
        {
            // ─── ダークモード用パレット (YMM4のダークUIに完全調和) ───
            SetBrush(res, "Theme.WindowBg", Color.FromRgb(0x18, 0x18, 0x1B));       // 全体背景 #18181B
            SetBrush(res, "Theme.CardBg", Color.FromRgb(0x20, 0x20, 0x24));         // ヘッダー・フッター・バー背景 #202024
            SetBrush(res, "Theme.CanvasBg", Color.FromRgb(0x10, 0x10, 0x12));       // グラフキャンバス背景 #101012
            SetBrush(res, "Theme.TrackBg", Color.FromRgb(0x16, 0x16, 0x18));        // プレビュートラック背景 #161618
            SetBrush(res, "Theme.PopupBg", Color.FromRgb(0x22, 0x22, 0x26));        // ポップアップ背景 #222226
            SetBrush(res, "Theme.InputBg", Color.FromRgb(0x18, 0x18, 0x1B));        // 入力欄背景 #18181B
            SetBrush(res, "Theme.SegmentBg", Color.FromRgb(0x27, 0x27, 0x2A));      // セグメント切替背景 #27272A

            SetBrush(res, "Theme.Border", Color.FromRgb(0x33, 0x33, 0x38));         // 主要境界線 #333338
            SetBrush(res, "Theme.SubBorder", Color.FromRgb(0x27, 0x27, 0x2A));      // 補助境界線 #27272A

            SetBrush(res, "Theme.TextPrimary", Color.FromRgb(0xF4, 0xF4, 0xF5));    // 主文字色 #F4F4F5
            SetBrush(res, "Theme.TextSecondary", Color.FromRgb(0xA1, 0xA1, 0xAA));  // ラベル文字色 #A1A1AA
            SetBrush(res, "Theme.TextMuted", Color.FromRgb(0x71, 0x71, 0x7A));      // ヒント文字色 #71717A

            SetBrush(res, "Theme.ButtonBg", Color.FromRgb(0x27, 0x27, 0x2A));       // フラットボタン背景
            SetBrush(res, "Theme.ButtonHover", Color.FromRgb(0x3F, 0x3F, 0x46));    // ボタンホバー
            SetBrush(res, "Theme.ButtonPressed", Color.FromRgb(0x1F, 0x1F, 0x22));  // ボタン押下

            SetBrush(res, "Theme.ZeroLine", Color.FromRgb(0x3F, 0x3F, 0x46));       // 0ライン
            SetBrush(res, "Theme.OneLine", Color.FromRgb(0x52, 0x52, 0x5B));        // 1ライン
            SetBrush(res, "Theme.GhostCurve", Color.FromRgb(0x3F, 0x3F, 0x46));     // ゴースト線
            SetBrush(res, "Theme.TopBarLine", Color.FromRgb(0x94, 0xA3, 0xB8));     // トップバー線
            SetBrush(res, "Theme.HandleFill", Color.FromRgb(0x18, 0x18, 0x1B));     // ハンドル中塗り
            SetBrush(res, "Theme.HandleStroke", Color.FromRgb(0xF4, 0xF4, 0xF5));   // ハンドル枠線
        }
        else
        {
            // ─── ライトモード用パレット (YMM4のライトUIに完全調和) ───
            SetBrush(res, "Theme.WindowBg", Color.FromRgb(0xF8, 0xF9, 0xFA));       // 全体背景
            SetBrush(res, "Theme.CardBg", Color.FromRgb(0xFF, 0xFF, 0xFF));         // ヘッダー・フッター・バー背景
            SetBrush(res, "Theme.CanvasBg", Color.FromRgb(0xFF, 0xFF, 0xFF));       // グラフキャンバス背景
            SetBrush(res, "Theme.TrackBg", Color.FromRgb(0xF1, 0xF5, 0xF9));        // プレビュートラック背景
            SetBrush(res, "Theme.PopupBg", Color.FromRgb(0xFF, 0xFF, 0xFF));        // ポップアップ背景
            SetBrush(res, "Theme.InputBg", Color.FromRgb(0xFF, 0xFF, 0xFF));        // 入力欄背景
            SetBrush(res, "Theme.SegmentBg", Color.FromRgb(0xE2, 0xE8, 0xF0));      // セグメント切替背景

            SetBrush(res, "Theme.Border", Color.FromRgb(0xCB, 0xD5, 0xE1));         // 主要境界線
            SetBrush(res, "Theme.SubBorder", Color.FromRgb(0xE2, 0xE8, 0xF0));      // 補助境界線

            SetBrush(res, "Theme.TextPrimary", Color.FromRgb(0x0F, 0x17, 0x2A));    // 主文字色
            SetBrush(res, "Theme.TextSecondary", Color.FromRgb(0x47, 0x55, 0x69));  // ラベル文字色
            SetBrush(res, "Theme.TextMuted", Color.FromRgb(0x64, 0x74, 0x8B));      // ヒント文字色

            SetBrush(res, "Theme.ButtonBg", Color.FromRgb(0xFF, 0xFF, 0xFF));       // フラットボタン背景
            SetBrush(res, "Theme.ButtonHover", Color.FromRgb(0xF1, 0xF5, 0xF9));    // ボタンホバー
            SetBrush(res, "Theme.ButtonPressed", Color.FromRgb(0xE2, 0xE8, 0xF0));  // ボタン押下

            SetBrush(res, "Theme.ZeroLine", Color.FromRgb(0x94, 0xA3, 0xB8));       // 0ライン
            SetBrush(res, "Theme.OneLine", Color.FromRgb(0x64, 0x74, 0x8B));        // 1ライン
            SetBrush(res, "Theme.GhostCurve", Color.FromRgb(0xCB, 0xD5, 0xE1));     // ゴースト線
            SetBrush(res, "Theme.TopBarLine", Color.FromRgb(0x47, 0x55, 0x69));     // トップバー線
            SetBrush(res, "Theme.HandleFill", Color.FromRgb(0xFF, 0xFF, 0xFF));     // ハンドル中塗り
            SetBrush(res, "Theme.HandleStroke", Color.FromRgb(0x1E, 0x29, 0x3B));   // ハンドル枠線
        }
    }

    private static void SetBrush(ResourceDictionary res, string key, Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        res[key] = brush;
    }
}