# タスクリスト: YMM4テーマ連動（ダーク/ライト/アクセントカラー動的切り替え）

- [x] 1. YMM4テーマ検出マネージャーの実装
  - [x] YMM4メインウィンドウ、Application.Current.Resources、YMMSettings、およびWindowsレジストリからのダーク/ライトモード判定
  - [x] YMM4/Windowsのアクセントカラー（AccentBrush / AccentColor）の動的取得と明度最適化
- [x] 2. エディタウィンドウのテーマ動的リソース化
  - [x] ElasticBezierEditorWindow.xaml の固定色を DynamicResource (Theme.*) に置き換え
  - [x] ダークテーマ用パレットとライトテーマ用パレットの定義と動的切り替えロジックの実装
  - [x] グラフキャンバス（背景、グリッド線、0/1基準線、ゴースト線、メインカーブ、ハンドルノブ）のテーマ連動
- [x] 3. ビルドと動作検証（0エラー・0警告で成功）