using System;

// Token: 0x020019C3 RID: 6595
public class MarkOfUnknownItemClass : SpecItemItemClass
{
	// Token: 0x170021B6 RID: 8630
	// (get) Token: 0x0600CAC0 RID: 51904 RVA: 0x001FDDB8 File Offset: 0x001FBFB8
	public float TradersDiscount
	{
		get
		{
			return this.MarkOfUnknownTemplateClass.TradersDiscount;
		}
	}

	// Token: 0x170021B7 RID: 8631
	// (get) Token: 0x0600CAC1 RID: 51905 RVA: 0x001FDDC5 File Offset: 0x001FBFC5
	public float ScavKillExpPenalty
	{
		get
		{
			return this.MarkOfUnknownTemplateClass.ScavKillExpPenalty;
		}
	}

	// Token: 0x170021B8 RID: 8632
	// (get) Token: 0x0600CAC2 RID: 51906 RVA: 0x001FDDD2 File Offset: 0x001FBFD2
	public float ScavKillStandingPenalty
	{
		get
		{
			return this.MarkOfUnknownTemplateClass.ScavKillStandingPenalty;
		}
	}

	// Token: 0x0600CAC3 RID: 51907 RVA: 0x001FDDDF File Offset: 0x001FBFDF
	public MarkOfUnknownItemClass(string id, MarkOfUnknownTemplateClass template) : base(id, template)
	{
		this.MarkOfUnknownTemplateClass = template;
	}

	// Token: 0x04009E7E RID: 40574
	[NonSerialized]
	public MarkOfUnknownTemplateClass MarkOfUnknownTemplateClass;
}
