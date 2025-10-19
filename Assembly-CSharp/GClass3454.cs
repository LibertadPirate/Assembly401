using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x02001ADA RID: 6874
public class GClass3454 : ItemContextAbstractClass
{
	// Token: 0x170023B7 RID: 9143
	// (get) Token: 0x0600D162 RID: 53602 RVA: 0x00202080 File Offset: 0x00200280
	public override bool ModificationAvailable
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170023B8 RID: 9144
	// (get) Token: 0x0600D163 RID: 53603 RVA: 0x00202083 File Offset: 0x00200283
	public override bool DragAvailable
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170023B9 RID: 9145
	// (get) Token: 0x0600D164 RID: 53604 RVA: 0x00202086 File Offset: 0x00200286
	public override IEnumerable<EItemViewComponent> ViewComponents
	{
		get
		{
			return this.EitemViewComponent_1;
		}
	}

	// Token: 0x0600D165 RID: 53605 RVA: 0x0020208E File Offset: 0x0020028E
	public GClass3454(Item item, EItemViewType viewType, ItemContextAbstractClass source) : base(item, viewType, source)
	{
	}

	// Token: 0x0600D166 RID: 53606 RVA: 0x002020A5 File Offset: 0x002002A5
	public GClass3454(Item item, EItemViewType viewType) : base(item, viewType, null)
	{
	}

	// Token: 0x0600D167 RID: 53607 RVA: 0x002020BC File Offset: 0x002002BC
	public override ItemContextAbstractClass CreateChild(Item item)
	{
		return new GClass3454(item, this.ViewType, this);
	}

	// Token: 0x0400A27D RID: 41597
	[NonSerialized]
	public EItemViewComponent[] EitemViewComponent_1 = new EItemViewComponent[1];
}
