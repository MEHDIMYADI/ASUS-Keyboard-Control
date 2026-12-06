# ASUS Keyboard Control

A tiny Windows utility that controls the **keyboard backlight of ASUS laptops** — without installing the full Armoury Crate / MyASUS suite.

Set the backlight to **Off / Low / Medium / High** with one click, and optionally install a scheduled task that **turns the backlight off automatically at every logon**.

> **Disclaimer:** This is an unofficial, community project. It is not affiliated with, endorsed by, or supported by ASUSTeK Computer Inc. ASUS is a trademark of its respective owner. Use at your own risk.

## Features

- One-click backlight control: **OFF**, **LOW**, **MEDIUM**, **HIGH**
- **Auto-OFF at logon** — installs / removes a Windows Task Scheduler task (works on battery too)
- Responsive UI (WMI calls run off the UI thread)
- Clear error messages instead of silent failures
- No telemetry, no network access, no background service

## Requirements

| Requirement | Details |
|---|---|
| OS | Windows 10 / 11 |
| Hardware | An ASUS laptop with a backlit keyboard |
| Driver | **ASUS System Control Interface** (ATK / ACPI WMI driver) installed |
| Runtime | [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) (or the SDK to build from source) |
| Privileges | **Administrator** (the app requests elevation via its manifest) |

## Build from source

```powershell
git clone https://github.com/mehdimyadi/AsusKeyboardControl.git
cd AsusKeyboardControl

# Debug build
dotnet build

# Release build, ready to copy anywhere
dotnet publish -c Release -r win-x64 --self-contained false -o publish
```

You can also open `AsusKeyboardControl.vbproj` in Visual Studio 2022 and press **F5** (start Visual Studio as administrator, or accept the UAC prompt).

## Usage

1. Start `AsusKeyboardControl.exe` and accept the UAC prompt.
2. Click **OFF / LOW / MEDIUM / HIGH** to change the backlight.
3. Click **INSTALL AUTO-OFF** to create a scheduled task named `AsusKbdAutoOff`. At every logon it starts the app with the `silent-off` argument, which turns the backlight off and exits without showing a window.
4. Click **REMOVE AUTO-OFF** to delete that task again.

> The scheduled task points to the exe's **current location**. If you move the exe, click *INSTALL AUTO-OFF* again.

You can also run it from a terminal:

```powershell
AsusKeyboardControl.exe silent-off
```

## How it works

The ASUS ACPI driver exposes a WMI class that the app calls through `System.Management`:

| Item | Value |
|---|---|
| Namespace | `ROOT\WMI` |
| Class | `AsusAtkWmi_WMNB` |
| Method | `DEVS(Device_ID, Control_status)` |
| `Device_ID` | `0x00050021` (keyboard backlight) |
| `Control_status` | `0x80` = off, `0x81` = low, `0x82` = medium, `0x83` = high |
| Return value | `1` = success |

## Project structure

| File | Purpose |
|---|---|
| `AsusBacklight.vb` | WMI backend (no UI code) |
| `AutoOffTask.vb` | Creates / removes the logon scheduled task |
| `OperationResult.vb` | Small success/failure result type shared by the backend classes |
| `ApplicationEvents.vb` | Handles `silent-off` mode before any window is created |
| `Form1.vb` | Main window |

## Troubleshooting

| Message | Cause / fix |
|---|---|
| *No active ASUS WMI instance was found* | Not an ASUS laptop, or the **ASUS System Control Interface** driver is missing. Install it from your model's ASUS support page. |
| *Access denied* | Start the app as administrator. |
| *DEVS result = 0 (or another value)* | The firmware rejected the command; your model may use a different device ID or may not have a backlit keyboard. |
| Backlight turns on again after logon | Another ASUS tool may be restoring its own setting. Disable it, or reinstall Auto-OFF. |

## License

Released under the [MIT License](LICENSE).

Copyright (c) 2026 [Mehdi Dimyadi](https://github.com/mehdimyadi)
