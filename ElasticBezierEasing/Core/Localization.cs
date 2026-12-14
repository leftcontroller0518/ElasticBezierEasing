using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace ElasticBezierEasing.Core;

public enum AppLanguage
{
    Japanese,
    English,
    ChineseSimplified,
    ChineseTraditional
}

public static class AppLocalization
{
    public static AppLanguage CurrentLanguage { get; set; } = DetectLanguage();

    private static readonly Dictionary<string, string> Ja = new()
    {
        ["WindowTitle"] = "エラスティックベジェ エディタ",
        ["HeaderTitle"] = "振動",
        ["Mode_EaseOut"] = "イーズアウト",
        ["Mode_EaseIn"] = "イーズイン",
        ["Mode_EaseInOut"] = "イーズインアウト",
        ["Prop_Amplitude"] = "強さ",
        ["Prop_Oscillation"] = "振動回数",
        ["Prop_Damping"] = "減衰",
        ["Preview"] = "プレビュー",
        ["Preset_Normal"] = "標準",
        ["Preset_Soft"] = "ソフト",
        ["Preset_Strong"] = "ストロング",
        ["Preset_Custom"] = "カスタム",
        ["CopyCode"] = "カーブコードをコピー",
        ["PasteCode"] = "カーブコードを貼り付け",
        ["Presets"] = "プリセット",
        ["Reset"] = "初期値に戻す",
        ["ResetView"] = "表示をリセット (初期の大きさと位置に戻す)",
        ["SavePreset"] = "保存",
        ["DeletePreset"] = "選択プリセット削除",
        ["PresetNamePrompt"] = "プリセット名",
        ["HelpHint"] = "上のバーで強さ・範囲 / 下のハンドルで振動回数・減衰をドラッグ調整",
        ["OK"] = "OK",
        ["Cancel"] = "キャンセル",
        ["ContextMenu_Edit"] = "エラスティックベジェの編集...",
        ["Tooltip_TopBarLeft"] = "上下ドラッグ: 強さを調整",
        ["Tooltip_TopBarRight"] = "ドラッグ: 減衰と強さを調整",
        ["Tooltip_ValleyAnchor"] = "左右ドラッグ: 振動回数を調整",
        ["Tooltip_ValleyKnob"] = "ドラッグ: 左右で振動回数、上下で減衰を調整",
        ["Msg_CopySuccess"] = "カーブコードをクリップボードにコピーしました",
        ["Msg_PasteError"] = "有効なカーブコードではありません。\n例: 3442686 または 1.0, 3.33, 0.5",
        ["Msg_PasteErrorTitle"] = "読み込みエラー",
        ["Msg_EmptyPresetName"] = "プリセット名を入力してください",
        ["Tooltip_InfoFormat"] = "エラスティックベジェ ({0})\n強さ: {1:F2}\n振動回数: {2:F2}\n減衰: {3:F2}"
    };

    private static readonly Dictionary<string, string> En = new()
    {
        ["WindowTitle"] = "Elastic Bezier Editor",
        ["HeaderTitle"] = "Elastic",
        ["Mode_EaseOut"] = "Ease Out",
        ["Mode_EaseIn"] = "Ease In",
        ["Mode_EaseInOut"] = "Ease In-Out",
        ["Prop_Amplitude"] = "Amplitude",
        ["Prop_Oscillation"] = "Oscillation",
        ["Prop_Damping"] = "Damping",
        ["Preview"] = "PREVIEW",
        ["Preset_Normal"] = "Normal",
        ["Preset_Soft"] = "Soft",
        ["Preset_Strong"] = "Strong",
        ["Preset_Custom"] = "Custom",
        ["CopyCode"] = "Copy Curve Code",
        ["PasteCode"] = "Paste Curve Code",
        ["Presets"] = "Presets",
        ["Reset"] = "Reset",
        ["ResetView"] = "Reset View (Fit to screen)",
        ["SavePreset"] = "Save",
        ["DeletePreset"] = "Delete Preset",
        ["PresetNamePrompt"] = "Preset name",
        ["HelpHint"] = "Drag top bar for Amplitude / bottom handle for Oscillation & Damping",
        ["OK"] = "OK",
        ["Cancel"] = "Cancel",
        ["ContextMenu_Edit"] = "Edit Elastic Bezier...",
        ["Tooltip_TopBarLeft"] = "Drag vertical: Adjust Amplitude",
        ["Tooltip_TopBarRight"] = "Drag: Adjust Damping & Amplitude",
        ["Tooltip_ValleyAnchor"] = "Drag horizontal: Adjust Oscillation",
        ["Tooltip_ValleyKnob"] = "Drag: Horizontal for Oscillation, Vertical for Damping",
        ["Msg_CopySuccess"] = "Curve code copied to clipboard",
        ["Msg_PasteError"] = "Invalid curve code format.\nExample: 3442686 or 1.0, 3.33, 0.5",
        ["Msg_PasteErrorTitle"] = "Import Error",
        ["Msg_EmptyPresetName"] = "Please enter a preset name",
        ["Tooltip_InfoFormat"] = "Elastic Bezier ({0})\nAmplitude: {1:F2}\nOscillation: {2:F2}\nDamping: {3:F2}"
    };

