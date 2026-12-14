# タスクリスト: 多言語化・UI英語表記整理・テーマカラー連動

- [x] 1. 多言語化マネージャー (AppLocalization.cs / Localization.cs) の作成
  - [x] 4言語（日本語、英語、中国語簡体字、中国語繁体字）辞書定義
  - [x] カルチャ自動検出ロジック（YMM4言語設定 / OS言語）
- [x] 2. UIの多言語化および英語併記の整理
  - [x] ElasticBezierEditorWindow.xaml のテキスト整理・バインディング（英語併記を廃止しすっきり統一）
  - [x] ElasticBezierEditorWindow.xaml.cs (ViewModel) のローカライズ対応
- [x] 3. 初期白色＋YMM4テーマカラー連動の実装
  - [x] メインカーブの初期白色化 (#FFFFFF)
  - [x] YMM4/Windowsアクセントカラーの動的検出と適用
- [x] 4. YMM4コンテキストメニュー・ツールチップの多言語対応
  - [x] ContextMenuOpenedPatch.cs の多言語化
  - [x] ElasticEasingConsts.cs のツールチップ多言語化
- [x] 5. ビルド・動作検証（0エラー・0警告で成功）