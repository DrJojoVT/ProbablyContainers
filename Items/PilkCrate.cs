using System.Collections.Generic;
using System.ComponentModel;
using ProbablyContainers;
using ProbablyHelpful;
using UnityEngine;
using System.Linq;

class PilkCrate : ProbablyHelpfulItem, IProbablyHelpfulContainer
{
    public static string[] ProcessedFoods = [
        "processed_juice", "processed_milk", "processed_meat"
    ];
    public PilkCrate() : base(ProbablyContainersPlus.MOD_ID, "pilk_crate")
    {
        SetLocalizedNameAndDescription();
        SetValue(5);
        SetSolidShape(3, 3);
        Tag.AddBrevage();
        SetItemActivateOnTarget(ProbablyContainersPlus.MOD_ID + ".pilk_crate", IsEnoughRoomToStackPilkCrate, StackPilkCrate);

    }

    public void CustomizeContainer(GameItem item)
    {
        GameInventory inventory = this.CreateContainer(item, 6, 6, allowAllItems: false, containerTags: false);
        this.SetAsPrecontainer(item);
        this.ContainerOpenSound(item, AudioHelper.OPEN_MACHINE_LIGHT);
        this.ContainerCloseSound(item, AudioHelper.CLOSE_MACHINE_LIGHT);
        this.ContainerAllowedItems(ProcessedFoods);
        this.ModifySpriteFromInventory(item, BuildPilkSprites);

        ProbablyHelpfulHelper.LogItem(ProbablyContainersPlus.Logger, item);
    }
    
    private static List<ItemSpriteModifier> BuildPilkSprites(GameInventory inventory)
    {
        var prefix = ProbablyContainersPlus.MOD_ID + ".pilk_crate_";
        var modifiers = new List<ItemSpriteModifier>();
        var vectors1 = ProbablyHelpfulHelper.GetVectorPatter79(6, 5, 12, 8, 2, 3);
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
                    return new ItemSpriteModifier(sprite, pos, priority: index);
                }, inventory
            );
        modifiers.AddRange(modifiers1);
        var pilk_overlay_sprite = CustomUIManager.Instance.GetModSprite(ProbablyContainersPlus.MOD_ID, prefix + "front");
        var origin = new Vector2(0,0);
        modifiers.Add(new ItemSpriteModifier(pilk_overlay_sprite, origin, priority: int.MaxValue));
        return modifiers;
    }
    
    private static bool IsEnoughRoomToStackPilkCrate(GameItem dragged, GameItem target)
    {   // Check if the two cells above crate are available
        GameGridInventory grid = target.parentInventory as GameGridInventory;
        if (grid == null) return false;

        GridShapeBuilder placement = new GridShapeBuilder()
            .SetDataFill(3, 5)
            .SetPosition(target.modifiedShape.minX, target.modifiedShape.maxY - 4);
        GridShape shape = placement;
        if (!shape.FullyIntersects(grid.inventoryShape, (b, bo) => b != 1 || bo == 0)) return false;
        foreach (GameItem other in grid.childItems)
        {
            if (other == target || other == dragged)
                continue;
            if (shape.Intersects(other.modifiedShape))
                return false;
        }
        return placement != null;
    }

    private static void StackPilkCrate(GameItem dragged, GameItem target)
    {
        GameItem stacked = ModHelper.SpawnItem(ProbablyContainersPlus.MOD_ID + ".pilk_crate_stacked");
        if (stacked == null)
            return;

        GameInventory draggedParent = dragged.parentInventory;
        GameGridInventory grid = target?.parentInventory as GameGridInventory;
        GridShapeBuilder placement = new GridShapeBuilder()
            .SetDataFill(3, 5)
            .SetPosition(target.modifiedShape.minX, target.modifiedShape.maxY - 4);
        grid.Expel(target);
        if (draggedParent != null)
            draggedParent.Expel(dragged);

        SlotMarker slot = grid.TryInventorySlot(stacked, placement);
        if (slot == null || !slot.IsValid() || slot.AcceptUnchecked() < 1)
        {
            // Could not place the stacked crate after all; restore the originals.
            grid.UncheckedAccept(target);
            if (draggedParent != null)
                draggedParent.UncheckedAccept(dragged);
            stacked.Destroy();
            return;
        }

        GameInventory stackedInventory = GraphUtils.FindChildType<GameInventory>(stacked);
        ProbablyHelpfulHelper.MoveContents(target, stackedInventory);
        ProbablyHelpfulHelper.MoveContents(dragged, stackedInventory);

        target.Destroy();
        dragged.Destroy();
    }

}
