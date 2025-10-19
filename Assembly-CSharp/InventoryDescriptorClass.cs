using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001042 RID: 4162
[GAttribute29]
public class InventoryDescriptorClass
{
	// Token: 0x0600807B RID: 32891 RVA: 0x001CD7BA File Offset: 0x001CB9BA
	public Item Deserialize(Dictionary<MongoID, Item> items = null)
	{
		return this.Deserialize<Item>(items);
	}

	// Token: 0x0600807C RID: 32892 RVA: 0x001CD7C3 File Offset: 0x001CB9C3
	public TItem Deserialize<TItem>(Dictionary<MongoID, Item> items = null) where TItem : Item
	{
		return (TItem)((object)EFTItemSerializerClass.DeserializeItem(this, Singleton<ItemFactoryClass>.Instance, items));
	}

	// Token: 0x04006C7C RID: 27772
	public MongoID Id;

	// Token: 0x04006C7D RID: 27773
	public MongoID TemplateId;

	// Token: 0x04006C7E RID: 27774
	public int StackCount;

	// Token: 0x04006C7F RID: 27775
	public bool SpawnedInSession;

	// Token: 0x04006C80 RID: 27776
	public byte ActiveCamora;

	// Token: 0x04006C81 RID: 27777
	public bool IsUnderBarrelDeviceActive;

	// Token: 0x04006C82 RID: 27778
	[GAttribute30]
	public GClass1917 Malfunction;

	// Token: 0x04006C83 RID: 27779
	[GAttribute30]
	public GClass1924 UnsearchedInfo;

	// Token: 0x04006C84 RID: 27780
	[GAttribute30]
	public List<GClass1923> Components;

	// Token: 0x04006C85 RID: 27781
	[GAttribute30]
	public List<GClass1915> Slots;

	// Token: 0x04006C86 RID: 27782
	[GAttribute30]
	public List<GClass1916> ShellsInWeapon;

	// Token: 0x04006C87 RID: 27783
	[GAttribute30]
	public List<GClass1919> Grids;

	// Token: 0x04006C88 RID: 27784
	[GAttribute30]
	public List<GClass1920> StackSlots;
}
