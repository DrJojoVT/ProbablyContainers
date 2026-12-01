using System.Collections.Generic;
using ProbablyContainers;
using ProbablyHelpful;

namespace ProbablyContainers
{

    class BigPillBottle : ProbablyHelpfulItem, IProbablyHelpfulContainer
    {
        public override string ModId => ProbablyContainersPlus.MOD_ID;
        public override string ItemIdBase => "big_pill_bottle";

        public override void Customize()
        {
            SetNameLocalized();
            SetDescriptionLocalized();
            SetValue(30);
            Tag.AddMedical(); // Allow in Chemist Storage Bay
        }

        public void CustomizeContainer()
        {
            IProbablyHelpfulContainer containerItem = this;
            containerItem.CreateContainer(4, 9);
            containerItem.SetAsPrecontainer();
            containerItem.ContainerAllowedItems(PillBottle.PillsAndTablets);
            containerItem.ContainerOpenSound("plastic_vial_open");
            containerItem.ContainerCloseSound("plastic_vial_close");
        }
    }
}