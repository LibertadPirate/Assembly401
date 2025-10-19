using System;
using Comfort.Common;
using EFT.InventoryLogic;

// Token: 0x020019B4 RID: 6580
public class LauncherTemplateClass : GearModTemplateClass
{
	// Token: 0x17002181 RID: 8577
	// (get) Token: 0x0600CA4A RID: 51786 RVA: 0x00558550 File Offset: 0x00556750
	public WeaponTemplate GhostWeapon
	{
		get
		{
			if (this.WeaponTemplate_0 == null && Singleton<ItemFactoryClass>.Instance.ItemTemplates.ContainsKey(this.LinkedWeapon))
			{
				this.WeaponTemplate_0 = (Singleton<ItemFactoryClass>.Instance.ItemTemplates[this.LinkedWeapon] as WeaponTemplate);
			}
			return this.WeaponTemplate_0;
		}
	}

	// Token: 0x04009E4B RID: 40523
	[NonSerialized]
	public WeaponTemplate WeaponTemplate_0;

	// Token: 0x04009E4C RID: 40524
	public bool UseAmmoWithoutShell;

	// Token: 0x04009E4D RID: 40525
	public string LinkedWeapon;

	// Token: 0x04009E4E RID: 40526
	public Slot[] Chambers = new Slot[0];
}
