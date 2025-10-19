using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001901 RID: 6401
public abstract class GClass3248 : Item, IItemContainer
{
	// Token: 0x17002051 RID: 8273
	// (get) Token: 0x0600C732 RID: 50994
	public abstract IEnumerable<EFT.InventoryLogic.IContainer> Containers { get; }

	// Token: 0x0600C733 RID: 50995
	[CanBeNull]
	public abstract EFT.InventoryLogic.IContainer GetContainer(string containerId);

	// Token: 0x0600C734 RID: 50996
	public abstract bool TryFindItem(string itemId, out Item item);

	// Token: 0x0600C735 RID: 50997
	public abstract bool TryFindItem(Func<Item, bool> predicate, out Item item);

	// Token: 0x0600C736 RID: 50998 RVA: 0x001FB681 File Offset: 0x001F9881
	public GClass3248(string id, ItemTemplate template) : base(id, template)
	{
	}

	// Token: 0x17002052 RID: 8274
	// (get) Token: 0x0600C737 RID: 50999 RVA: 0x00550218 File Offset: 0x0054E418
	public override float TotalWeight
	{
		get
		{
			float num = this.Weight;
			foreach (EFT.InventoryLogic.IContainer container in this.Containers)
			{
				num += container.TotalWeight();
			}
			return num * (float)Math.Max(this.StackObjectsCount, 1);
		}
	}

	// Token: 0x0600C738 RID: 51000 RVA: 0x001FB68B File Offset: 0x001F988B
	public bool method_5(string itemId, out Item item)
	{
		if (base.Id == itemId)
		{
			item = this;
			return true;
		}
		item = null;
		return false;
	}
}
