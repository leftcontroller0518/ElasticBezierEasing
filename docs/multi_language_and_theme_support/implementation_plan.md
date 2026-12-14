# 多言語化・UI英語表記整理・テーマカラー連動の実装計画

## 概要
1. **UIプロパティの日本語化**: 「強さ (Amplitude)」などの英語併記を廃止し、すっきりとした日本語（または選択言語）表記に統一します。
2. **多言語化（i18n）の導入**: 日本語（ja-JP）、英語（en-US）、中国語簡体字（zh-CN）、中国語繁体字（zh-TW）の4言語に対応します。YMM4の言語設定およびシステムカルチャに応じて自動切り替えを行います。
3. **初期白色＋YMM4テーマカラー連動**: イージング曲線を初期状態で美しい白色（`#FFFFFF`）にしつつ、YMM4/Windowsのアクセントカラー（テーマカラー）を取得してボタンやプレビュー、ハイライト要素へ自然に連動・調和させます。

---

## 提案する変更内容

### 1. 多言語化マネージャー（新規追加）
#### [NEW] [Localization.cs](file:///d:/YMM4plugins/ElasticBezierEasing/ElasticBezierEasing/ElasticBezierEasing/Core/Localization.cs)
- 日本語、英語、簡体字中国語、繁体字中国語の翻訳辞書を保持。
- `CultureInfo.CurrentUICulture` または YMM4 の言語設定（`YMMSettings.Language`）を自動検出し、適切な言語リソースを提供。
- XAML および ViewModel、パッチ（ツールチップ・右クリックメニュー）から簡単にバインド・参照できる仕組みを提供。

---

### 2. UI・ViewModel のローカライズ＆英語表記整理
#### [MODIFY] [ElasticBezierEditorWindow.xaml](file:///d:/YMM4plugins/ElasticBezierEasing/ElasticBezierEasing/ElasticBezierEasing/UI/ElasticBezierEditorWindow.xaml)
- 「強さ (Amplitude)」→「強さ」（英語環境では「Amplitude」）のように単一言語で分かりやすく表示。
- ウィンドウタイトル、ヘッダー、操作ヒント、ボタン、プリセットポップアップ、コンテキストメニューのテキストをすべて多言語化リソースにバインド。
- メインカーブの Stroke を初期白色（`#FFFFFF`）に設定し、テーマカラーブラシに対応。

#### [MODIFY] [ElasticBezierEditorWindow.xaml.cs](file:///d:/YMM4plugins/ElasticBezierEasing/ElasticBezierEasing/ElasticBezierEasing/UI/ElasticBezierEditorWindow.xaml.cs)
- テーマカラー検出ロジック（`ThemeHelper`）を追加：
  - Windows/YMM4のアクセントカラーを取得し、アクセントボタン（OKボタン、選択中ラジオボタン、プレビュー球、グロー効果）に適用。
  - 初期カーブカラーは白（`#FFFFFF`）とし、上品なルック＆フィールを実現。
- ViewModel のプロパティ名・表示テキスト（`AmplitudeText`、モード名、ツールチップ等）を多言語リソース連動に改修。

---

### 3. YMM4 メニュー・ツールチップの多言語対応
#### [MODIFY] [ElasticEasingConsts.cs](file:///d:/YMM4plugins/ElasticBezierEasing/ElasticBezierEasing/ElasticBezierEasing/Core/ElasticEasingConsts.cs)
- ツールチップ（`GetTooltip`）内の「強さ (Amp):」などを「強さ:」に変更し、現在の表示言語に合わせたテキストを生成。

#### [MODIFY] [ContextMenuOpenedPatch.cs](file:///d:/YMM4plugins/ElasticBezierEasing/ElasticBezierEasing/ElasticBezierEasing/Patches/ContextMenuOpenedPatch.cs)
- イージング選択時の右クリックメニュー「エラスティックベジェの編集...」を各言語（英語: "Edit Elastic Bezier...", 簡体字: "编辑弹性贝塞尔...", 繁体字: "編輯彈性貝茲..."）で表示。

---

## 検証手順

1. **ビルド検証**:
   - `dotnet build` を実行し、コンパイルエラーや警告がないことを確認。
2. **言語切り替え検証**:
   - 日本語環境での表示確認（「強さ」「振動回数」「減衰」「イーズアウト」等）。
   - 英語、簡体字、繁体字のカルチャ切り替え時の表示確認。
3. **テーマカラー検証**:
   - 初期状態でカーブが純白（#FFFFFF）で表示されること。
   - YMM4/Windowsのアクセントカラーに応じたハイライト色が適用されること。

