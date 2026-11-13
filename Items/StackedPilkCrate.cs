using System.Collections.Generic;
using System.ComponentModel;
using ProbablyContainers;
using ProbablyHelpful;
using UnityEngine;
using System.Linq;

class StackedPilkCrate : ProbablyHelpfulItem, IProbablyHelpfulContainer
{
    public StackedPilkCrate() : base(ProbablyContainersPlus.MOD_ID, "pilk_crate_stacked")
    {
        SetLocalizedNameAndDescription();
        SetValue(5);
        SetSolidShape(3, 5);
        CanSelfActivate(true);
        OnSelfActivate(SeparatePilkCrate);
    }

    public void CustomizeContainer(GameItem item)
    {
        GameInventory inventory = this.CreateContainer(item, 8, 9);
        this.StorableInBackpack(item);
        this.ContainerOpenSound(item, AudioHelper.OPEN_MACHINE_LIGHT);
        this.ContainerCloseSound(item, AudioHelper.CLOSE_MACHINE_LIGHT);
        this.ContainerAllowedItems(PilkCrate.ProcessedFoods);
        this.ModifySpriteFromInventory(item, BuildPilkStackedSprites);
    }
    
    private static List<ItemSpriteModifier> BuildPilkStackedSprites(GameInventory inventory)
    {
        var prefix = ProbablyContainersPlus.MOD_ID + ".pilk_crate_";
        var modifiers = new List<ItemSpriteModifier>();
        var vectors2 = ProbablyHelpfulHelper.GetVectorPatter79(6, 5, 12, 8, 2, 3);
        var vectors1 = ProbablyHelpfulHelper.GetVectorPatter79(6, 23, 12, 8, 2, 3);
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
                            sprite = CustomUIManager.Instance.GetModSprite(ProbablyContainersPlus.MOD_ID, prefix + "processed_meat2");
                        } else if (peatIndex % 2 == 0)
                        {
                            sprite = CustomUIManager.Instance.GetModSprite(ProbablyContainersPlus.MOD_ID, prefix + "processed_meat1");
                        } else
                        {   // Even number: skip
                            peatIndex++;
                            return default;
                        }
                        peatIndex++;
                    } else
                    {
                        sprite = CustomUIManager.Instance.GetModSprite(ProbablyContainersPlus.MOD_ID, prefix + item.identifier);
                    }
                    if (sprite == null) return default;
                    var pos = vectors1.ElementAtOrDefault(i2);
                    // priority row index = 2301
                    int priority;
                    switch (i2 / 3)
                    {
                        case 2: priority = 0; break;
                        case 3: priority = 1; break;
                        case 0: priority = 2; break;
                        case 1: priority = 3; break;
                        default: priority = -1; break;
                    }
                    return new ItemSpriteModifier(sprite, pos, priority: priority);
                }, inventory
            );
        modifiers.AddRange(modifiers1);
        var pilk_overlay_sprite = CustomUIManager.Instance.GetModSprite(ProbablyContainersPlus.MOD_ID, prefix + "stacked_front");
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
