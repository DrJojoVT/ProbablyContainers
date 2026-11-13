using System;
using System.Linq;
using System.Collections.Generic;
using ProbablyHelpful;
using UnityEngine;

namespace ProbablyContainers
{
    public partial class ProbablyContainersPlus : IMod
    {

//         private static ProbablyHelpfulItem PilkCrateStacked()
//         {
//             return new ProbablyHelpfulItem(ProbablyContainersPlus.MOD_ID, "pilk_crate_stacked")
//                 .SetName("Pilk Crate (Stacked)")
//                 .SetDescription(
// @"The Commissary don't often throw out their storage crates, but they can be a great convience if you find them.
// Stores cartons of Pilk and Puice. Can stack two on top of each other.")
//                 .SetValue(10)
//                 .SetSolidShape(3, 5)
//                 .SetContainer(8, 9)
//                 .ContainerOpenSound(AudioHelper.OPEN_MACHINE_LIGHT)
//                 .ContainerCloseSound(AudioHelper.CLOSE_MACHINE_LIGHT)
//                 .ContainerAllowedItems("processed_juice", "processed_milk", "processed_meat")
//                 .ModifySpriteFromInventory(BuildPilkStackedSprites)
//                 .CanSelfActivate(true)
//                 .OnSelfActivate(SeparatePilkCrate);
//         }

//         private static List<ItemSpriteModifier> BuildPilkStackedSprites(GameInventory inventory)
//         {
//             var prefix = MOD_ID + ".pilk_crate_";
//             var modifiers = new List<ItemSpriteModifier>();
//             var vectors1 = ProbablyHelpfulHelper.GetVectorPatter79(6, 5, 12, 8, 2, 3);
//             var vectors2 = ProbablyHelpfulHelper.GetVectorPatter79(30, 5, 12, 8, 2, 3);
//             vectors1.AddRange(vectors2);
//             var peat = inventory.childItems.Count(item => item.identifier == "processed_meat");
//             var peatIndex = 0;
//             var modifiers1 = ProbablyHelpfulHelper.GetItemSpriteModifiersFromInventory(
//                     (item, index) =>
//                     {
//                         var i2 = index - (peatIndex / 2);
//                         Sprite sprite;
//                         if (item.identifier == "processed_meat")
//                         {
//                             if (peatIndex % 2 == 0 && peat > peatIndex + 1)
//                             {
//                                 sprite = CustomUIManager.Instance.GetModSprite(MOD_ID, prefix + "processed_meat2");
//                             } else if (peatIndex % 2 == 0)
//                             {
//                                 sprite = CustomUIManager.Instance.GetModSprite(MOD_ID, prefix + "processed_meat1");
//                             } else
//                             {   // Even number: skip
//                                 peatIndex++;
//                                 return default;
//                             }
//                             peatIndex++;
//                         } else
//                         {
//                             sprite = CustomUIManager.Instance.GetModSprite(MOD_ID, prefix + item.identifier);
//                         }
//                         if (sprite == null) return default;
//                         var pos = vectors1.ElementAtOrDefault(i2);
//                         // priority row index = 2301
//                         int priority;
//                         switch (i2 / 3)
//                         {
//                             case 2: priority = 0; break;
//                             case 3: priority = 1; break;
//                             case 0: priority = 2; break;
//                             case 1: priority = 3; break;
//                             default: priority = -1; break;
//                         }
//                         return new ItemSpriteModifier(sprite, pos, priority: priority);
//                     }, inventory, maxItems: 9
//                 );
//             modifiers.AddRange(modifiers1);
//             var pilk_overlay_sprite = CustomUIManager.Instance.GetModSprite(MOD_ID, prefix + "stacked_front");
//             var origin = new Vector2(0,0);
//             modifiers.Add(new ItemSpriteModifier(pilk_overlay_sprite, origin, priority: int.MaxValue));
//             return modifiers;
//         }


    
//         private static void SeparatePilkCrate(GameItem stackedCrates, GameInventory inventory)
        // {
        //     GameItem crate1;
        //     string pilkCrateId = MOD_ID + ".pilk_crate";
        //     if (!ProbablyHelpfulHelper.TryCreateItem(pilkCrateId, inventory, out crate1)) return;
        //     inventory.Expel(stackedCrates);
        //     GameItem crate2 = ModHelper.SpawnItem(pilkCrateId);
        //     ProbablyHelpfulHelper.MoveItemTo(crate2, inventory);
        //     ProbablyHelpfulHelper.MoveContents(stackedCrates, crate1);
        //     ProbablyHelpfulHelper.MoveContents(stackedCrates, crate2);
        //     stackedCrates.Destroy();
        // }
    }
}