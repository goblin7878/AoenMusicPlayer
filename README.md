# 奥恩音乐播放器 / Aoen Music Player

在 **PEAK** 里听歌的 BepInEx 插件：支持网易云音乐、QQ 音乐、酷狗音乐；逐字 3D 歌词漂浮在山间或贴在岩壁上，联机时还能把歌分享给队友。

> 基于 NCC 沉浸式音乐 ImmersiveMusic 0.2.5 重建并继续维护，插件 GUID 保持 `com.ncc.immersivemusic`，旧配置和存档不受影响。

## 功能

- **三大音源**：网易云音乐、QQ 音乐、酷狗音乐；扫码登录、搜索、歌单、每日推荐
- **逐字 3D 歌词**：唱到的字从左到右亮起、浮起，长音放大变亮；支持翻译、简繁转换
- **贴岩壁歌词**：面前有平整岩壁时，歌词像投影一样贴上去
- **贴墙自动拉近**：岩壁挡在相机和歌词之间时，歌词自动压到眼前，屏幕字号保持不变
- **始终面向你**：无论怎么转身、绕到哪个角度，歌词都完整朝向你
- **多种歌词样式**：内置 9 种风格，可调字体、颜色、光效、动作，支持分享码
- **音质可选**：自动 / 128k / 192k / 320k（网易、QQ、酷狗均生效）
- **联机分享**
  - 队友能听到你放的歌，声音从你的角色身上传出
  - 队友歌声距离可选：45 米 / 100 米 / 200 米 / 300 米 / 全地图，双向生效
  - 自己没放歌时，同步显示队友正在放的歌的歌词
  - 也可以用语音分享，让没装 mod 的队友听到
- **其他**：左上角正在播放卡片、低音律动、游戏音乐自动压低、电脑播放器歌词跟随

## 使用方式

1. 安装 **BepInEx 5**（PEAK 的 BepInExPack）
2. 从 [Releases](../../releases) 下载，或自行编译后，把 `ImmersiveMusic.dll` 放进：
   ```
   PEAK/BepInEx/plugins/AoenMusicPlayer/
   ```
   如果保留了旧版文件夹，`ImmersiveMusic.Bridge.exe`、`icon.png`、`manifest.json` 一起放在同一目录即可
3. 启动游戏，按 **M** 打开播放器
4. 在面板里扫码登录网易云 / QQ 音乐 / 酷狗，然后搜索或选择歌单播放

### 游戏内设置

| 分组 | 设置 | 说明 |
|---|---|---|
| 位置 | 贴墙自动拉近 | 开关贴墙拉近功能 |
| 播放 | 音质 | 自动 / 128k / 高 192k / 极高 320k |
| 联机 | 队友歌声距离 | 45m / 100m / 200m / 300m / 全图 |
| 联机 | 同步队友歌词 | 自己没放歌时显示队友歌曲的歌词 |

关闭「听队友的歌」后，无论自己有没有放歌，都不会显示队友歌词。

## 编译

需要 .NET SDK（用于 `net472` 目标）和 PEAK 游戏目录。

```powershell
dotnet build -c Release
```

- 所有 Unity / BepInEx 引用来自 csproj 里的 `GameDir`，默认 `F:\SteamLibrary\steamapps\common\PEAK`，按自己的路径修改
- 编译后会尝试自动覆盖 `BepInEx\plugins\AoenMusicPlayer\ImmersiveMusic.dll`；游戏运行时先退出，或加 `-p:SkipDeploy=true`
- 反编译兼容层在 `Shims.cs`，构建细节见源码注释

## 项目结构

```
ImmersiveMusic.Core/        网络、音源、歌词解析
ImmersiveMusic.UnityLayer/  世界内歌词、播放器
ImmersiveMusic.Peak/        BepInEx 入口、面板、联机
Shims.cs                    反编译重建的编译兼容层
```

## 说明

- 游戏运行时只支持 MP3 / OGG / WAV 等格式，**不提供无损档**，最高 320k
- 联机功能需要双方都安装本 mod；距离设置会随播放状态一起广播
- 本项目仅用于 PEAK 游戏内的音乐播放，请遵守各音乐平台的服务条款