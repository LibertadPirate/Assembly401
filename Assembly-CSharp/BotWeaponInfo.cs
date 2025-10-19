using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020002C6 RID: 710
public class BotWeaponInfo
{
	// Token: 0x17000473 RID: 1139
	// (get) Token: 0x0600141B RID: 5147 RVA: 0x0018340E File Offset: 0x0018160E
	public bool IsNowAutomatic
	{
		get
		{
			Weapon weapon = this.weapon;
			return weapon != null && weapon.SelectedFireMode == Weapon.EFireMode.fullauto;
		}
	}

	// Token: 0x17000474 RID: 1140
	// (get) Token: 0x0600141C RID: 5148 RVA: 0x00183424 File Offset: 0x00181624
	public int BulletCount
	{
		get
		{
			return this.Reload.BulletCount;
		}
	}

	// Token: 0x0600141D RID: 5149 RVA: 0x00183431 File Offset: 0x00181631
	public BotWeaponInfo(BotOwner owner, Weapon weapon, EquipmentSlot slot, Func<Weapon.EFireMode, bool> changeAction)
	{
		this.weapon = weapon;
		this.ChangeAction = changeAction;
		this.Reload = BotReload.Create(owner, weapon, slot);
	}

	// Token: 0x0600141E RID: 5150 RVA: 0x00183456 File Offset: 0x00181656
	public void ChangeFireMode(Weapon.EFireMode mode)
	{
		this.ChangeAction(mode);
	}

	// Token: 0x0600141F RID: 5151 RVA: 0x002BB9F4 File Offset: 0x002B9BF4
	public bool CheckHaveAmmoForReload()
	{
		MagazineItemClass magazineItemClass;
		List<AmmoItemClass> list;
		this.Reload.CanReload(false, out magazineItemClass, out list);
		return magazineItemClass != null || (list != null && list.Count > 0);
	}

	// Token: 0x04000F68 RID: 3944
	public Weapon weapon;

	// Token: 0x04000F69 RID: 3945
	public BotReload Reload;

	// Token: 0x04000F6A RID: 3946
	[NonSerialized]
	public Func<Weapon.EFireMode, bool> ChangeAction;
}
