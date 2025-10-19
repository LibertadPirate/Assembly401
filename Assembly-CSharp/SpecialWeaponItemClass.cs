using System;
using EFT.InventoryLogic;

// Token: 0x02001A1B RID: 6683
public class SpecialWeaponItemClass : Weapon
{
	// Token: 0x17002234 RID: 8756
	// (get) Token: 0x0600CBD1 RID: 52177 RVA: 0x001FE805 File Offset: 0x001FCA05
	public override bool CanBePickedUp
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600CBD2 RID: 52178 RVA: 0x001FE808 File Offset: 0x001FCA08
	public SpecialWeaponItemClass(string id, SpecialWeaponTemplateClass template) : base(id, template)
	{
	}
}
