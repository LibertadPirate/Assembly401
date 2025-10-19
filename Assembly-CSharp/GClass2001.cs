using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001B23 RID: 6947
public class GClass2001 : BaseDescriptorClass
{
	// Token: 0x0600D2F2 RID: 54002 RVA: 0x0056D7F8 File Offset: 0x0056B9F8
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		List<Item> list = null;
		Dictionary<Item, ItemAddress> dictionary = null;
		GStruct156<Item> gstruct = player.FindItemById(this.SearchedItem, false, false);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		SearchableItemItemClass searchableItemItemClass = gstruct.Value as SearchableItemItemClass;
		if (searchableItemItemClass == null)
		{
			return new GClass1522(string.Format("Item is not a SearchableItem: {0}", this.SearchedItem));
		}
		foreach (GClass1921 gclass in this.Content.EmptyIfNull<GClass1921>())
		{
			InventoryDescriptorClass inventoryDescriptorClass;
			GClass1950 descriptor;
			gclass.Deconstruct(out inventoryDescriptorClass, out descriptor);
			InventoryDescriptorClass inventoryDescriptorClass2 = inventoryDescriptorClass;
			GStruct156<ItemAddress> gstruct2 = Player.ToItemAddress(descriptor);
			if (gstruct2.Failed)
			{
				return gstruct2.Error;
			}
			GStruct156<Item> gstruct3 = player.FindItemById(inventoryDescriptorClass2.Id, false, false);
			if (gstruct3.Succeeded)
			{
				list = list.AddElement(gstruct3.Value);
			}
			Item key = inventoryDescriptorClass2.Deserialize(null);
			dictionary = dictionary.AddElement(new KeyValuePair<Item, ItemAddress>(key, gstruct2.Value));
		}
		return new GClass3527(base.OperationId, searchableItemItemClass, dictionary, list, this.Instant, player.SearchController, player.InventoryController);
	}

	// Token: 0x0400A317 RID: 41751
	public MongoID SearchedItem;

	// Token: 0x0400A318 RID: 41752
	[GAttribute30]
	[CanBeNull]
	public List<GClass1921> Content;

	// Token: 0x0400A319 RID: 41753
	public bool Instant;
}
