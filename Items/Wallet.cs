using System.Collections.Generic;
using System.ComponentModel;
using ProbablyContainers;
using ProbablyHelpful;
using UnityEngine;
using System.Linq;

namespace ProbablyContainers
{
    class Wallet : ProbablyHelpfulItem, IProbablyHelpfulContainer
    {
        public override string ModId => ProbablyContainersPlus.MOD_ID;
        public override string ItemIdBase => "wallet";
        public static List<string> WalletIds1 = ["lottery_ticket", "lottery_ticket_old"];
        public static List<string> WalletIds2 = ["food_stamp"];
        public static List<string> WalletTags2 = [TypeHelper.ACCESS_CARD];

        public override void Customize()
        {
            SetNameLocalized();
            SetDescriptionLocalized();
            SetValue(40);
        }

        public void CustomizeContainer()
        {
            IProbablyHelpfulContainer containerItem = this;
            var inventories = containerItem.CreateMultiContainerVertical(
                (6, 2, [], WalletIds1),
                (6, 4, WalletTags2, WalletIds2)
            );
            containerItem.SetAsPrecontainer();
            containerItem.ContainerOpenSound(AudioHelper.OPEN_MACHINE_LIGHT);
            containerItem.ContainerCloseSound(AudioHelper.CLOSE_MACHINE_LIGHT);
            // Lottery Tickets
            containerItem.ModifySpriteFromInventory(inventories[0], GetItemSpriteModifiersLottery);
            // Access Cards
            containerItem.ModifySpriteFromInventory(inventories[1], GetItemSpriteModifiersAccessCards);

        
        }

        public List<ItemSpriteModifier> GetItemSpriteModifiersLottery(GameInventory inventory)
        {
            var modifiers = new List<ItemSpriteModifier>();
            var pos = ProbablyHelpfulHelper.GetVectorPatter79(2, 1, 4, 1, 1, 6);
            var sprites = ProbablyHelpfulHelper.GetModSprites(ProbablyContainersPlus.MOD_ID, "containers_plus.wallet_", inventory.childItems.ToArray());
            for (var i = 0; i < pos.Count; i++)
            {
                var sprite = sprites.ElementAtOrDefault(i);
                if (sprite == null) continue;
                var position = pos.ElementAtOrDefault(i);
                var modifier = new ItemSpriteModifier(sprite, position, priority: i);
                modifiers.Add(modifier);
            }
            return modifiers;
        }

        public List<ItemSpriteModifier> GetItemSpriteModifiersAccessCards(GameInventory inventory)
        {
            var modifiers = new List<ItemSpriteModifier>();
            var pos = ProbablyHelpfulHelper.GetVectorPatter79(3, 7, 14, 4, 3, 2);
            var sprites = ProbablyHelpfulHelper.GetModSprites(ProbablyContainersPlus.MOD_ID, "containers_plus.wallet_", inventory.childItems.ToArray());
            for (var i = 0; i < pos.Count; i++)
            {
                var sprite = sprites.ElementAtOrDefault(i);
                if (sprite == null) continue;
                var position = pos.ElementAtOrDefault(i);
                var modifier = new ItemSpriteModifier(sprite, position, priority: i);
                modifiers.Add(modifier);
            }
            return modifiers;
        }

        public static void DirectSell(List<GameItem> directSellList)
        {
            var validItems = directSellList.Where(i => WalletTags2.Any(t => i.IsTag(t))).ToList();
            if (validItems.Count > 0 && RNG.Roll(validItems.Count * 30))
            {
                int contained = ProbablyHelpfulHelper.AddSellContainer<Wallet>(validItems);
                return;
            }
            StoreClient client = PlayerStore.Instance.currentClientInstance?.GetClientBlueprint();
            if (validItems.Count == 0 && client != null && (client.identifier is "thief" or "pettyThief"))
            {
                var walletId = ItemCollection.GetItem<Wallet>().ItemId;
                GameItem wallet = DirectoryMaster.Item(walletId);
                GraphUtils.TryAcceptAll(wallet, DirectoryMaster.Item("blank_keycard"));
                if (RNG.Roll(25))
                {
                    GraphUtils.TryAcceptAll(wallet, DirectoryMaster.Item("blank_keycard"));
                }
                PlayerStore.Instance.AddDirectSellingItemToTable(wallet, isOwend: false, isStolen: true);
                return;
            }
        }
    }

    
}