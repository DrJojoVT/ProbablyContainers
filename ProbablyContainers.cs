using System.Collections.Generic;
using System.Linq;
using ProbablyHelpful;

namespace ProbablyContainers
{
    public class ProbablyContainersPlus : IMod
    {
        public static string MOD_ID = "containers_plus";
        public static ModLog Logger { get; private set; }
        public void Init(ModManifest manifest)
        {
            Logger = new ModLog(manifest);
            Logger.Log("Mod: Loaded: Probably Containers+!");
            InitItems();
        }

        public void InitItems()
        {
            ItemCollection.AddItems(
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
            ItemCollection.RegisterItems(directory, MOD_ID);
            ItemCollection.RegisterOnDirectSell(PilkCrate.DirectSell);
            ItemCollection.RegisterOnDirectSell(PillBottle.DirectSell);
            ItemCollection.RegisterOnDirectSell(VialRack.DirectSell);
            ItemCollection.RegisterOnDirectSell(Wallet.DirectSell);
        }
    }
}