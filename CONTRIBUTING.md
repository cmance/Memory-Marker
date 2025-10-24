# Contributing to Memory Marker

Thank you for your interest in contributing to Memory Marker!

## Development Setup

1. **Install Prerequisites**
   - Visual Studio 2019+ or JetBrains Rider
   - .NET Framework 4.7.2 SDK
   - Single Player Tarkov (SPT-AKI) installed

2. **Configure Build Environment**
   
   Copy `local.props.example` to `local.props` and update the paths:
   ```bash
   cp local.props.example local.props
   ```
   
   Edit `local.props` to point to your SPT installation:
   ```xml
   <SPT_REFERENCES>C:\Your\Path\To\SPT\EscapeFromTarkov_Data</SPT_REFERENCES>
   <SPT_PLUGINS>C:\Your\Path\To\SPT\BepInEx\plugins</SPT_PLUGINS>
   ```

3. **Build the Project**
   ```bash
   dotnet build
   ```
   
   If `SPT_PLUGINS` is configured, the DLL will be automatically copied to your plugins folder.

## Project Structure

```
Memory-Marker/
├── Plugin.cs                 - Main BepInEx plugin entry point
├── MemoryMarkerHelper.cs     - Helper class for mod functionality
├── MemoryMarker.csproj       - Project configuration
├── package.json              - SPT mod metadata
├── Directory.Build.props     - Build configuration
└── local.props.example       - Example local settings
```

## Adding Features

1. **Using BepInEx Configuration**
   ```csharp
   // In Plugin.cs InitializeConfig method:
   var mySetting = Config.Bind("General", "MySetting", defaultValue, "Description");
   ```

2. **Using Harmony Patches**
   ```csharp
   // Create a new class for patches:
   [HarmonyPatch(typeof(TargetClass), "MethodName")]
   public class MyPatch
   {
       [HarmonyPrefix]
       public static void Prefix()
       {
           Plugin.LogSource.LogInfo("Patch executed!");
       }
   }
   ```

3. **Logging**
   ```csharp
   Plugin.LogSource.LogInfo("Info message");
   Plugin.LogSource.LogWarning("Warning message");
   Plugin.LogSource.LogError("Error message");
   ```

## Testing

1. Build the project
2. Launch SPT
3. Check `BepInEx/LogOutput.log` for mod messages
4. Verify functionality in-game

## Code Style

- Use meaningful variable and method names
- Add XML documentation comments for public methods
- Follow C# naming conventions
- Keep methods focused and single-purpose

## Submitting Changes

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request with a clear description of changes

## Need Help?

- Check the [SPT-AKI Documentation](https://dev.sp-tarkov.com/)
- Review [BepInEx Documentation](https://docs.bepinex.dev/)
- Open an issue for questions or bugs
