using MelonLoader;
using SteamShelf;

[assembly: MelonInfo(typeof(BoxroomPlatformIcons.ModMain), "BOXROOM Platform Icons", "2.3.3", "MidgetBrony")]
[assembly: MelonGame("NestedLoop", "BOXROOM")]

namespace BoxroomPlatformIcons
{
    public class ModMain : MelonMod
    {
        public override void OnInitializeMelon()
        {
            PlatformIconRegistry.EnsureCustomIconFolder();

            SteamLibraryConfig config = SteamLibrarySystem.GetConfig();
            if (config != null)
                PlatformIconRegistry.Register(config);
        }
    }
}
