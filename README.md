# CodexTaskbarFix

CodexTaskbarFix is an independent Windows utility for a specific issue with the Codex desktop app. When Codex is maximized, moving the pointer to the bottom of the screen can fail to reveal the auto-hidden taskbar.

The utility watches for focus, restore, and window layout changes. When the foreground window belongs to Codex and is maximized, it calls `ITaskbarList2::MarkFullscreenWindow(hwnd, false)` to clear the window's full-screen flag. Windows continues to use your existing taskbar settings.

## Using the installed utility

The installed utility starts when you sign in to Windows and runs in the background without a tray icon. It stays running after you close Codex. The executable and source are stored in `%LOCALAPPDATA%\CodexTaskbarFix`.

- **Stop it temporarily.** Open Task Manager, go to **Details**, and end `CodexTaskbarFix.exe`.
- **Start it again.** Press **Win+R**, enter `shell:startup`, and double-click the **CodexTaskbarFix** shortcut.

## Uninstalling

Open **Settings > Apps > Installed apps**, search for `Codex 任务栏自动隐藏修复`, and select **Uninstall**. You can also search the Start menu for `卸载 Codex 任务栏自动隐藏修复`.

When you confirm, the uninstaller stops the utility and removes its startup shortcut, Start menu entries, and installed files. Your Codex installation and chat history are preserved.
