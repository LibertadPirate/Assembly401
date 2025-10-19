using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x02001ADC RID: 6876
public class GClass3457 : GClass3455
{
	// Token: 0x170023BA RID: 9146
	// (get) Token: 0x0600D16F RID: 53615 RVA: 0x00202139 File Offset: 0x00200339
	public override IEnumerable<EItemViewComponent> ViewComponents
	{
		get
		{
			return GClass3457.EitemViewComponent_1;
		}
	}

	// Token: 0x0600D170 RID: 53616 RVA: 0x00202140 File Offset: 0x00200340
	public GClass3457(EItemViewType viewType, GClass3455.ISelectionContext selectionContext) : base(viewType, selectionContext)
	{
	}

	// Token: 0x0600D171 RID: 53617 RVA: 0x0020214A File Offset: 0x0020034A
	public GClass3457(Item item, GClass3455 sourceContext) : base(item, sourceContext)
	{
	}

	// Token: 0x0600D172 RID: 53618 RVA: 0x00202154 File Offset: 0x00200354
	public override ItemContextAbstractClass CreateChild(Item item)
	{
		if (this.Item != null)
		{
			return GClass3453.CreateChildFrom(item, this);
		}
		return base.CreateChild(item);
	}

	// Token: 0x0600D173 RID: 53619 RVA: 0x0020216D File Offset: 0x0020036D
	public override GClass3455 CreateSelectableChild(Item item)
	{
		return new GClass3457(item, this);
	}

	// Token: 0x0400A280 RID: 41600
	[NonSerialized]
	public static EItemViewComponent[] EitemViewComponent_1 = new EItemViewComponent[]
	{
		EItemViewComponent.ResourceInfo
	};
}
