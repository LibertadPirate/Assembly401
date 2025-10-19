using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020011BA RID: 4538
public class PlayerSearchControllerClass : GClass2235
{
	// Token: 0x06008EB7 RID: 36535 RVA: 0x001D7986 File Offset: 0x001D5B86
	public PlayerSearchControllerClass(Profile profile, Player.PlayerInventoryController inventoryController) : base(profile, inventoryController)
	{
		this.method_3(profile.Inventory.Equipment);
	}

	// Token: 0x06008EB8 RID: 36536 RVA: 0x004A5938 File Offset: 0x004A3B38
	public void method_3(Item item)
	{
		GClass3248 gclass = item as GClass3248;
		if (gclass == null)
		{
			return;
		}
		SearchableItemItemClass searchableItemItemClass = item as SearchableItemItemClass;
		if (searchableItemItemClass != null)
		{
			this.UncoverItem<SearchableItemItemClass>(searchableItemItemClass);
		}
		foreach (EFT.InventoryLogic.IContainer container in gclass.Containers)
		{
			bool flag = container is GInterface215;
			foreach (Item item2 in container.Items)
			{
				if (flag)
				{
					this.method_4(item2);
				}
				this.method_3(item2);
			}
		}
	}

	// Token: 0x06008EB9 RID: 36537 RVA: 0x004A59F4 File Offset: 0x004A3BF4
	public override bool IsItemKnown(Item item, ItemAddress itemAddress = null)
	{
		itemAddress = (itemAddress ?? item.Parent);
		if (!(itemAddress.Container is GInterface215))
		{
			return true;
		}
		if (this.HashSet_1.Contains(item))
		{
			return true;
		}
		foreach (KeyValuePair<Item, ItemAddress> keyValuePair in this.Dictionary_0)
		{
			Item item2;
			ItemAddress itemAddress2;
			keyValuePair.Deconstruct(out item2, out itemAddress2);
			Item item3 = item2;
			ItemAddress itemAddress3 = itemAddress2;
			if (item3 == item && itemAddress3.Equals(itemAddress))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06008EBA RID: 36538 RVA: 0x001D79C2 File Offset: 0x001D5BC2
	public void SetItemAsTemporaryKnown(Item item)
	{
		this.HashSet_1.Add(item);
	}

	// Token: 0x06008EBB RID: 36539 RVA: 0x001D79D1 File Offset: 0x001D5BD1
	public void RemoveItemFromTemporaryKnown(Item item)
	{
		this.HashSet_1.Remove(item);
	}

	// Token: 0x06008EBC RID: 36540 RVA: 0x004A5A94 File Offset: 0x004A3C94
	public override void SetItemAsKnown(Item item, bool raiseEvents)
	{
		ItemAddress itemAddress;
		if (this.Dictionary_0.TryGetValue(item, out itemAddress) && itemAddress.Equals(item.Parent))
		{
			Debug.LogError(string.Format("Item is already found: {0}", item));
		}
		this.RemoveItemFromTemporaryKnown(item);
		if (this.method_4(item) && raiseEvents)
		{
			base.method_1(item);
		}
	}

	// Token: 0x06008EBD RID: 36541 RVA: 0x001D79E0 File Offset: 0x001D5BE0
	public void ForgetItem(Item item)
	{
		this.Dictionary_0.Remove(item);
	}

	// Token: 0x06008EBE RID: 36542 RVA: 0x001D79EF File Offset: 0x001D5BEF
	public bool method_4(Item item)
	{
		this.Dictionary_0[item] = item.Parent;
		return this.HashSet_2.Add(item);
	}

	// Token: 0x04007671 RID: 30321
	[NonSerialized]
	public Dictionary<Item, ItemAddress> Dictionary_0 = new Dictionary<Item, ItemAddress>();

	// Token: 0x04007672 RID: 30322
	[NonSerialized]
	public HashSet<Item> HashSet_1 = new HashSet<Item>();

	// Token: 0x04007673 RID: 30323
	[NonSerialized]
	public HashSet<Item> HashSet_2 = new HashSet<Item>();
}
