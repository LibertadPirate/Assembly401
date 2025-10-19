using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020002C1 RID: 705
public class GClass462 : BotReload
{
	// Token: 0x060013C9 RID: 5065 RVA: 0x00183092 File Offset: 0x00181292
	public GClass462(BotOwner owner, Weapon weapon) : base(owner, weapon)
	{
	}

	// Token: 0x060013CA RID: 5066 RVA: 0x0018309C File Offset: 0x0018129C
	public override bool FightShallReload()
	{
		return false;
	}

	// Token: 0x060013CB RID: 5067 RVA: 0x0018309F File Offset: 0x0018129F
	public override void Reload()
	{
	}

	// Token: 0x060013CC RID: 5068 RVA: 0x001830A1 File Offset: 0x001812A1
	public override bool CanReload(bool withCheckByPeriod, out MagazineItemClass foundMag, out List<AmmoItemClass> ammoForInternalReload)
	{
		foundMag = null;
		ammoForInternalReload = null;
		return false;
	}
}
