using System.Collections.Generic;
using ProbablyContainers;
using ProbablyHelpful;
using UnityEngine;

class SmugglersBook : ProbablyHelpfulItem, IProbablyHelpfulContainer
{
    public SmugglersBook() : base(ProbablyContainersPlus.MOD_ID, "smugglers_book")
    {
        SetLocalizedNameAndDescription();
        SetValue(150);
        Tag.AddDocument();
        Tag.HiddenToInspection();
    }

    public void CustomizeContainer(GameItem item)
    {
        GameInventory inventory = this.CreateContainer(item, 3, 4);
        this.StorableInBackpack(item);
        this.ContainerOpenSound(item, "book_drag");
        this.ContainerCloseSound(item, "book_drop");
    }

    
}
