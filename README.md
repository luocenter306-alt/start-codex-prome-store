# Codex Prome 启动动画监听器

Windows 桌面上的 Codex 冷启动动画。登录 Windows 后，`Watch-Codex-Prome.exe` 可以常驻托盘。正常从开始菜单打开 Codex，监听器发现一次新的启动周期后调用 WPF 播放器，在 Codex 窗口上播放本地 MP4，并淡出交还窗口。开场结束后，可以开启一层低透明度的循环画面。

本仓库包含独立编译所需的商店版监听器、播放器源码、配置和管理脚本。仓库里的构建需要 Windows x64、可用的桌面 Explorer 会话及 .NET Framework 4.x 的 Windows 编译器和 WPF 程序集。目标是 Microsoft Store 安装的 Codex 桌面应用。实际播放还依赖 Windows 能解码选用的文件。

## 功能

| 功能 | 行为 |
| --- | --- |
| 开机登录后监听 | 启用脚本创建当前用户启动快捷方式，通过 Explorer 启动独立监视进程，并检查进程和心跳。 |
| 冷启动播放 | 结合 WMI 进程事件与 Windows 窗口事件识别 Codex 启动，事件不可用时通过轮询补充。一个启动周期只触发一次。Codex 已打开、在托盘中驻留或恢复窗口时保持当前会话，桌面主进程退出后可再次触发。 |
| 开场和转场 | 播放器读取本地 MP4 与转场时间，适配目标窗口。媒体打开失败、目标窗口关闭或超时时会结束开场层。播放时可按 Esc 跳过。 |
| 循环背景 | 配置第二个 MP4 后，可用托盘菜单调节循环画面透明度。设为零可关闭。 |
| 托盘和诊断 | 通过托盘查看状态、打开项目目录或退出。脚本可查看进程和心跳，命令行自检覆盖重复触发抑制、进程退出后重新触发等逻辑。 |
| 关闭自启动 | 禁用脚本撤销本项目的登录快捷方式并请求退出对应的监听器。仅退出当前监听进程可用退出脚本。 |

## 安装与启用

1. 克隆仓库到准备长期保留的本地目录。先将自己的 H.264 MP4 放到 `Shared/media/startup.mp4`。默认时间按约 8 秒的启动视频设置。
2. 在仓库根目录打开 Windows PowerShell，构建两个 EXE。检查 Codex 已安装并可从开始菜单打开。

   ```powershell
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Start-Codex-Prome-Store\Build.ps1
   ```

3. 启用当前用户的登录监听。这会设置启动快捷方式，并启动托盘监听器。如果电脑已有该项目的登录项，启用另一个安装目录会将该登录项移到新目录。

   ```powershell
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Start-Codex-Prome-Store\Enable-Official-Codex-Animation.ps1
   ```

4. 完全退出 Codex，再从开始菜单打开。已经打开的 Codex 窗口会被视为当前会话。

## 更换视频

在 `Start-Codex-Prome-Store/launcher.json` 修改下面的配置。相对路径以 `Start-Codex-Prome-Store` 为基准。

| 字段 | 说明 |
| --- | --- |
| `Video` | 开场 MP4，默认 `../Shared/media/startup.mp4`。 |
| `HoldAt`、`TransitionStart`、`TransitionEnd` | 播放与交接的时间点，单位为秒，保持递增。换成时长明显不同的视频时，应一并调整 `ScreenFrames` 的时间。 |
| `PlayerWidth`、`PlayerHeight` | 初始播放窗口尺寸，单位为像素。 |
| `Volume` | 开场音量，范围 0 至 1。 |
| `LoopVideo`、`LoopOpacity` | 循环画面路径和默认透明度。若启用，提供 `Shared/media/loop.mp4`，并将 `LoopOpacity` 设为 0 到 0.60 之间的正数。托盘调整后的个人设置可以覆盖此默认值。 |

`launcher.config.xml` 用于指定监听目标，默认使用 Microsoft Store 版 Codex 的应用 ID。更换开场后，下一次触发时播放器会重新读取 `launcher.json`。

## 日常管理

以下命令在仓库根目录运行。

```powershell
# 查看状态
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Start-Codex-Prome-Store\Get-Animation-WatcherStatus.ps1

# 退出当前监听进程
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Start-Codex-Prome-Store\Exit-Animation-Watcher.ps1

# 关闭登录自启并退出该监听进程
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Start-Codex-Prome-Store\Disable-Official-Codex-Animation.ps1
```

状态和诊断报告保存在 `%LOCALAPPDATA%\Start-Codex-Prome\Store\runtime`，例如 `watcher-status.json` 和 `watcher-events.tsv`。提交故障反馈前，请先检查日志中是否包含自己的路径、进程信息或其他本机数据。

## 构建与自检

`Start-Codex-Prome-Store/src/Watcher` 包含监听器、窗口识别和托盘逻辑，`StoreOverlayProgram.cs` 是播放入口。公共播放器及编译脚本放在 `Shared`，默认设置放在启动器子目录。

```powershell
$dir = (Resolve-Path .\Start-Codex-Prome-Store).Path
$watcher = Start-Process -FilePath "$dir\Watch-Codex-Prome.exe" -ArgumentList '--self-test' -Wait -PassThru
$overlay = Start-Process -FilePath "$dir\Prome-Store-Overlay.exe" -ArgumentList '--self-test' -Wait -PassThru
$watcher.ExitCode
$overlay.ExitCode
```

退出码均应为 `0`。播放器自检要求配置引用的视频存在。几何和触发逻辑自检通过后，可在自己的 Windows 桌面上用一次真实冷启动验证播放、淡出和托盘恢复。

## 后续优化

1. **托盘一键导入线稿视频。** 选原 MP4 后自动生成线稿版、预览、更新商店版配置，并提供一键回退。
2. **按视频自动设置交接时间。** 导入时检测片长、帧率、分辨率和音轨，避免短片沿用长片的转场参数。
3. **增加 Windows 构建检查。** 在 GitHub Actions 编译两个 EXE，运行触发和几何自检，检查发布包是否误带媒体、日志或个人配置。

项目来源与署名见 [第三方说明](THIRD_PARTY_NOTICES.md)。
