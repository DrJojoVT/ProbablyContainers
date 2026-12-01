using System.Collections.Generic;
using ProbablyContainers;
using ProbablyHelpful;
using UnityEngine;

namespace ProbablyContainers
{
    class SmugglersBook : ProbablyHelpfulItem, IProbablyHelpfulContainer
    {
        public override string ModId => ProbablyContainersPlus.MOD_ID;
        public override string ItemIdBase => "smugglers_book";

        public override void Customize()
        {
            SetNameLocalized();
            SetDescriptionLocalized();
            SetValue(150);
            Tag.AddDocument();
            Tag.HiddenToInspection();
        }

        public void CustomizeContainer()
        {
            IProbablyHelpfulContainer containerItem = this;
            GameInventory inventory = containerItem.CreateContainer(3, 4, true);
            containerItem.ContainerOpenSound("book_drag");
            containerItem.ContainerCloseSound("book_drop");
        }
    }
}