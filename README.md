# 悬浮歌词 Lite · PeakDangoMusicLite 1.0.0

基于 PeakDangoMusic 1.3.3 的独立轻量版，为 PEAK 3.2.0（Windows Mono）提供同步悬浮歌词。作者布洛芬（ZHIZHU4410 / BLF4410），Codex 辅助开发。

## 使用

- 支持 BLF / LX 本机 API、原版网易云音乐的可选本地连接助手。
- Dango 地图两侧世界歌词，默认固定世界位置，转动视角时自然移出画面。菜单、机场、加载界面自动切换为屏幕歌词。
- 支持整句、单词、逐字整句，翻译、字体、尺寸、距离、光晕、抖动及入场和退场动画可调。
- 使用 PEAK 的游戏选项入口，设置自动保存。

## 安装

需要 Windows x64、PEAK Mono 与 BepInEx 5。

1. 退出游戏并完整解压 `PeakDangoMusicLite-1.0.0-complete.zip`。
2. 运行「一键安装.cmd」，选择 PEAK.exe。
3. 如果已安装完整版悬浮歌词，请先在模组管理器中禁用完整版，或备份并移出其 `PeakDangoMusic.dll`。Lite 与完整版共用同一个游戏功能，选择一个启用。
4. 启动游戏，在「游戏选项 → 悬浮歌词 Lite → 打开设置」选择播放器来源。BLF/LX 默认端口 23330。原版网易云无进度时可使用包内「启动网易云歌词连接.cmd」。

手动安装时将包内 `BepInEx/plugins/PeakDangoMusicLite.dll` 和 `PeakDangoMusicLite` 文件夹复制到当前模组配置的 plugins 目录。Lite 使用独立的配置文件 `BepInEx/config/local.peak.dangomusic.lite.cfg`。

详见[安装说明](packaging/安装说明.md)、[源码](SOURCE.md)和[验证记录](VERIFICATION.zh-CN.md)。

## 构建

```powershell
.\build.ps1 -GameRoot "D:\SteamLibrary\steamapps\common\PEAK"
python tools/package.py
```

构建需要 .NET SDK 10；完整包内包含可选的网易云连接助手。原项目及开源声明见 [NOTICE.md](NOTICE.md) 和 GPL-3.0 [LICENSE](LICENSE)。
