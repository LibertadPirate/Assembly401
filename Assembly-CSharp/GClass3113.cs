using System;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001903 RID: 6403
public abstract class GClass3113
{
	// Token: 0x0600C73C RID: 51004 RVA: 0x00550390 File Offset: 0x0054E590
	[CanBeNull]
	public static IItemOwner GetOwnerOrNull([CanBeNull] this ItemAddress container)
	{
		while (container != null)
		{
			IItemOwner itemOwner = container.Container as IItemOwner;
			if (itemOwner != null)
			{
				return itemOwner;
			}
			container = container.Container.ParentItem.CurrentAddress;
		}
		return null;
	}

	// Token: 0x0600C73D RID: 51005 RVA: 0x005503CC File Offset: 0x0054E5CC
	public static IItemOwner GetOwner(this ItemAddress container)
	{
		if (container == null)
		{
			throw new Exception("Trying to get owner of discarded item");
		}
		while (!(container.Container is IItemOwner))
		{
			if (container.Container.ParentItem.CurrentAddress == null)
			{
				throw new Exception("Trying to get owner of discarded item: container.Container.ID=" + container.Container.ID + " container.Container.ParentItem.Id=" + container.Container.ParentItem.Id);
			}
			container = container.Container.ParentItem.Parent;
		}
		return (IItemOwner)container.Container;
	}

	// Token: 0x0600C73E RID: 51006 RVA: 0x001FB6A4 File Offset: 0x001F98A4
	public static bool MergesWithChildren(this EFT.InventoryLogic.IContainer container)
	{
		return container.MergeContainerWithChildren == EParentMergeType.Merge || (container.MergeContainerWithChildren == EParentMergeType.InheritFromItem && container.ParentItem.MergesWithChildren);
	}

	// Token: 0x0600C73F RID: 51007 RVA: 0x00550458 File Offset: 0x0054E658
	public static float TotalWeight(this EFT.InventoryLogic.IContainer container)
	{
		float num = 0f;
		foreach (Item item in container.Items)
		{
			if (item != null)
			{
				num += item.TotalWeight;
			}
		}
		return num;
	}

	// Token: 0x0600C740 RID: 51008 RVA: 0x001FB6C6 File Offset: 0x001F98C6
	public static bool NotMergedWithChildren(this EFT.InventoryLogic.IContainer container)
	{
		return !container.MergesWithChildren();
	}
}