    private static readonly Dictionary<string, string> ZhCn = new()
    {
        ["WindowTitle"] = "弹性贝塞尔编辑器",
        ["HeaderTitle"] = "弹性",
        ["Mode_EaseOut"] = "缓出",
        ["Mode_EaseIn"] = "缓入",
        ["Mode_EaseInOut"] = "缓入缓出",
        ["Prop_Amplitude"] = "强度",
        ["Prop_Oscillation"] = "振动次数",
        ["Prop_Damping"] = "衰减",
        ["Preview"] = "预览",
        ["Preset_Normal"] = "标准",
        ["Preset_Soft"] = "柔和",
        ["Preset_Strong"] = "强力",
        ["Preset_Custom"] = "自定义",
        ["CopyCode"] = "复制曲线代码",
        ["PasteCode"] = "粘贴曲线代码",
        ["Presets"] = "预设",
        ["Reset"] = "重置",
        ["ResetView"] = "重置视图 (恢复初始大小与位置)",
        ["SavePreset"] = "保存",
        ["DeletePreset"] = "删除预设",
        ["PresetNamePrompt"] = "预设名称",
        ["HelpHint"] = "拖动上方栏调整强度与范围 / 下方手柄调整振动次数与衰减",
        ["OK"] = "确定",
        ["Cancel"] = "取消",
        ["ContextMenu_Edit"] = "编辑弹性贝塞尔...",
        ["Tooltip_TopBarLeft"] = "上下拖动: 调整强度",
        ["Tooltip_TopBarRight"] = "拖动: 调整衰减与强度",
        ["Tooltip_ValleyAnchor"] = "左右拖动: 调整振动次数",
        ["Tooltip_ValleyKnob"] = "拖动: 左右调整振动次数，上下调整衰减",
        ["Msg_CopySuccess"] = "曲线代码已复制到剪贴板",
        ["Msg_PasteError"] = "无效的曲线代码格式。\n示例: 3442686 或 1.0, 3.33, 0.5",
        ["Msg_PasteErrorTitle"] = "读取错误",
        ["Msg_EmptyPresetName"] = "请输入预设名称",
        ["Tooltip_InfoFormat"] = "弹性贝塞尔 ({0})\n强度: {1:F2}\n振动次数: {2:F2}\n衰减: {3:F2}"
    };

    private static readonly Dictionary<string, string> ZhTw = new()
    {
        ["WindowTitle"] = "彈性貝茲編輯器",
        ["HeaderTitle"] = "彈性",
        ["Mode_EaseOut"] = "緩出",
        ["Mode_EaseIn"] = "緩入",
        ["Mode_EaseInOut"] = "緩入緩出",
        ["Prop_Amplitude"] = "強度",
        ["Prop_Oscillation"] = "振動次數",
        ["Prop_Damping"] = "衰減",
        ["Preview"] = "預覽",
        ["Preset_Normal"] = "標準",
        ["Preset_Soft"] = "柔和",
        ["Preset_Strong"] = "強力",
        ["Preset_Custom"] = "自訂",
        ["CopyCode"] = "複製曲線代碼",
        ["PasteCode"] = "貼上曲線代碼",
        ["Presets"] = "預設",
        ["Reset"] = "重設",
        ["ResetView"] = "重設檢視 (恢復初始大小與位置)",
        ["SavePreset"] = "儲存",
        ["DeletePreset"] = "刪除預設",
        ["PresetNamePrompt"] = "預設名稱",
        ["HelpHint"] = "拖曳上方列調整強度與範圍 / 下方控制點調整振動次數與衰減",
        ["OK"] = "確定",
        ["Cancel"] = "取消",
        ["ContextMenu_Edit"] = "編輯彈性貝茲...",
        ["Tooltip_TopBarLeft"] = "上下拖曳: 調整強度",
        ["Tooltip_TopBarRight"] = "拖曳: 調整衰減與強度",
        ["Tooltip_ValleyAnchor"] = "左右拖曳: 調整振動次數",
        ["Tooltip_ValleyKnob"] = "拖曳: 左右調整振動次數，上下調整衰減",
        ["Msg_CopySuccess"] = "曲線代碼已複製到剪貼簿",
        ["Msg_PasteError"] = "無效的曲線代碼格式。\n範例: 3442686 或 1.0, 3.33, 0.5",
        ["Msg_PasteErrorTitle"] = "讀取錯誤",
        ["Msg_EmptyPresetName"] = "請輸入預設名稱",
        ["Tooltip_InfoFormat"] = "彈性貝茲 ({0})\n強度: {1:F2}\n振動次數: {2:F2}\n衰減: {3:F2}"
    };

