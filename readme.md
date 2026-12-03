# Mute mic

Mute default capture device (typically microphone) using tray icon click or custom shortcut.

Requires .NET Framework 4.8 (included in Windows 10 1903+ and Windows 11).

![Image](img.png?raw=true "Image")

### Download binary

[Direct link to latest version](https://github.com/Anc813/MicMute/releases/latest/download/MicMute.exe)

[All versions](https://github.com/Anc813/MicMute/releases)

### Features

**Push-to-talk (since 0.1.0)**

Open "Hotkey" in the tray menu and check "Hold toggle hotkey for push-to-talk". Then the toggle hotkey works in two ways:

*   **Tap** (shorter than 300 ms): toggle the mic, as before.
*   **Hold**: the mic is on while you hold the key, and the tray icon is blue. When you release the key, the mic is muted.

It works with media keys too, for example the Mail key. In this mode MicMute takes the key for itself, so the Mail key does not open a mail app.

[How to add sound on mute / unmute](https://github.com/Anc813/MicMute/releases/tag/0.0.5)

### Troubleshooting

**Hotkey Issues in Full-Screen Applications or applications running with administrator privileges**

*   **Problem:** MicMute hotkeys might stop working when certain applications, particularly full-screen games (like Oxygen Not Included) or applications running with administrator privileges, are in the foreground. This can lead to the microphone staying on unexpectedly.
*   **Cause:** Windows security mechanisms can prevent hotkey signals from reaching applications running with standard user privileges when an application with administrator privileges is active.
*   **Solution:** Run `MicMute.exe` with administrator rights. This allows MicMute to receive hotkey signals regardless of which application is currently active or its privilege level. To do this, right-click the `MicMute.exe` file and select "Run as administrator". For persistent use, you can configure the executable or a shortcut to always run as administrator.
*   **See this comment for auto starting as administrator:**  https://github.com/Anc813/MicMute/issues/48#issuecomment-2815416640

### Libraries that used in this project

Shortcut library https://github.com/AlexArchive/Shortcut

NAudio library https://github.com/naudio/NAudio

Costura.Fody https://github.com/Fody/Costura

Icons from  flaticon.com [one](https://www.flaticon.com/free-icon/microphone-black-shape_25682#term=mic&page=1&position=1 "one") [two](https://www.flaticon.com/free-icon/microphone-off_25632#term=mic&page=1&position=3 "two")

