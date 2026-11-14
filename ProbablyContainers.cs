using System.Collections.Generic;
using System.Linq;
using ProbablyHelpful;

namespace ProbablyContainers
{
    public class ProbablyContainersPlus : IMod
    {
        public static string MOD_ID = "containers_plus";
        public static ModLog Logger { get; private set; }
        public ItemCollection Items;
        public void Init(ModManifest manifest)
        {
            Logger = new ModLog(manifest);
            Logger.Log("Mod: Loaded: Probably Containers+!");
            InitItems();
        }

        public void InitItems()
        {
            Items = new ItemCollection(MOD_ID)
                .AddItems(
                    new PillBottle(),
                    new BigPillBottle(),
                    new VialRack(),
                    new SmugglersBook(),
                    new PilkCrate(),
                    new StackedPilkCrate(),
                    new Wallet()
                );
        }
        public void OnEnable()
        {
            ModHook.OnModItemDirectoryInit += RegisterItems;
        }
        public void OnDisable()
        {
            ModHook.OnModItemDirectoryInit -= RegisterItems;
        }

        public void RegisterItems(ModItemDirectory directory)
        {
            Items.RegisterItems(directory);
        }
    }
}