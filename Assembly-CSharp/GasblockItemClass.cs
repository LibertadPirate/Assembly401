using System;

// Token: 0x02001999 RID: 6553
public class GasblockItemClass : FunctionalModItemClass
{
	// Token: 0x17002117 RID: 8471
	// (get) Token: 0x0600C994 RID: 51604 RVA: 0x001FD13B File Offset: 0x001FB33B
	public override float DurabilityBurnModificator
	{
		get
		{
			return base.GetTemplate<GasblockTemplateClass>().DurabilityBurnModificator;
		}
	}

	// Token: 0x17002118 RID: 8472
	// (get) Token: 0x0600C995 RID: 51605 RVA: 0x001FD148 File Offset: 0x001FB348
	public override float HeatFactor
	{
		get
		{
			return base.GetTemplate<GasblockTemplateClass>().HeatFactor;
		}
	}

	// Token: 0x17002119 RID: 8473
	// (get) Token: 0x0600C996 RID: 51606 RVA: 0x001FD155 File Offset: 0x001FB355
	public override float CoolFactor
	{
		get
		{
			return base.GetTemplate<GasblockTemplateClass>().CoolFactor;
		}
	}

	// Token: 0x0600C997 RID: 51607 RVA: 0x001FD162 File Offset: 0x001FB362
	public GasblockItemClass(string id, GasblockTemplateClass template) : base(id, template)
	{
	}
}
