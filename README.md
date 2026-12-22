# TrayIconCleaner

轻量级 Windows 托盘幽灵图标自动清理工具。每隔 60 秒刷新传统通知区域，不移动实际鼠标、不重启 Explorer、不需要管理员权限。

A lightweight Windows utility that refreshes classic notification-area toolbars to remove stale icons automatically.

## 使用 / Usage

1. 下载 Actions 构建产物（如已生成），或克隆仓库并运行 `scripts/Build.cmd`。
2. 将 EXE 和安装、卸载脚本放在固定目录。
3. 在 CMD 中运行 `TrayIconCleaner.exe --once` 验证清理效果。
4. 运行 `Install.cmd`，启动程序并注册当前用户登录启动项。
5. 运行 `Uninstall.cmd` 停止程序并移除启动项。

## 参数 / Arguments

| Argument | Function |
|---|---|
| (none) | Background refresh every 60 seconds |
| --once | Refresh once |
| --install | Register login startup and launch |
| --stop | Stop background instance |
| --uninstall | Remove startup and stop |

## 兼容性 / Compatibility

Windows 10 classic tray; installed .NET Framework 4.x required. Windows 11 is not guaranteed. The tool sends WM_MOUSEMOVE to Explorer-owned toolbars; hidden overflow must exist and be laid out. Synthetic messages may trigger tooltips. All stale icons may be affected, not just Tencent App Store. The tool does not prevent applications from creating stale icons. Runtime behavior on Windows remains unverified.

## License

MIT.
