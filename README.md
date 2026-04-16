## ランキング機能について

本作品では、Unity WebGLで計測したスコアを
HTTP通信を用いてPHPに送信し、MySQLに保存しています。

保存されたデータはWeb側でランキングとして取得され、
JavaScriptによる非同期処理でリアルタイムに更新・表示されます。

※ セキュリティの観点から、サーバー側（PHP / DB）の
実ファイルは本リポジトリには含めていません。

Unity(WebGL)
   ↓ HTTP POST
PHP (save_score.php)
   ↓
MySQL
   ↑
PHP (get_ranking.php)
   ↓ JSON
JavaScript
   ↓
ランキング表示
