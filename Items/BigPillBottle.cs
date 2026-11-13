using System.Collections.Generic;
using ProbablyContainers;
using ProbablyHelpful;

class BigPillBottle : ProbablyHelpfulItem, IProbablyHelpfulContainer
{

    public BigPillBottle() : base(ProbablyContainersPlus.MOD_ID, "big_pill_bottle")
    {
        SetLocalizedNameAndDescription();
        SetValue(30);
        Tag.AddMedical(); // Allow in Chemist Storage Bay
    }

    public void CustomizeContainer(GameItem item)
    {
        GameInventory inventory = this.CreateContainer(item, 4, 9);
        this.StorableInBackpack(item);
        this.ContainerAllowedItems(PillBottle.PillsAndTablets);
        this.ContainerOpenSound(item, "plastic_vial_open");
        this.ContainerCloseSound(item, "plastic_vial_close");
    }
}
