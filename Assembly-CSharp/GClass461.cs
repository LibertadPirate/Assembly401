using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020002C0 RID: 704
public class GClass461 : BotReload
{
	// Token: 0x060013C7 RID: 5063 RVA: 0x00183088 File Offset: 0x00181288
	public GClass461(BotOwner owner, Weapon weapon) : base(owner, weapon)
	{
	}

	// Token: 0x060013C8 RID: 5064 RVA: 0x002B991C File Offset: 0x002B7B1C
	public override bool CanReload(bool withCheckByPeriod, out MagazineItemClass foundMag, out List<AmmoItemClass> ammoForInternalReload)
	{
		GClass461.Class195 @class = new GClass461.Class195();
		foundMag = null;
		ammoForInternalReload = null;
		if (base.ShootController == null)
		{
			return false;
		}
		if (!this.FightShallReload())
		{
			return false;
		}
		if (withCheckByPeriod && this.NextReloadTime > Time.time)
		{
			return false;
		}
		if (this.BotOwner_0.WeaponManager.Malfunctions.HaveMalfunction() && this.BotOwner_0.WeaponManager.Malfunctions.MalfunctionType() != Weapon.EMalfunctionState.Misfire)
		{
			return false;
		}
		MagazineItemClass currentMagazine = this.BotOwner_0.WeaponManager.CurrentWeapon.GetCurrentMagazine();
		if (currentMagazine != null && currentMagazine.MaxCount == this.BotOwner_0.WeaponManager.CurrentWeapon.GetCurrentMagazineCount())
		{
			return false;
		}
		if (base.Reloading)
		{
			float num = Time.time - this.ReloadStartTime;
			int num2 = (this.ReloadType == BotReload.EReloadType.MagReload) ? 16 : 40;
			if (num > (float)num2 && !this.ReloadFailDebug)
			{
				this.ReloadFailDebug = true;
				if (base.ShootController != null && base.ShootController.Item != null)
				{
					base.ShootController.Item.Id + "  " + base.ShootController.Item.Name;
				}
			}
			return false;
		}
		if (this.BotOwner_0.Settings.FileSettings.Shoot.CHANGE_TO_MAIN_WHEN_SUPPORT_NO_AMMO && this.BotOwner_0.WeaponManager.Selector.TryChangeToMain())
		{
			return false;
		}
		@class.weapon = base.ShootController.Item;
		if (@class.weapon.ReloadMode == Weapon.EReloadMode.ExternalMagazine)
		{
			if (!(this.BotOwner_0.GetPlayer.HandsController is IFirearmHandsController))
			{
				this.NextReloadTime = Time.time + 0.5f;
				return false;
			}
			foundMag = base.GetMagazineForReload(@class.weapon);
			if (foundMag == null)
			{
				this.BotOwner_0.WeaponManager.Selector.TrySwitchToLauncherOrChangeWeapon();
				this.NextReloadTime = Time.time + 0.5f;
				return false;
			}
			base.TryUploadMagazine();
			this.NextReloadTime = Time.time + 0.5f;
			return base.ShootController.CanStartReload();
		}
		else
		{
			if (@class.weapon.ReloadMode == Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport || (@class.weapon.ReloadMode == Weapon.EReloadMode.InternalMagazine && currentMagazine == null))
			{
				MagazineItemClass magazineForReload = base.GetMagazineForReload(@class.weapon);
				if (magazineForReload != null)
				{
					foundMag = magazineForReload;
					this.NextReloadTime = Time.time + 0.5f;
					return base.ShootController.CanStartReload();
				}
				if (currentMagazine == null)
				{
					this.BotOwner_0.WeaponManager.Selector.TrySwitchToLauncherOrChangeWeapon();
					this.NextReloadTime = Time.time + 0.5f;
					return false;
				}
			}
			BotReload.PreallocatedAmmoList.Clear();
			this.Player.InventoryController.GetAcceptableItemsNonAlloc<AmmoItemClass>(BotReload.AvailableEquipmentSlots, BotReload.PreallocatedAmmoList, new Predicate<AmmoItemClass>(@class.method_0), null);
			if (BotReload.PreallocatedAmmoList.Count > 0)
			{
				ammoForInternalReload = BotReload.PreallocatedAmmoList.ToList<AmmoItemClass>();
				this.NextReloadTime = Time.time + 0.5f;
				return base.ShootController.CanStartReload();
			}
			this.BotOwner_0.WeaponManager.Selector.TryChangeWeaponCauseNoAmmo();
			this.NextReloadTime = Time.time + 0.5f;
			return false;
		}
	}

	// Token: 0x0200227D RID: 8829
	[CompilerGenerated]
	public class Class195
	{
		// Token: 0x06010E62 RID: 69218 RVA: 0x00645530 File Offset: 0x00643730
		public bool method_0(AmmoItemClass ammo)
		{
			return ammo.StackObjectsCount > 0 && this.weapon.Chambers[0].CanAccept(ammo) && ammo.CheckAction(null).Succeeded;
		}

		// Token: 0x0400D0E6 RID: 53478
		public Weapon weapon;
	}
}
