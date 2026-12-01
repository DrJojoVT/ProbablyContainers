using System.Collections.Generic;
using System.ComponentModel;
using ProbablyContainers;
using ProbablyHelpful;
using UnityEngine;
using System.Linq;

namespace ProbablyContainers
{
    class StackedPilkCrate : ProbablyHelpfulItem, IProbablyHelpfulContainer
    {
        public override string ModId => ProbablyContainersPlus.MOD_ID;
        public override string ItemIdBase => "pilk_crate_stacked";

        public override void Customize()
        {
            SetNameLocalized();
            SetDescriptionLocalized();
            SetValue(5);
            SetSolidShape(3, 5);
            Tag.AddBrevage();
            CanSelfActivate(true);
            OnSelfActivate(SeparatePilkCrate);
        }

        public void CustomizeContainer()
        {
            IProbablyHelpfulContainer containerItem = this;
            GameInventory inventory = containerItem.CreateContainer(8, 9, allowAllItems: false);
            containerItem.SetAsPrecontainer();
            containerItem.ContainerOpenSound(AudioHelper.OPEN_MACHINE_LIGHT);
            containerItem.ContainerCloseSound(AudioHelper.CLOSE_MACHINE_LIGHT);
            containerItem.ContainerAllowedItems(PilkCrate.ProcessedFoods);
            containerItem.ModifySpriteFromInventory(BuildPilkStackedSprites);
        }
        
        private static List<ItemSpriteModifier> BuildPilkStackedSprites(GameInventory inventory)
        {
            var prefix = ProbablyContainersPlus.MOD_ID + ".pilk_crate_";
            var modifiers = new List<ItemSpriteModifier>();
            var vectors2 = ProbablyHelpfulHelper.GetVectorPatter79(6, 5, 12, 8, 2, 3);
            var vectors1 = ProbablyHelpfulHelper.GetVectorPatter79(6, 31, 12, 8, 2, 3);
            vectors1.AddRange(vectors2);
            var peat = inventory.childItems.Count(item => item.identifier == "processed_meat");
            var peatIndex = 0;
            var modifiers1 = ProbablyHelpfulHelper.GetItemSpriteModifiersFromInventory(
                    (item, index) =>
                    {
                        var i2 = index - (peatIndex / 2);
                        Sprite sprite;
                        if (item.identifier == "processed_meat")
                        {
                            if (peatIndex % 2 == 0 && peat > peatIndex + 1)
                            {
                                sprite = CustomUIManager.Instance.GetModSprite(ProbablyContainersPlus.MOD_ID, prefix + "processed_meat2", true);
                            } else if (peatIndex % 2 == 0)
                            {
                                sprite = CustomUIManager.Instance.GetModSprite(ProbablyContainersPlus.MOD_ID, prefix + "processed_meat1", true);
                            } else
                            {   // Even number: skip
                                peatIndex++;
                                return default;
                            }
                            peatIndex++;
                        } else
                        {
                            sprite = CustomUIManager.Instance.GetModSprite(ProbablyContainersPlus.MOD_ID, prefix + item.identifier, true);
                        }
                        if (sprite == null) return default;
                        var pos = vectors1.ElementAtOrDefault(i2);
                        return new ItemSpriteModifier(sprite, pos, priority: index);
                    }, inventory
                );
            modifiers.AddRange(modifiers1);
            var pilk_overlay_sprite = CustomUIManager.Instance.GetModSprite(ProbablyContainersPlus.MOD_ID, prefix + "stacked_front", true);
            var origin = new Vector2(0,0);
            modifiers.Add(new ItemSpriteModifier(pilk_overlay_sprite, origin, priority: int.MaxValue));
            return modifiers;
        }
        
        private static void SeparatePilkCrate(GameItem stackedCrates, GameInventory inventory)
        {
            GameItem crate1;
            string pilkCrateId = ProbablyContainersPlus.MOD_ID + ".pilk_crate";
            if (!ProbablyHelpfulHelper.TryCreateItem(pilkCrateId, inventory, out crate1)) return;
            inventory.Expel(stackedCrates);
            GameItem crate2 = ModHelper.SpawnItem(pilkCrateId);
            ProbablyHelpfulHelper.MoveItemTo(crate2, inventory);
            ProbablyHelpfulHelper.MoveContents(stackedCrates, crate1);
            ProbablyHelpfulHelper.MoveContents(stackedCrates, crate2);
            stackedCrates.Destroy();
        }
        
    }
}