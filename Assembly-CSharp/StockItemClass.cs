using System;
using EFT.InventoryLogic;

// Token: 0x02001A25 RID: 6693
public class StockItemClass : GearModItemClass
{
	// Token: 0x1700223A RID: 8762
	// (get) Token: 0x0600CBE1 RID: 52193 RVA: 0x001FE8A8 File Offset: 0x001FCAA8
	public override float HeatFactor
	{
		get
		{
			return base.GetTemplate<StockTemplateClass>().HeatFactor;
		}
	}

	// Token: 0x1700223B RID: 8763
	// (get) Token: 0x0600CBE2 RID: 52194 RVA: 0x001FE8B5 File Offset: 0x001FCAB5
	public override float CoolFactor
	{
		get
		{
			return base.GetTemplate<StockTemplateClass>().CoolFactor;
		}
	}

	// Token: 0x1700223C RID: 8764
	// (get) Token: 0x0600CBE3 RID: 52195 RVA: 0x001FE8C2 File Offset: 0x001FCAC2
	public override float DurabilityBurnModificator
	{
		get
		{
			return base.GetTemplate<StockTemplateClass>().DurabilityBurnModificator;
		}
	}

	// Token: 0x0600CBE4 RID: 52196 RVA: 0x0055A4AC File Offset: 0x005586AC
	public StockItemClass(string id, StockTemplateClass template) : base(id, template)
	{
		if (template.Foldable)
		{
			this.Components.Add(this.Foldable = new FoldableComponent(this, template));
		}
	}

	// Token: 0x04009EFB RID: 40699
	[GAttribute26]
	public readonly FoldableComponent Foldable;
}
