using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020002C2 RID: 706
public class GClass463 : BotReload
{
	// Token: 0x060013CD RID: 5069 RVA: 0x001830AA File Offset: 0x001812AA
	public GClass463(BotOwner owner, Weapon weapon) : base(owner, weapon)
	{
	}

	// Token: 0x060013CE RID: 5070 RVA: 0x002B9C24 File Offset: 0x002B7E24
	public override bool CanReload(bool withCheckByPeriod, out MagazineItemClass foundMag, out List<AmmoItemClass> ammoForInternalReload)
	{
		GClass463.Class196 @class = new GClass463.Class196();
		@class.gclass463_0 = this;
		foundMag = null;
		ammoForInternalReload = null;
		if (!base.CanReloadPreCheck(withCheckByPeriod, out @class.currentMagazine))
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
				this.BotOwner_0.WeaponManager.Selector.TryChangeWeapon(false);
				this.NextReloadTime = Time.time + 0.5f;
				return false;
			}
			base.TryUploadMagazine();
			this.NextReloadTime = Time.time + 0.5f;
			return base.ShootController.CanStartReload();
		}
		else
		{
			if (@class.weapon.ReloadMode == Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport || (@class.weapon.ReloadMode == Weapon.EReloadMode.InternalMagazine && @class.currentMagazine == null))
			{
				MagazineItemClass magazineForReload = base.GetMagazineForReload(@class.weapon);
				if (magazineForReload != null)
				{
					foundMag = magazineForReload;
					this.NextReloadTime = Time.time + 0.5f;
					return base.ShootController.CanStartReload();
				}
				if (@class.currentMagazine == null)
				{
					this.BotOwner_0.WeaponManager.Selector.TryChangeWeapon(false);
					this.NextReloadTime = Time.time + 0.5f;
					return false;
				}
			}
			BotReload.PreallocatedAmmoList.Clear();
			if (@class.weapon is RevolverItemClass)
			{
				if (!this.BotOwner_0.WeaponManager.InIdleState())
				{
					this.NextReloadTime = Time.time + 0.5f;
					return false;
				}
				this.Player.InventoryController.GetReachableItemsOfTypeNonAlloc<AmmoItemClass>(BotReload.PreallocatedAmmoList, new Predicate<AmmoItemClass>(@class.method_0));
			}
			else
			{
				this.Player.InventoryController.GetAcceptableItemsNonAlloc<AmmoItemClass>(BotReload.AvailableEquipmentSlots, BotReload.PreallocatedAmmoList, new Predicate<AmmoItemClass>(@class.method_1), null);
			}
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

	// Token: 0x060013CF RID: 5071 RVA: 0x002B9E68 File Offset: 0x002B8068
	public override void ReloadAmmo(List<AmmoItemClass> foundAmmo)
	{
		GClass463.Class197 @class = new GClass463.Class197();
		@class.gclass463_0 = this;
		@class.stockCount = foundAmmo.Count;
		int num = (base.ShootController.Item.ChamberAmmoCount == 0) ? 1 : 0;
		MagazineItemClass currentMagazine = base.ShootController.Item.GetCurrentMagazine();
		if (currentMagazine != null)
		{
			num += currentMagazine.MaxCount - currentMagazine.Count;
		}
		List<AmmoItemClass> list = new List<AmmoItemClass>();
		for (int i = 0; i < foundAmmo.Count; i++)
		{
			AmmoItemClass ammoItemClass = foundAmmo[i];
			if (num > 0)
			{
				@class.stockCount = ammoItemClass.StackObjectsCount;
				list.Add(ammoItemClass);
				num -= ammoItemClass.StackObjectsCount;
				if (num <= 0)
				{
					break;
				}
			}
		}
		if (list.Count > 0)
		{
			@class.ammoToAdd = list[0].TemplateId;
			this.ReloadType = BotReload.EReloadType.AmmoReload;
			this.BotOwner_0.BotTalk.Say(EPhraseTrigger.NeedAmmo, false, null);
			if (this.Weapon.ReloadMode == Weapon.EReloadMode.OnlyBarrel)
			{
				base.ShootController.ReloadBarrels(new AmmoPackReloadingClass(list), null, new Callback(@class.method_0));
				return;
			}
			if (this.Weapon is RevolverItemClass)
			{
				base.ShootController.ReloadCylinderMagazine(new AmmoPackReloadingClass(list), new Callback(@class.method_1), false);
				return;
			}
			base.ShootController.ReloadWithAmmo(new AmmoPackReloadingClass(list), new Callback(@class.method_2));
		}
	}

	// Token: 0x0200227E RID: 8830
	[CompilerGenerated]
	public class Class196
	{
		// Token: 0x06010E64 RID: 69220 RVA: 0x0064556C File Offset: 0x0064376C
		public bool method_0(AmmoItemClass ammo)
		{
			return ammo.StackObjectsCount > 0 && this.gclass463_0.Player.InventoryController.Examined(ammo) && ammo.CheckAction(null).Succeeded && this.currentMagazine.CheckCompatibility(ammo);
		}

		// Token: 0x06010E65 RID: 69221 RVA: 0x006455BC File Offset: 0x006437BC
		public bool method_1(AmmoItemClass ammo)
		{
			return ammo.StackObjectsCount > 0 && this.weapon.Chambers[0].CanAccept(ammo) && ammo.CheckAction(null).Succeeded;
		}

		// Token: 0x0400D0E7 RID: 53479
		public GClass463 gclass463_0;

		// Token: 0x0400D0E8 RID: 53480
		public MagazineItemClass currentMagazine;

		// Token: 0x0400D0E9 RID: 53481
		public Weapon weapon;
	}

	// Token: 0x0200227F RID: 8831
	[CompilerGenerated]
	public class Class197
	{
		// Token: 0x06010E67 RID: 69223 RVA: 0x0022FD50 File Offset: 0x0022DF50
		public void method_0(IResult s)
		{
			this.gclass463_0.NextReloadTime = Time.time + 0.5f;
			this.gclass463_0.Reloading = false;
			this.gclass463_0.AddAmmoToPockets(this.ammoToAdd, this.stockCount);
		}

		// Token: 0x06010E68 RID: 69224 RVA: 0x0022FD90 File Offset: 0x0022DF90
		public void method_1(IResult s)
		{
			this.gclass463_0.NextReloadTime = Time.time + 0.5f;
			this.gclass463_0.Reloading = false;
			this.gclass463_0.AddAmmoToPockets(this.ammoToAdd, this.stockCount);
		}

		// Token: 0x06010E69 RID: 69225 RVA: 0x0022FDD0 File Offset: 0x0022DFD0
		public void method_2(IResult s)
		{
			this.gclass463_0.NextReloadTime = Time.time + 0.5f;
			this.gclass463_0.Reloading = false;
			this.gclass463_0.AddAmmoToPockets(this.ammoToAdd, this.stockCount);
		}

		// Token: 0x0400D0EA RID: 53482
		public GClass463 gclass463_0;

		// Token: 0x0400D0EB RID: 53483
		public int stockCount;

		// Token: 0x0400D0EC RID: 53484
		public MongoID ammoToAdd;
	}
}
