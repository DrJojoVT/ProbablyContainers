using System.Collections.Generic;
using ProbablyContainers;
using ProbablyHelpful;
using UnityEngine;

class VialRack : ProbablyHelpfulItem, IProbablyHelpfulContainer
{
    public static string[] Vials { get; } =
        [
            "dream_dust",
            "nightmare_dust"
        ];
    public VialRack() : base(ProbablyContainersPlus.MOD_ID, "vial_rack")
    {
        SetLocalizedNameAndDescription();
        SetValue(30);
        Tag.AddMedical(); // Allow in Chemist Storage Bay
        SetSolidShape(3, 2);
    }

    public void CustomizeContainer(GameItem item)
    {
        GameInventory inventory = this.CreateContainer(item, 5, 3);
        this.SetAsPrecontainer(item);
        this.ContainerAllowedItems(Vials);
        this.ContainerOpenSound(item, "plastic_vial_open");
        this.ContainerCloseSound(item, "plastic_vial_close");
        this.ModifySpriteFromInventory(item, BuildVialSprites);
    }

    private static List<ItemSpriteModifier> BuildVialSprites(GameInventory inventory)
    {
        var xo = 6;
        var yo = 2;
        var sw = 7;
        var sh = 6;
        var prefix = ProbablyContainersPlus.MOD_ID + ".vial_rack_";
        var modifiers = new List<ItemSpriteModifier>();
        foreach (GameItem vial in inventory.childItems)
        {
            var vial_sprite = CustomUIManager.Instance.GetModSprite(ProbablyContainersPlus.MOD_ID, prefix + vial.identifier);
            if (vial == null) continue;
            var item_x = vial.modifiedShape.minX;
            var item_y = vial.modifiedShape.minY;
            var dx = xo + item_x * sw;
            var dy = -(yo + item_y * sh);
            var position = new Vector2(dx, dy);
            var modifer = new ItemSpriteModifier(vial_sprite, position, priority: item_y);
            modifiers.Add(modifer);
        }
        return modifiers;
    }
}
