using System.Collections.Generic;
using System.Collections;
using System.Linq;
using ProbablyContainers;
using ProbablyHelpful;
using UnityEngine;

namespace ProbablyContainers
{
    class PillBottle : ProbablyHelpfulItem, IProbablyHelpfulContainer
    {
        public override string ModId => ProbablyContainersPlus.MOD_ID;
        public override string ItemIdBase => "pill_bottle";
        public static string[] PillsAndTablets =
            [
                "fanta_pill",
                "caffeine_pill",
                "birth_control_pill",
                "zyanide_pill",
                "phagimycin_pill",
                "unlicensed_phagimycin_pill",
                "zerochew",
                "nutrient_tablet",
                "water_tablet"
            ];

        public override void Customize()
        {
            SetNameLocalized();
            SetDescriptionLocalized();
            SetValue(10);
            Tag.AddMedical(); // Allow in Chemist Storage Bay
        }

        public void CustomizeContainer()
        {
            IProbablyHelpfulContainer containerItem = this;
            containerItem.CreateContainer(1, 9);
            containerItem.SetAsPrecontainer();
            containerItem.ContainerAllowedItems(PillsAndTablets);
            containerItem.ContainerOpenSound("plastic_vial_open");
            containerItem.ContainerCloseSound("plastic_vial_close");
        }

        public static void DirectSell(List<GameItem> directSellList)
        {
            var validItems = directSellList.Where(i => PillsAndTablets.Contains(i.identifier)).ToList();
            if (validItems.Count >= 5 && RNG.Roll(validItems.Count * 5))
            {
                int contained = ProbablyHelpfulHelper.AddSellContainer<BigPillBottle>(validItems);
                return;
            }
            if (validItems.Count >= 1 && RNG.Roll(validItems.Count * 15))
            {
                int contained = ProbablyHelpfulHelper.AddSellContainer<PillBottle>(validItems);
                return;
            }
        }
    }
}
