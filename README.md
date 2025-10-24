# Memory-Marker

Single Player Tarkov mod to help you level perception and attention.

## Description

Memory Marker is a BepInEx plugin for Single Player Tarkov (SPT-AKI) that helps players train their perception and attention skills.

## Prerequisites

- Single Player Tarkov (SPT-AKI) installed
- BepInEx 5.x (usually comes with SPT)
- .NET Framework 4.7.2 or higher
- Visual Studio 2019+ or JetBrains Rider (for building from source)

## Installation

1. Download the latest release from the releases page
2. Extract the `MemoryMarker.dll` file
3. Copy `MemoryMarker.dll` to `SPT_Install_Directory/BepInEx/plugins/`
4. Launch SPT and the mod will load automatically

## Building from Source

### Setup

1. Clone this repository
2. Set environment variables for your SPT installation:
   - `SPT_REFERENCES` - Path to your SPT Managed and BepInEx folders (e.g., `C:\SPT\EscapeFromTarkov_Data`)
   - `SPT_PLUGINS` - (Optional) Path to your SPT BepInEx plugins folder for automatic deployment (e.g., `C:\SPT\BepInEx\plugins`)

#### Windows (PowerShell)
```powershell
$env:SPT_REFERENCES = "C:\Path\To\SPT\EscapeFromTarkov_Data"
$env:SPT_PLUGINS = "C:\Path\To\SPT\BepInEx\plugins"
```

#### Windows (Command Prompt)
```cmd
set SPT_REFERENCES=C:\Path\To\SPT\EscapeFromTarkov_Data
set SPT_PLUGINS=C:\Path\To\SPT\BepInEx\plugins
```

### Build

```bash
dotnet build
```

If `SPT_PLUGINS` is set, the compiled DLL will automatically be copied to your plugins folder.

## Configuration

Configuration options will be available in `BepInEx/config/com.cmance.memorymarker.cfg` after first run.

## Features

(Features to be implemented)

## License

This project is licensed under the MIT License - see the LICENSE file for details.

