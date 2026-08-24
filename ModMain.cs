using MelonLoader;

[assembly: MelonInfo(typeof(BoxroomPlatformIcons.ModMain), "BOXROOM Platform Icons", "2.0.0", "MidgetBrony")]
[assembly: MelonGame("NestedLoop", "BOXROOM")]

namespace BoxroomPlatformIcons
{
    public class ModMain : MelonMod
    {
        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("BOXROOM Platform Icons loaded.");
        }
    }
}
