using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020002BF RID: 703
public abstract class BotReload : GClass429
{
	// Token: 0x17000466 RID: 1126
	// (get) Token: 0x060013A9 RID: 5033 RVA: 0x00182F7D File Offset: 0x0018117D
	public IFirearmHandsController ShootController
	{
		get
		{
			return this.BotOwner_0.WeaponManager.ShootController;
		}
	}

	// Token: 0x17000467 RID: 1127
	// (get) Token: 0x060013AA RID: 5034 RVA: 0x00182F8F File Offset: 0x0018118F
	// (set) Token: 0x060013AB RID: 5035 RVA: 0x00182F97 File Offset: 0x00181197
	public bool NoAmmoForReloadCached { get; set; }

	// Token: 0x17000468 RID: 1128
	// (get) Token: 0x060013AC RID: 5036 RVA: 0x002B8C18 File Offset: 0x002B6E18
	public int MaxBulletCount
	{
		get
		{
			if (this.ShootController == null)
			{
				return 0;
			}
			Weapon item = this.ShootController.Item;
			if (item.ReloadMode == Weapon.EReloadMode.OnlyBarrel)
			{
				return item.Chambers.Length;
			}
			return item.GetCurrentMagazine().MaxCount;
		}
	}

	// Token: 0x17000469 RID: 1129
	// (get) Token: 0x060013AD RID: 5037 RVA: 0x002B8C58 File Offset: 0x002B6E58
	public int BulletCount
	{
		get
		{
			if (this.ShootController == null)
			{
				return 0;
			}
			Weapon item = this.ShootController.Item;
			if (item.ReloadMode == Weapon.EReloadMode.OnlyBarrel)
			{
				return item.ChamberAmmoCount;
			}
			MagazineItemClass currentMagazine = item.GetCurrentMagazine();
			if (this.Reloading && this.ReloadType == BotReload.EReloadType.AmmoReload && item.MustBoltBeOpennedForInternalReload)
			{
				return 1;
			}
			if (currentMagazine != null)
			{
				return currentMagazine.Count + item.ChamberAmmoCount;
			}
			return 0;
		}
	}

	// Token: 0x1700046A RID: 1130
	// (get) Token: 0x060013AE RID: 5038 RVA: 0x00182FA0 File Offset: 0x001811A0
	// (set) Token: 0x060013AF RID: 5039 RVA: 0x00182FA8 File Offset: 0x001811A8
	public bool Reloading
	{
		get
		{
			return this.Reloading_1;
		}
		set
		{
			this.Reloading_1 = value;
			if (this.Reloading_1)
			{
				this.BotOwner_0.ShootData.EndShoot();
				this.ReloadStartTime = Time.time;
			}
		}
	}

	// Token: 0x060013B0 RID: 5040 RVA: 0x00182FD4 File Offset: 0x001811D4
	public BotReload(BotOwner owner, Weapon weapon) : base(owner)
	{
		this.Weapon = weapon;
		this.Player = owner.GetPlayer;
	}

	// Token: 0x060013B1 RID: 5041 RVA: 0x002B8CC0 File Offset: 0x002B6EC0
	public static BotReload Create(BotOwner owner, Weapon weapon, EquipmentSlot slot)
	{
		if (slot == EquipmentSlot.Scabbard)
		{
			return new GClass462(owner, weapon);
		}
		if (weapon is RevolverItemClass)
		{
			return new GClass464(owner, weapon);
		}
		if (weapon.ReloadMode == Weapon.EReloadMode.ExternalMagazine)
		{
			return new GClass461(owner, weapon);
		}
		if (weapon.ReloadMode == Weapon.EReloadMode.OnlyBarrel)
		{
			return new GClass463(owner, weapon);
		}
		if (weapon.ReloadMode != Weapon.EReloadMode.InternalMagazine)
		{
			Weapon.EReloadMode reloadMode = weapon.ReloadMode;
		}
		return new GClass461(owner, weapon);
	}

