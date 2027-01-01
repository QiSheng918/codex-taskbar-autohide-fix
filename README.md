# CodexTaskbarFix

CodexTaskbarFix is an independent Windows utility that helps restore access to the auto-hidden taskbar when the Codex desktop app is maximized.

## Background

With taskbar auto-hide enabled, moving the pointer to the bottom of the screen normally reveals the taskbar. On affected systems, it can stay hidden while Codex is maximized, making it harder to switch apps with the mouse.

Windows places the taskbar behind an active window marked as full-screen. CodexTaskbarFix listens for window events and calls `ITaskbarList2::MarkFullscreenWindow(hwnd, false)` on a maximized Codex window in the foreground. This clears the explicit mark and lets Windows apply its automatic full-screen detection while keeping your taskbar settings. [Microsoft documentation for `MarkFullscreenWindow`](https://learn.microsoft.com/en-us/windows/win32/api/shobjidl_core/nf-shobjidl_core-itaskbarlist2-markfullscreenwindow)

## Install and run

The utility targets the packaged Windows version of Codex with package family `OpenAI.Codex_2p2nqsd0c76g0`.

1. Download `CodexTaskbarFix.exe` from [Releases](https://github.com/QiSheng918/codex-taskbar-autohide-fix/releases) or build it from source using the command below.
2. Save it in a folder you want to keep and double-click it. It runs in the background without a tray icon. You can find it in Task Manager under **Details**.
3. With taskbar auto-hide enabled, maximize Codex and move the pointer to the bottom of the screen to check that the taskbar appears.

### Start at sign-in (optional)

Press **Win+R**, enter `shell:startup`, and add a shortcut to `CodexTaskbarFix.exe` in the folder that opens.

### Stop or remove

To stop the utility, end `CodexTaskbarFix.exe` under **Details** in Task Manager. To remove the portable copy, also delete the shortcut from `shell:startup` if you created one, then delete the executable.

If you previously installed the utility through the original setup, use its entry in **Settings > Apps > Installed apps** (`Codex 任务栏自动隐藏修复`).

## Build from source

Clone the repository or choose **Code > Download ZIP** and extract it. Open PowerShell in the folder containing `CodexTaskbarFix.cs` and run the compiler from .NET Framework 4.x:

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /reference:System.Windows.Forms.dll /resource:LICENSE,LICENSE /out:CodexTaskbarFix.exe CodexTaskbarFix.cs
```

The command creates `CodexTaskbarFix.exe` in the current folder.

## License

This project is available under the [MIT License](LICENSE).
