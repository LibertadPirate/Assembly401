using System;
using EFT.InventoryLogic;

// Token: 0x02001951 RID: 6481
public class AuxiliaryModItemClass : Mod
{
	// Token: 0x170020E5 RID: 8421
	// (get) Token: 0x0600C902 RID: 51458 RVA: 0x001FCAB2 File Offset: 0x001FACB2
	public override float DurabilityBurnModificator
	{
		get
		{
			return base.GetTemplate<AuxiliaryModTemplateClass>().DurabilityBurnModificator;
		}
	}

	// Token: 0x170020E6 RID: 8422
	// (get) Token: 0x0600C903 RID: 51459 RVA: 0x001FCABF File Offset: 0x001FACBF
	public override float HeatFactor
	{
		get
		{
			return base.GetTemplate<AuxiliaryModTemplateClass>().HeatFactor;
		}
	}

	// Token: 0x170020E7 RID: 8423
	// (get) Token: 0x0600C904 RID: 51460 RVA: 0x001FCACC File Offset: 0x001FACCC
	public override float CoolFactor
	{
		get
		{
			return base.GetTemplate<AuxiliaryModTemplateClass>().CoolFactor;
		}
	}

	// Token: 0x0600C905 RID: 51461 RVA: 0x001FCAD9 File Offset: 0x001FACD9
	public AuxiliaryModItemClass(string id, AuxiliaryModTemplateClass template) : base(id, template)
	{
		if (!template.ShiftsAimCamera.IsZero())
		{
			this.Components.Add(new EyeGuardComponent(this, template));
		}
	}
}
