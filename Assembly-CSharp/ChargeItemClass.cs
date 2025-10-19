using System;

// Token: 0x02001973 RID: 6515
public class ChargeItemClass : GearModItemClass
{
	// Token: 0x170020FC RID: 8444
	// (get) Token: 0x0600C93F RID: 51519 RVA: 0x001FCD16 File Offset: 0x001FAF16
	public override float DurabilityBurnModificator
	{
		get
		{
			return base.GetTemplate<ChargeTemplateClass>().DurabilityBurnModificator;
		}
	}

	// Token: 0x0600C940 RID: 51520 RVA: 0x001FCD23 File Offset: 0x001FAF23
	public ChargeItemClass(string id, ChargeTemplateClass template) : base(id, template)
	{
	}
}
