using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;

namespace MemoryMarker
{
    [BepInPlugin("com.cmance.memorymarker", "Memory Marker", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource LogSource { get; private set; }
        
        private void Awake()
        {
            LogSource = Logger;
            Logger.LogInfo("Memory Marker plugin loaded!");
            
            // Initialize configuration
            InitializeConfig();
            
            Logger.LogInfo("Memory Marker plugin initialized successfully!");
        }
        
        private void InitializeConfig()
        {
            // Configuration example - can be expanded later
            // var exampleSetting = Config.Bind("General", "ExampleSetting", true, "Description of setting");
        }
    }
}