	// Token: 0x060013B2 RID: 5042 RVA: 0x002B8D24 File Offset: 0x002B6F24
	public virtual bool FightShallReload()
	{
		if (this.BotOwner_0.Medecine.Using)
		{
			return false;
		}
		if (!this.BotOwner_0.WeaponManager.IsWeaponReady)
		{
			return false;
		}
		if (this.BotOwner_0.WeaponManager.Malfunctions.HaveMalfunction() && this.BotOwner_0.WeaponManager.Malfunctions.MalfunctionType() != Weapon.EMalfunctionState.Misfire)
		{
			return false;
		}
		if (this.Reloading)
		{
			BotLogicDecision? lastDecision = this.BotOwner_0.Brain.LastDecision;
			bool flag;
			if (lastDecision != null)
			{
				BotLogicDecision valueOrDefault = lastDecision.GetValueOrDefault();
				if (valueOrDefault == BotLogicDecision.heal || valueOrDefault == BotLogicDecision.healStimulators)
				{
					flag = true;
					goto IL_99;
				}
			}
			flag = false;
			IL_99:
			if (flag)
			{
				this.TryStopReload();
			}
			return true;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		int bulletCount = this.BulletCount;
		if (bulletCount <= 0)
		{
			return !this.BotOwner_0.WeaponManager.Selector.ShallChangeIfNoAmmo(goalEnemy);
		}
		int maxBulletCount = this.MaxBulletCount;
		float num = (float)bulletCount / (float)maxBulletCount;
		if (this.BotOwner_0.Memory.IsPeace)
		{
			return num < this.BotOwner_0.Settings.FileSettings.Shoot.RELOAD_PECNET_NO_ENEMY;
		}
		if (goalEnemy != null && goalEnemy.IsVisible)
		{
			return false;
		}
		if (goalEnemy != null && !goalEnemy.IsVisible && Time.time - goalEnemy.TimeLastSeen > this.BotOwner_0.Settings.FileSettings.Shoot.NOT_TO_SEE_ENEMY_TO_WANT_RELOAD_SEC)
		{
			return num < this.BotOwner_0.Settings.FileSettings.Shoot.NOT_TO_SEE_ENEMY_TO_WANT_RELOAD_PERCENT;
		}
		if (this.BotOwner_0.Memory.GoalTarget.HavePlaceTarget() && this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return num < this.BotOwner_0.Settings.FileSettings.Shoot.RELOAD_PECNET_NO_ENEMY;
		}
		return this.BotOwner_0.BotRequestController.HaveActivatedRequests() && num < this.BotOwner_0.Settings.FileSettings.Shoot.RELOAD_PECNET_NO_ENEMY;
	}

	// Token: 0x060013B3 RID: 5043 RVA: 0x002B8F20 File Offset: 0x002B7120
	public void CheckReloadLongTime()
	{
		if (this.Reloading)
		{
			float num = Time.time - this.ReloadStartTime;
			int num2 = (this.ReloadType == BotReload.EReloadType.MagReload) ? 16 : 40;
			if (num > (float)num2 && !this.ReloadFailDebug)
			{
				this.ReloadFailDebug = true;
				if (this.ShootController != null && this.ShootController.Item != null)
				{
					this.ShootController.Item.Id + "  " + this.ShootController.Item.Name;
				}
				this.Reloading = false;
			}
		}
	}

	// Token: 0x060013B4 RID: 5044 RVA: 0x002B8FAC File Offset: 0x002B71AC
	public bool CanReload(bool withCheckByPeriod)
	{
		MagazineItemClass magazineItemClass;
		List<AmmoItemClass> list;
		return this.CanReload(withCheckByPeriod, out magazineItemClass, out list);
	}

	// Token: 0x060013B5 RID: 5045
	public abstract bool CanReload(bool withCheckByPeriod, out MagazineItemClass foundMag, out List<AmmoItemClass> ammoForInternalReload);

	// Token: 0x060013B6 RID: 5046 RVA: 0x002B8FC4 File Offset: 0x002B71C4
	public bool CanReloadPreCheck(bool withCheckByPeriod, out MagazineItemClass currentMagazine)
	{
		currentMagazine = null;
		if (this.ShootController == null)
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
		currentMagazine = this.BotOwner_0.WeaponManager.CurrentWeapon.GetCurrentMagazine();
		if (currentMagazine != null && currentMagazine.MaxCount == this.BotOwner_0.WeaponManager.CurrentWeapon.GetCurrentMagazineCount())
		{
			return false;
		}
		if (this.Reloading)
		{
			float num = Time.time - this.ReloadStartTime;
			int num2 = (this.ReloadType == BotReload.EReloadType.MagReload) ? 16 : 40;
			if (num > (float)num2 && !this.ReloadFailDebug)
			{
				this.ReloadFailDebug = true;
				if (this.ShootController != null && this.ShootController.Item != null)
				{
					this.ShootController.Item.Id + "  " + this.ShootController.Item.Name;
				}
			}
			return false;
		}
		return !this.BotOwner_0.Settings.FileSettings.Shoot.CHANGE_TO_MAIN_WHEN_SUPPORT_NO_AMMO || !this.BotOwner_0.WeaponManager.Selector.TryChangeToMain();
	}

	// Token: 0x060013B7 RID: 5047 RVA: 0x002B90E4 File Offset: 0x002B72E4
	public virtual void Reload()
	{
		if (this.ShootController == null)
		{
			return;
		}
		if (this.BotOwner_0.WeaponManager.Malfunctions.HaveMalfunction() && this.BotOwner_0.WeaponManager.Malfunctions.MalfunctionType() != Weapon.EMalfunctionState.Misfire)
		{
			return;
		}
		this.BotOwner_0.ShootData.EndShoot();
		Weapon item = this.ShootController.Item;
		MagazineItemClass magazineItemClass;
		List<AmmoItemClass> list;
		if (!this.CanReload(false, out magazineItemClass, out list))
		{
			return;
		}
		this.Reloading = true;
		if (magazineItemClass != null)
		{
			this.ReloadMagazine(magazineItemClass);
		}
		if (list != null && list.Count > 0)
		{
			this.ReloadAmmo(list);
		}
	}

	// Token: 0x060013B8 RID: 5048 RVA: 0x002B9178 File Offset: 0x002B7378
	public virtual void ReloadMagazine(MagazineItemClass foundMag)
	{
		BotReload.Class191 @class = new BotReload.Class191();
		@class.botReload_0 = this;
		GClass3393 itemAddress = null;
		@class.magModInWeapon = this.Weapon.GetCurrentMagazine();
		if (@class.magModInWeapon != null)
		{
			itemAddress = this.Player.InventoryController.Inventory.Equipment.GetPrioritizedGridsForUnloadedObject(false).Select(new Func<StashGridClass, GClass3393>(@class.method_0)).FirstOrDefault(new Func<GClass3393, bool>(BotReload.Class190.class190_0.method_0));
		}
		this.ReloadType = BotReload.EReloadType.MagReload;
		this.BotOwner_0.BotTalk.Say(EPhraseTrigger.NeedAmmo, false, null);
		this.ShootController.ReloadMag(foundMag, itemAddress, new Callback(@class.method_1));
	}

	// Token: 0x060013B9 RID: 5049 RVA: 0x002B923C File Offset: 0x002B743C
	public virtual void ReloadAmmo(List<AmmoItemClass> foundAmmo)
	{
		BotReload.Class192 @class = new BotReload.Class192();
		@class.botReload_0 = this;
		@class.stockCount = foundAmmo.Count;
		int num = (this.ShootController.Item.ChamberAmmoCount == 0) ? 1 : 0;
		MagazineItemClass currentMagazine = this.ShootController.Item.GetCurrentMagazine();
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
				this.ShootController.ReloadBarrels(new AmmoPackReloadingClass(list), null, new Callback(@class.method_0));
				return;
			}
			if (this.Weapon is RevolverItemClass)
			{
				this.ShootController.ReloadCylinderMagazine(new AmmoPackReloadingClass(list), new Callback(@class.method_1), false);
				return;
			}
			this.ShootController.ReloadWithAmmo(new AmmoPackReloadingClass(list), new Callback(@class.method_2));
		}
	}

	// Token: 0x060013BA RID: 5050 RVA: 0x00182FF0 File Offset: 0x001811F0
	public void TryStopReload()
	{
		if (this.NextPossibleTryStopReload < Time.time)
		{
			this.NextPossibleTryStopReload = Time.time + 5f;
			this.BotOwner_0.ShootData.Shoot();
		}
	}

	// Token: 0x060013BB RID: 5051 RVA: 0x002B93A4 File Offset: 0x002B75A4
	public bool TryReload()
	{
		if (this.Reloading)
		{
			this.CheckReloadLongTime();
			return false;
		}
		MagazineItemClass magazineItemClass;
		List<AmmoItemClass> list;
		if (this.CanReload(true, out magazineItemClass, out list))
		{
			this.Reload();
			return true;
		}
		if (!this.NoAmmoForReloadCached && magazineItemClass != null)
		{
			return false;
		}
		this.BotOwner_0.WeaponManager.Selector.TrySwitchToLauncherOrChangeWeapon();
		return false;
	}

	// Token: 0x060013BC RID: 5052 RVA: 0x002B93FC File Offset: 0x002B75FC
	public bool method_0(AmmoItemClass ammo)
	{
		return ammo.StackObjectsCount > 0 && this.ShootController.Item.Chambers[0].CanAccept(ammo) && ammo.CheckAction(null).Succeeded;
	}

	// Token: 0x060013BD RID: 5053 RVA: 0x00183021 File Offset: 0x00181221
	public void TryUploadMagazine()
	{
		if (this.NextCanExtraLoadAmmo < Time.time)
		{
			this.NextCanExtraLoadAmmo = Time.time + 2f;
			this.method_1();
		}
	}

	// Token: 0x060013BE RID: 5054 RVA: 0x002B9440 File Offset: 0x002B7640
	public MagazineItemClass GetMagazineForReload(Weapon weapon)
	{
		Slot magazineSlot = weapon.GetMagazineSlot();
		BotReload.PreallocatedMagazineList.Clear();
		this.Player.InventoryController.GetReachableItemsOfTypeNonAlloc<MagazineItemClass>(BotReload.PreallocatedMagazineList, null);
		MagazineItemClass magazineItemClass = null;
		foreach (MagazineItemClass magazineItemClass2 in BotReload.PreallocatedMagazineList)
		{
			if (magazineItemClass2.Count != 0 && InteractionsHandlerClass.CheckMoveIgnoringTargetItem(magazineItemClass2, magazineSlot, this.Player.InventoryController).Succeeded && (magazineItemClass == null || magazineItemClass.Count < magazineItemClass2.Count))
			{
				magazineItemClass = magazineItemClass2;
			}
		}
		if (magazineItemClass == null)
		{
			this.method_1();
		}
		BotReload.PreallocatedMagazineList.Clear();
		return magazineItemClass;
	}

	// Token: 0x060013BF RID: 5055 RVA: 0x002B9504 File Offset: 0x002B7704
	public virtual void AddAmmoToPockets(string templateId, int targetCount)
	{
		BotReload.Class193 @class = new BotReload.Class193();
		@class.templateId = templateId;
		if (this.Player == null || this.Player.HealthController == null || !this.Player.HealthController.IsAlive)
		{
			return;
		}
		InventoryController inventoryController = this.Player.InventoryController;
		Item containedItem = inventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.SecuredContainer).ContainedItem;
		if (containedItem == null)
		{
			return;
		}
		Item containedItem2 = inventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.Pockets).ContainedItem;
		Item containedItem3 = inventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.TacticalVest).ContainedItem;
		Item item = containedItem.GetAllItems().FirstOrDefault(new Func<Item, bool>(@class.method_0));
		if (item == null)
		{
			return;
		}
		Item item2 = containedItem2.GetAllItems().Concat((containedItem3 != null) ? containedItem3.GetAllItems() : Enumerable.Empty<Item>()).FirstOrDefault(new Func<Item, bool>(@class.method_1));
		if (item2 == null)
		{
			CompoundItem compoundItem = containedItem2 as CompoundItem;
			int num = 1;
			if (item.StackMaxSize <= 1)
			{
				num = 2;
			}
			if (0 < num)
			{
				IEnumerable<Item> allItems = containedItem.GetAllItems();
				Func<Item, bool> predicate;
				if ((predicate = @class.func_0) == null)
				{
					predicate = (@class.func_0 = new Func<Item, bool>(@class.method_2));
				}
				item = allItems.FirstOrDefault(predicate);
				if (item == null)
				{
					return;
				}
				GStruct153 operationResult = compoundItem.Apply(inventoryController, item, item.StackObjectsCount, true);
				if (operationResult.Failed)
				{
					return;
				}
				inventoryController.TryRunNetworkTransaction(operationResult, null);
				return;
			}
		}
		int num2 = Mathf.Clamp(targetCount, 10, item2.StackMaxSize) - item2.StackObjectsCount;
		GStruct153 operationResult2;
		if (item.StackObjectsCount <= num2)
		{
			operationResult2 = InteractionsHandlerClass.Merge(item, item2, inventoryController, true);
		}
		else
		{
			operationResult2 = InteractionsHandlerClass.TransferMax(item, item2, num2, inventoryController, true);
		}
		inventoryController.TryRunNetworkTransaction(operationResult2, null);
	}

	// Token: 0x060013C0 RID: 5056 RVA: 0x002B96CC File Offset: 0x002B78CC
	public void method_1()
	{
		BotReload.Class194 @class = new BotReload.Class194();
		if (this.Player == null || !this.Player.HealthController.IsAlive || this.ShootController == null)
		{
			return;
		}
		Weapon item = this.ShootController.Item;
		if (item == null)
		{
			return;
		}
		if (item.ReloadMode != Weapon.EReloadMode.ExternalMagazine)
		{
			return;
		}
		@class.magazineSlot = item.GetMagazineSlot();
		if (@class.magazineSlot == null)
		{
			return;
		}
		BotReload.PreallocatedMagazineList.Clear();
		this.Player.InventoryController.GetReachableItemsOfTypeNonAlloc<MagazineItemClass>(BotReload.PreallocatedMagazineList, new Predicate<MagazineItemClass>(@class.method_0));
		if (BotReload.PreallocatedMagazineList.Count == 0)
		{
			bool useSimpleAnimator = this.BotOwner_0.Profile.Info.Settings.UseSimpleAnimator;
			return;
		}
		for (int i = 0; i < BotReload.PreallocatedMagazineList.Count; i++)
		{
			MagazineItemClass magazineItemClass = BotReload.PreallocatedMagazineList[i];
			if (magazineItemClass.Count < magazineItemClass.MaxCount)
			{
				this.method_2(item, magazineItemClass);
			}
		}
		BotReload.PreallocatedMagazineList.Clear();
	}

	// Token: 0x060013C1 RID: 5057 RVA: 0x002B97D4 File Offset: 0x002B79D4
	public void method_2(Weapon weapon, MagazineItemClass foundMag)
	{
		if (!this.Player.HealthController.IsAlive)
		{
			return;
		}
		AmmoItemClass ammoItemClass = this.method_3(weapon, foundMag);
		if (ammoItemClass == null)
		{
			this.NoAmmoForReloadCached = true;
			return;
		}
		this.NoAmmoForReloadCached = false;
		GStruct153 operationResult = foundMag.Apply(this.BotOwner_0.GetPlayer.InventoryController, ammoItemClass, ammoItemClass.StackObjectsCount, true);
		this.BotOwner_0.GetPlayer.InventoryController.TryRunNetworkTransaction(operationResult, new Callback(BotReload.smethod_0));
	}

	// Token: 0x060013C2 RID: 5058 RVA: 0x002B9854 File Offset: 0x002B7A54
	public AmmoItemClass method_3(Weapon weapon, MagazineItemClass foundMag)
	{
		Slot slot = weapon.HasChambers ? weapon.Chambers[0] : null;
		BotReload.PreallocatedAmmoList.Clear();
		this.Player.InventoryController.GetAcceptableItemsNonAlloc<AmmoItemClass>(BotReload.AvailableEquipmentSlots, BotReload.PreallocatedAmmoList, null, null);
		AmmoItemClass ammoItemClass = null;
		foreach (AmmoItemClass ammoItemClass2 in BotReload.PreallocatedAmmoList)
		{
			if (((slot != null && slot.CanAccept(ammoItemClass2)) || foundMag.Cartridges.Filters.CheckItemFilter(ammoItemClass2)) && (ammoItemClass == null || ammoItemClass.StackObjectsCount < ammoItemClass2.StackObjectsCount))
			{
				ammoItemClass = ammoItemClass2;
			}
		}
		BotReload.PreallocatedAmmoList.Clear();
		return ammoItemClass;
	}

	// Token: 0x060013C3 RID: 5059 RVA: 0x00183047 File Offset: 0x00181247
	public virtual void ManualUpdate()
	{
	}

	// Token: 0x060013C4 RID: 5060 RVA: 0x00183049 File Offset: 0x00181249
	public void TryFillMagazines()
	{
		this.method_1();
	}

	// Token: 0x060013C6 RID: 5062 RVA: 0x0018307F File Offset: 0x0018127F
	[CompilerGenerated]
	public static void smethod_0(IResult result)
	{
		bool failed = result.Failed;
	}

	// Token: 0x04000F2C RID: 3884
	[NonSerialized]
	public const int AMMO_RELOAD_MAX_TIME = 40;

	// Token: 0x04000F2D RID: 3885
	[NonSerialized]
	public const int MAG_RELOAD_MAX_TIME = 16;

	// Token: 0x04000F2E RID: 3886
	[NonSerialized]
	public const float PAUSE_BETWEEN_TRY_TO_RELOAD = 0.5f;

	// Token: 0x04000F2F RID: 3887
	[NonSerialized]
	public static EquipmentSlot[] AvailableEquipmentSlots = new EquipmentSlot[]
	{
		EquipmentSlot.Pockets,
		EquipmentSlot.TacticalVest,
		EquipmentSlot.Backpack,
		EquipmentSlot.SecuredContainer
	};

	// Token: 0x04000F30 RID: 3888
	[NonSerialized]
	public static List<MagazineItemClass> PreallocatedMagazineList = new List<MagazineItemClass>();

	// Token: 0x04000F31 RID: 3889
	[NonSerialized]
	public static List<AmmoItemClass> PreallocatedAmmoList = new List<AmmoItemClass>(10);

	// Token: 0x04000F32 RID: 3890
	[NonSerialized]
	public Player Player;

	// Token: 0x04000F33 RID: 3891
	[NonSerialized]
	public float ReloadStartTime;

	// Token: 0x04000F34 RID: 3892
	[NonSerialized]
	public bool Reloading_1;

	// Token: 0x04000F35 RID: 3893
	[NonSerialized]
	public float NextReloadTime;

	// Token: 0x04000F36 RID: 3894
	[NonSerialized]
	public bool ReloadFailDebug;

	// Token: 0x04000F37 RID: 3895
	[NonSerialized]
	public BotReload.EReloadType ReloadType;

	// Token: 0x04000F38 RID: 3896
	[NonSerialized]
	public float NextCanExtraLoadAmmo;

	// Token: 0x04000F39 RID: 3897
	[NonSerialized]
	public float NextPossibleTryStopReload;

	// Token: 0x04000F3A RID: 3898
	[NonSerialized]
	public Weapon Weapon;

	// Token: 0x02002277 RID: 8823
	public enum EReloadType
	{
		// Token: 0x0400D0DA RID: 53466
		MagReload,
		// Token: 0x0400D0DB RID: 53467
		AmmoReload
	}

	// Token: 0x02002278 RID: 8824
	[CompilerGenerated]
	[Serializable]
	public class Class190
	{
		// Token: 0x06010E53 RID: 69203 RVA: 0x0022FBAD File Offset: 0x0022DDAD
		public bool method_0(GClass3393 x)
		{
			return x != null;
		}

		// Token: 0x0400D0DC RID: 53468
		public static readonly BotReload.Class190 class190_0 = new BotReload.Class190();

		// Token: 0x0400D0DD RID: 53469
		public static Func<GClass3393, bool> func_0;
	}

	// Token: 0x02002279 RID: 8825
	[CompilerGenerated]
	public class Class191
	{
		// Token: 0x06010E55 RID: 69205 RVA: 0x0022FBBB File Offset: 0x0022DDBB
		public GClass3393 method_0(StashGridClass grid)
		{
			return grid.FindLocationForItem(this.magModInWeapon);
		}

		// Token: 0x06010E56 RID: 69206 RVA: 0x0022FBC9 File Offset: 0x0022DDC9
		public void method_1(IResult result)
		{
			this.botReload_0.NextReloadTime = Time.time + 0.5f;
			this.botReload_0.Reloading = false;
			this.botReload_0.method_1();
		}

		// Token: 0x0400D0DE RID: 53470
		public MagazineItemClass magModInWeapon;

		// Token: 0x0400D0DF RID: 53471
		public BotReload botReload_0;
	}

	// Token: 0x0200227A RID: 8826
	[CompilerGenerated]
	public class Class192
	{
		// Token: 0x06010E58 RID: 69208 RVA: 0x0022FC00 File Offset: 0x0022DE00
		public void method_0(IResult s)
		{
			this.botReload_0.NextReloadTime = Time.time + 0.5f;
			this.botReload_0.Reloading = false;
			this.botReload_0.AddAmmoToPockets(this.ammoToAdd, this.stockCount);
		}

		// Token: 0x06010E59 RID: 69209 RVA: 0x0022FC40 File Offset: 0x0022DE40
		public void method_1(IResult s)
		{
			this.botReload_0.NextReloadTime = Time.time + 0.5f;
			this.botReload_0.Reloading = false;
			this.botReload_0.AddAmmoToPockets(this.ammoToAdd, this.stockCount);
		}

		// Token: 0x06010E5A RID: 69210 RVA: 0x0022FC80 File Offset: 0x0022DE80
		public void method_2(IResult s)
		{
			this.botReload_0.NextReloadTime = Time.time + 0.5f;
			this.botReload_0.Reloading = false;
			this.botReload_0.AddAmmoToPockets(this.ammoToAdd, this.stockCount);
		}

		// Token: 0x0400D0E0 RID: 53472
		public BotReload botReload_0;

		// Token: 0x0400D0E1 RID: 53473
		public int stockCount;

		// Token: 0x0400D0E2 RID: 53474
		public MongoID ammoToAdd;
	}

	// Token: 0x0200227B RID: 8827
	[CompilerGenerated]
	public class Class193
	{
		// Token: 0x06010E5C RID: 69212 RVA: 0x0022FCC8 File Offset: 0x0022DEC8
		public bool method_0(Item x)
		{
			return x.TemplateId == this.templateId;
		}

		// Token: 0x06010E5D RID: 69213 RVA: 0x0022FCE0 File Offset: 0x0022DEE0
		public bool method_1(Item x)
		{
			return x.TemplateId == this.templateId && x.StackObjectsCount < x.StackMaxSize;
		}

		// Token: 0x06010E5E RID: 69214 RVA: 0x0022FD0A File Offset: 0x0022DF0A
		public bool method_2(Item x)
		{
			return x.TemplateId == this.templateId;
		}

		// Token: 0x0400D0E3 RID: 53475
		public string templateId;

		// Token: 0x0400D0E4 RID: 53476
		public Func<Item, bool> func_0;
	}

	// Token: 0x0200227C RID: 8828
	[CompilerGenerated]
	public class Class194
	{
		// Token: 0x06010E60 RID: 69216 RVA: 0x0022FD2A File Offset: 0x0022DF2A
		public bool method_0(MagazineItemClass mag)
		{
			return this.magazineSlot.CanAccept(mag);
		}

		// Token: 0x0400D0E5 RID: 53477
		public Slot magazineSlot;
	}
}
