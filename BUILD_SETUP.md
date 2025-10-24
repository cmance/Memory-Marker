# Example Build Configuration
# Copy this file and adjust paths for your system

## Windows PowerShell
# Set these environment variables before building:
# $env:SPT_REFERENCES = "C:\SPT\EscapeFromTarkov_Data"
# $env:SPT_PLUGINS = "C:\SPT\BepInEx\plugins"

## Windows Command Prompt
# set SPT_REFERENCES=C:\SPT\EscapeFromTarkov_Data
# set SPT_PLUGINS=C:\SPT\BepInEx\plugins

## Linux / Mac
# export SPT_REFERENCES="/path/to/SPT/EscapeFromTarkov_Data"
# export SPT_PLUGINS="/path/to/SPT/BepInEx/plugins"

## Expected Directory Structure
# SPT_REFERENCES should point to a directory containing:
# - Managed/Assembly-CSharp.dll
# - Managed/UnityEngine.dll
# - Managed/UnityEngine.CoreModule.dll
# - BepInEx/core/BepInEx.dll
# - BepInEx/core/0Harmony.dll

## Alternative: Create a local.props file (not tracked by git)
# Create a file named "local.props" in the project root:
# <Project>
#   <PropertyGroup>
#     <SPT_REFERENCES>C:\SPT\EscapeFromTarkov_Data</SPT_REFERENCES>
#     <SPT_PLUGINS>C:\SPT\BepInEx\plugins</SPT_PLUGINS>
#   </PropertyGroup>
# </Project>
