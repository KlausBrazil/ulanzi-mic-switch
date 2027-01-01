# Mic Switch for Ulanzi Deck

[Versão em português](README.pt-BR.md)

![3D illustration of an Ulanzi D200 showing the plugin keys](docs/preview.jpg)

Plugin for the Ulanzi D200, a stream deck with LCD keys. It switches between two microphones and mutes the one in use with a single key, without opening the Windows sound settings.

## Features

| Action | Tap | Hold |
|---|---|---|
| Switch microphone | Switches between microphones A and B | Mutes or unmutes the microphone |
| Mute microphone | Mutes or unmutes the microphone | Mutes or unmutes the microphone |

- The key color indicates the state: green for microphone A, blue for B and red for a muted microphone.
- Each microphone can be represented by one of four icons: microphone, headset, lapel mic or webcam.
- When only microphone A is set, the key returns to the device used previously.
- The change applies to all of Windows, including the default communication device.

## Installation

1. Download [`ulanzi-mic-switch-1.0.0.zip`](https://github.com/KlausBrazil/ulanzi-mic-switch/releases/latest).
2. Close Ulanzi Studio, including its icon in the notification area.
3. Extract the contents into `%APPDATA%\Ulanzi\UlanziDeck\Plugins`.
4. Open Ulanzi Studio and drag the actions onto the keys.

## Configuration

Microphones A and B, and the icon for each one, are selected in the key settings in Ulanzi Studio.

## Compatibility

Developed and tested on an Ulanzi D200, with Windows 11 and Ulanzi Studio 3.6. Windows 10 and other Ulanzi models with LCD keys may also work, but this has not been verified. The interface is available in English and Portuguese.

## MicHelper.exe component

The package includes `MicHelper.exe`, compiled from `helper/MicHelper.cs` and responsible for communicating with the Windows audio system. The file is not digitally signed and may trigger antivirus warnings. Alternatively, it can be built locally with `build.ps1`.

## Build

Requires [Node.js](https://nodejs.org). The following command, run in PowerShell, creates the `.zip` file in the `dist` folder:

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

## Related plugins

- [Now Playing for Ulanzi Deck](https://github.com/KlausBrazil/ulanzi-now-playing)
- [Recent Steam Games for Ulanzi Deck](https://github.com/KlausBrazil/ulanzi-steam-recent-games)
- [Power Controls for Ulanzi Deck](https://github.com/KlausBrazil/ulanzi-power-controls)
- [Claude Code Status for Ulanzi Deck](https://github.com/KlausBrazil/ulanzi-claude-code-status)
- [Antigravity Status for Ulanzi Deck](https://github.com/KlausBrazil/ulanzi-antigravity-status)

## License

Distributed under the [MIT](LICENSE) license. © Luis Gustavo (Klaus The Jackal). The `libs` folder comes from the [Ulanzi SDK](https://github.com/UlanziTechnology/UlanziDeckPlugin-SDK), under the Apache 2.0 license. Dependencies: ws (MIT).

Independent project, not affiliated with Ulanzi.
