# WacomWirelessParser

OpenTabletDriver parser plugin for the Wacom ACK-40401 wireless receiver
(VID `056A`, PID `0084`), tested with the Intuos CTH-680 (other ACK-40401 tablets such as the CTH-470 are untested).

OpenTabletDriver does not detect the tablet through the wireless receiver
out of the box. This plugin parses the receiver's pen reports
(10 bytes, `02` + status/X/Y/pressure/hover) and express-key reports
(64 bytes, byte 3 bits 0-3), so pen, pressure, pen buttons, eraser and
express keys work wirelessly.

## Setup

1. Put `WacomWirelessParser.dll` in
   `%localappdata%\OpenTabletDriver\Plugins\WacomWirelessParser\`
2. Copy `CTH-680.json` to
   `%localappdata%\OpenTabletDriver\Configurations\`
   (it overrides the built-in CTH-680 configuration and adds the
   wireless receiver identifiers)
3. Restart OpenTabletDriver.

For battery level, install the
[WirelessKitAddon](https://github.com/Mrcubix/WirelessKitAddon) plugin.

## Build

Requires the .NET 10 SDK and `OpenTabletDriver.Plugin.dll` from an
OpenTabletDriver 0.6.x build placed next to the project (or adjust the
`HintPath` in the csproj).

```
dotnet build -c Release
```

## License

MIT
