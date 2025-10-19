using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI;
using JetBrains.Annotations;

// Token: 0x02001ADB RID: 6875
public class GClass3456 : GClass3455
{
	// Token: 0x0600D168 RID: 53608 RVA: 0x002020CB File Offset: 0x002002CB
	public GClass3456(GClass3456.GInterface437 selectionContext) : base(EItemViewType.WeaponModdingInteractable, selectionContext)
	{
		this.ModdingSelectionContext = selectionContext;
	}

	// Token: 0x0600D169 RID: 53609 RVA: 0x002020DD File Offset: 0x002002DD
	public GClass3456(Item item, Slot slot, GClass3456 sourceContext) : base(item, sourceContext)
	{
		this.Slot = slot;
		this.ModdingSelectionContext = sourceContext.ModdingSelectionContext;
	}

	// Token: 0x0600D16A RID: 53610 RVA: 0x002020FA File Offset: 0x002002FA
	public override ItemInfoInteractionsAbstractClass<EItemInfoButton> GetItemContextInteractions(Action closeAction)
	{
		return new GClass3762(this, ItemUiContext.Instance, closeAction);
	}

	// Token: 0x0600D16B RID: 53611 RVA: 0x00202108 File Offset: 0x00200308
	public void Highlight(bool selected)
	{
		this.ModdingSelectionContext.Highlight(this, selected);
	}

	// Token: 0x0600D16C RID: 53612 RVA: 0x00202117 File Offset: 0x00200317
	public GClass3456 CreateModdingChild(Item item)
	{
		return this.CreateModdingChild(item, this.Slot);
	}

	// Token: 0x0600D16D RID: 53613 RVA: 0x00202126 File Offset: 0x00200326
	public GClass3456 CreateModdingChild(Item item, Slot slot)
	{
		return new GClass3456(item, slot, this);
	}

	// Token: 0x0600D16E RID: 53614 RVA: 0x00202130 File Offset: 0x00200330
	public override GClass3455 CreateSelectableChild(Item item)
	{
		return this.CreateModdingChild(item);
	}

	// Token: 0x0400A27E RID: 41598
	public readonly Slot Slot;

	// Token: 0x0400A27F RID: 41599
	public readonly GClass3456.GInterface437 ModdingSelectionContext;

	// Token: 0x020031E6 RID: 12774
	public interface GInterface437 : GClass3455.ISelectionContext
	{
		// Token: 0x0601430E RID: 82702
		EEditBuildItemAvailability GetItemAvailability(Item item);

		// Token: 0x0601430F RID: 82703
		IEnumerable<Item> GetAllItems(Slot slot);

		// Token: 0x06014310 RID: 82704
		void Highlight([CanBeNull] GClass3456 context, bool selected);
	}
}
