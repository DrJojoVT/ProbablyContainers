using System.Collections.Generic;
using ProbablyContainers;
using ProbablyHelpful;

class PillBottle : ProbablyHelpfulItem, IProbablyHelpfulContainer
{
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

    public PillBottle() : base(ProbablyContainersPlus.MOD_ID, "pill_bottle")
    {
        SetLocalizedNameAndDescription();
        SetValue(10);
        Tag.AddMedical(); // Allow in Chemist Storage Bay
    }

    public void CustomizeContainer(GameItem item)
    {
        GameInventory inventory = this.CreateContainer(item, 1, 9);
        this.StorableInBackpack(item);
        this.ContainerAllowedItems(PillsAndTablets);
        this.ContainerOpenSound(item, "plastic_vial_open");
        this.ContainerCloseSound(item, "plastic_vial_close");
    }
}
