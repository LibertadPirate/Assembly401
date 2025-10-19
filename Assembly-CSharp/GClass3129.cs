using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001936 RID: 6454
public class GClass3129 : EFT.InventoryLogic.IContainer, IItemContainer
{
	// Token: 0x17002087 RID: 8327
	// (get) Token: 0x0600C855 RID: 51285 RVA: 0x001FC27B File Offset: 0x001FA47B
	public string ID { get; }

	// Token: 0x17002088 RID: 8328
	// (get) Token: 0x0600C856 RID: 51286 RVA: 0x001FC283 File Offset: 0x001FA483
	public IEnumerable<Item> Items { get; }

	// Token: 0x17002089 RID: 8329
	// (get) Token: 0x0600C857 RID: 51287 RVA: 0x001FC28B File Offset: 0x001FA48B
	// (set) Token: 0x0600C858 RID: 51288 RVA: 0x001FC293 File Offset: 0x001FA493
	public ItemFilter[] Filters { get; set; }

	// Token: 0x1700208A RID: 8330
	// (get) Token: 0x0600C859 RID: 51289 RVA: 0x001FC29C File Offset: 0x001FA49C
	public Item ParentItem { get; }

	// Token: 0x1700208B RID: 8331
	// (get) Token: 0x0600C85A RID: 51290 RVA: 0x001FC2A4 File Offset: 0x001FA4A4
	public EParentMergeType MergeContainerWithChildren { get; }

	// Token: 0x0600C85B RID: 51291 RVA: 0x005533C0 File Offset: 0x005515C0
	public GClass3129(Item parent, IEnumerable<EFT.InventoryLogic.IContainer> resultingContainers, string id = "virtual container")
	{
		this.ID = id;
		this.ParentItem = parent;
		this.Ienumerable_0 = resultingContainers;
		List<ItemFilter> list = new List<ItemFilter>();
		foreach (EFT.InventoryLogic.IContainer container in this.Ienumerable_0)
		{
			list.AddRange(container.Filters);
		}
		this.Filters = new ItemFilter[]
		{
			new ItemFilter(list)
		};
	}

	// Token: 0x0600C85C RID: 51292 RVA: 0x0055344C File Offset: 0x0055164C
	public override bool Equals(object obj)
	{
		GClass3129.Class2331 @class = new GClass3129.Class2331();
		@class.comparedContainer = (obj as EFT.InventoryLogic.IContainer);
		return @class.comparedContainer != null && this.Ienumerable_0.Any(new Func<EFT.InventoryLogic.IContainer, bool>(@class.method_0));
	}

	// Token: 0x0600C85D RID: 51293 RVA: 0x001FC2AC File Offset: 0x001FA4AC
	public bool TryFindItem(string itemId, out Item item)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600C85E RID: 51294 RVA: 0x001FC2B3 File Offset: 0x001FA4B3
	public int GetHashSum()
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600C85F RID: 51295 RVA: 0x001FC2BA File Offset: 0x001FA4BA
	public ItemAddress CreateItemAddress(GClass1950 descriptor)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600C860 RID: 51296 RVA: 0x001FC2C1 File Offset: 0x001FA4C1
	public bool TryFindLocationForItem(Item item, out ItemAddress location)
	{
		location = null;
		return false;
	}

	// Token: 0x0600C861 RID: 51297 RVA: 0x001FC2C7 File Offset: 0x001FA4C7
	public bool CheckCompatibility(Item item)
	{
		return this.Filters.CheckItemFilter(item);
	}

	// Token: 0x04009CE7 RID: 40167
	[NonSerialized]
	public IEnumerable<EFT.InventoryLogic.IContainer> Ienumerable_0;

	// Token: 0x04009CE8 RID: 40168
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x04009CE9 RID: 40169
	[CompilerGenerated]
	[NonSerialized]
	public IEnumerable<Item> Ienumerable_1;

	// Token: 0x04009CEA RID: 40170
	[CompilerGenerated]
	[NonSerialized]
	public ItemFilter[] ItemFilter_0;

	// Token: 0x04009CEB RID: 40171
	[CompilerGenerated]
	[NonSerialized]
	public Item Item_0;

	// Token: 0x04009CEC RID: 40172
	[CompilerGenerated]
	[NonSerialized]
	public EParentMergeType EparentMergeType_0;

	// Token: 0x02003121 RID: 12577
	[CompilerGenerated]
	public class Class2331
	{
		// Token: 0x06013ED1 RID: 81617 RVA: 0x0025086C File Offset: 0x0024EA6C
		public bool method_0(EFT.InventoryLogic.IContainer resultingContainer)
		{
			return resultingContainer == this.comparedContainer;
		}

		// Token: 0x040109FD RID: 68093
		public EFT.InventoryLogic.IContainer comparedContainer;
	}
}
