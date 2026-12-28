using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace Discarder
{
    [BepInPlugin("com.tyfon.discarder", "Tyfon.Discarder", "6.0.0")]
    [BepInDependency("com.tyfon.uifixes", BepInDependency.DependencyFlags.SoftDependency)]
    public class Plugin : BasePlugin
    {
        public override void Load()
        {
            ContextMenuPatches.Enable();
            DiscardPatches.Enable();
        }
    }
}