    public static string Get(string key)
    {
        var dict = CurrentLanguage switch
        {
            AppLanguage.English => En,
            AppLanguage.ChineseSimplified => ZhCn,
            AppLanguage.ChineseTraditional => ZhTw,
            _ => Ja
        };

        if (dict.TryGetValue(key, out var val)) return val;
        if (Ja.TryGetValue(key, out var fallback)) return fallback;
        return key;
    }

    public static string GetModeName(ElasticMode mode)
    {
        return mode switch
        {
            ElasticMode.EaseIn => Get("Mode_EaseIn"),
            ElasticMode.EaseInOut => Get("Mode_EaseInOut"),
            _ => Get("Mode_EaseOut")
        };
    }

    private static AppLanguage DetectLanguage()
    {
        try
        {
            // 1. YMM4 の YMMSettings.Language からの取得を試行
            var ymmSettingsType = Type.GetType("YukkuriMovieMaker.Settings.YMMSettings, YukkuriMovieMaker.Plugin");
            if (ymmSettingsType != null)
            {
                var instanceProp = ymmSettingsType.GetProperty("Default", BindingFlags.Public | BindingFlags.Static)
                                ?? ymmSettingsType.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
                object? settingsObj = instanceProp?.GetValue(null);
                if (settingsObj != null)
                {
                    var langProp = ymmSettingsType.GetProperty("Language", BindingFlags.Public | BindingFlags.Instance);
                    object? langVal = langProp?.GetValue(settingsObj);
                    if (langVal != null)
                    {
                        string langName = langVal.ToString() ?? "";
                        if (langName.Contains("ZhCn", StringComparison.OrdinalIgnoreCase)) return AppLanguage.ChineseSimplified;
                        if (langName.Contains("ZhTw", StringComparison.OrdinalIgnoreCase)) return AppLanguage.ChineseTraditional;
                        if (langName.Contains("EnUs", StringComparison.OrdinalIgnoreCase)) return AppLanguage.English;
                        if (langName.Contains("JaJp", StringComparison.OrdinalIgnoreCase)) return AppLanguage.Japanese;
                    }
                }
            }
        }
        catch { }

        // 2. システムの UI カルチャから判定
        string cultureName = CultureInfo.CurrentUICulture.Name;
        if (cultureName.StartsWith("zh-CN", StringComparison.OrdinalIgnoreCase) ||
            cultureName.StartsWith("zh-Hans", StringComparison.OrdinalIgnoreCase) ||
            cultureName.StartsWith("zh-SG", StringComparison.OrdinalIgnoreCase))
        {
            return AppLanguage.ChineseSimplified;
        }
        if (cultureName.StartsWith("zh-TW", StringComparison.OrdinalIgnoreCase) ||
            cultureName.StartsWith("zh-HK", StringComparison.OrdinalIgnoreCase) ||
            cultureName.StartsWith("zh-MO", StringComparison.OrdinalIgnoreCase) ||
            cultureName.StartsWith("zh-Hant", StringComparison.OrdinalIgnoreCase))
        {
            return AppLanguage.ChineseTraditional;
        }
        if (cultureName.StartsWith("ja", StringComparison.OrdinalIgnoreCase))
        {
            return AppLanguage.Japanese;
        }

        // デフォルトは英語（または日本語）
        return cultureName.StartsWith("en", StringComparison.OrdinalIgnoreCase) ? AppLanguage.English : AppLanguage.Japanese;
    }
}
