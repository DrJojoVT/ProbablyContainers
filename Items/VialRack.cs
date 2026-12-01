using System.Collections.Generic;
using System.Linq;
using ProbablyContainers;
using ProbablyHelpful;
using UnityEngine;

namespace ProbablyContainers
{
    class VialRack : ProbablyHelpfulItem, IProbablyHelpfulContainer
    {
        public override string ModId => ProbablyContainersPlus.MOD_ID;
        public override string ItemIdBase => "vial_rack";
        public static string[] Vials { get; } =
            [
                "dream_dust",
                "nightmare_dust"
            ];

        public override void Customize()
        {
            SetNameLocalized();
            SetDescriptionLocalized();
            SetValue(30);
            Tag.AddMedical(); // Allow in Chemist Storage Bay
            SetSolidShape(3, 2);
        }

        public void CustomizeContainer()
        {
            IProbablyHelpfulContainer containerItem = this;
            GameInventory inventory = containerItem.CreateContainer(5, 3);
            containerItem.SetAsPrecontainer();
            containerItem.ContainerAllowedItems(Vials);
            containerItem.ContainerOpenSound("plastic_vial_open");
            containerItem.ContainerCloseSound("plastic_vial_close");
            containerItem.ModifySpriteFromInventory(BuildVialSprites);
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
                var vial_sprite = CustomUIManager.Instance.GetModSprite(ProbablyContainersPlus.MOD_ID, prefix + vial.identifier, true);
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

        public static void DirectSell(List<GameItem> directSellList)
        {
            var validItems = directSellList.Where(i => Vials.Contains(i.identifier)).ToList();
            if (validItems.Count >= 2 && RNG.Roll(validItems.Count * 20))
            {
                int contained = ProbablyHelpfulHelper.AddSellContainer<VialRack>(validItems);
                return;
            }
        }
    }
}