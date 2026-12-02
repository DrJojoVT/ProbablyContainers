using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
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
            Logger.Log($"{manifest.Name} v{manifest.ModVersion} loaded.");
            InitItems();
            InitConfig(manifest);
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
            RegisterSettings();
        }

        ConfigEntry<string> PillBottleIds;
        ConfigEntry<string> VialRackIds;
        ConfigEntry<string> PilkCrateIds;
        ConfigEntry<string> WalletIds1;
        ConfigEntry<string> WalletIds2;

        public void InitConfig(ModManifest manifest)
        {
            ModConfig config = ModHelper.GetConfig(manifest.ID);
            PillBottleIds = config.Define("pill_bottle_ids", "", "Dr Jojo's Containers", () => "Pill Bottle IDs");
            VialRackIds = config.Define("vial_rack_ids", "", "Dr Jojo's Containers", () => "Vial Rack IDs");
            PilkCrateIds = config.Define("pilk_crate_ids", "", "Dr Jojo's Containers", () => "Pilk Crate IDs");
            WalletIds1 = config.Define("wallet_ids", "", "Dr Jojo's Containers", () => "Wallet IDs (Top Section)");
            WalletIds2 = config.Define("wallet_ids_2", "", "Dr Jojo's Containers", () => "Wallet IDs (Bottom Section)");
        }

        public void RegisterSettings()
        {
            PillBottle.PillsAndTablets.AddRangeToArray(PillBottleIds.Value.Split(','));
            VialRack.Vials.AddRangeToArray(VialRackIds.Value.Split(','));
            PilkCrate.ProcessedFoods.AddRangeToArray(PilkCrateIds.Value.Split(','));
            Wallet.WalletIds1.AddRange(WalletIds1.Value.Split(','));
            Wallet.WalletIds2.AddRange(WalletIds2.Value.Split(','));
            Logger.Log(WalletIds1.Value);
        }


    }
}