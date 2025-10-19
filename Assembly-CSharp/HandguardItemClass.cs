using System;

// Token: 0x0200199F RID: 6559
public class HandguardItemClass : MasterModItemClass
{
	// Token: 0x1700211A RID: 8474
	// (get) Token: 0x0600C99D RID: 51613 RVA: 0x001FD1AE File Offset: 0x001FB3AE
	public override float HeatFactor
	{
		get
		{
			return base.GetTemplate<HandguardTemplateClass>().HeatFactor;
		}
	}

	// Token: 0x1700211B RID: 8475
	// (get) Token: 0x0600C99E RID: 51614 RVA: 0x001FD1BB File Offset: 0x001FB3BB
	public override float CoolFactor
	{
		get
		{
			return base.GetTemplate<HandguardTemplateClass>().CoolFactor;
		}
	}

	// Token: 0x0600C99F RID: 51615 RVA: 0x001FD1C8 File Offset: 0x001FB3C8
	public HandguardItemClass(string id, HandguardTemplateClass template) : base(id, template)
	{
	}
}
