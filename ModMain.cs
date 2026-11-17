using MelonLoader;
using SteamShelf;

[assembly: MelonInfo(typeof(BoxroomPlatformIcons.ModMain), "BOXROOM Platform Icons", "2.3.2", "MidgetBrony")]
[assembly: MelonGame("NestedLoop", "BOXROOM")]

namespace BoxroomPlatformIcons
{
    public class ModMain : MelonMod
    {
        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("BOXROOM Platform Icons loaded.");
            PlatformIconRegistry.EnsureCustomIconFolder();

            SteamLibraryConfig config = SteamLibrarySystem.GetConfig();
            if (config != null)
                PlatformIconRegistry.Register(config);
        }
    }
}
