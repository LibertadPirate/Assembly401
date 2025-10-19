using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020002C9 RID: 713
public class BotWeaponSelector : GClass429
{
	// Token: 0x1700048D RID: 1165
	// (get) Token: 0x06001463 RID: 5219 RVA: 0x0018374B File Offset: 0x0018194B
	public Item FirstPrimaryWeaponItem
	{
		get
		{
			return this.FirstPrimaryWeaponItem_1;
		}
	}

	// Token: 0x1700048E RID: 1166
	// (get) Token: 0x06001464 RID: 5220 RVA: 0x00183753 File Offset: 0x00181953
	public Item SecondPrimaryWeaponItem
	{
		get
		{
			return this.SecondPrimaryWeaponItem_1;
		}
	}

	// Token: 0x1700048F RID: 1167
	// (get) Token: 0x06001465 RID: 5221 RVA: 0x0018375B File Offset: 0x0018195B
	public EquipmentSlot LastEquipmentSlot
	{
		get
		{
			return this.LastEquipmentSlot_1;
		}
	}

	// Token: 0x17000490 RID: 1168
	// (get) Token: 0x06001466 RID: 5222 RVA: 0x00183763 File Offset: 0x00181963
	public EquipmentSlot EquipmentSlot
	{
		get
		{
			return this.LastEquipmentSlot_1;
		}
	}

	// Token: 0x17000491 RID: 1169
	// (get) Token: 0x06001467 RID: 5223 RVA: 0x0018376B File Offset: 0x0018196B
	// (set) Token: 0x06001468 RID: 5224 RVA: 0x00183773 File Offset: 0x00181973
	public bool CanChangeToMeleeWeapons { get; set; }

	// Token: 0x17000492 RID: 1170
	// (get) Token: 0x06001469 RID: 5225 RVA: 0x0018377C File Offset: 0x0018197C
	// (set) Token: 0x0600146A RID: 5226 RVA: 0x00183784 File Offset: 0x00181984
	public bool IsWeaponReady { get; set; }

	// Token: 0x17000493 RID: 1171
	// (get) Token: 0x0600146B RID: 5227 RVA: 0x0018378D File Offset: 0x0018198D
	// (set) Token: 0x0600146C RID: 5228 RVA: 0x00183795 File Offset: 0x00181995
	public bool IsChanging { get; set; }

	// Token: 0x17000494 RID: 1172
	// (get) Token: 0x0600146D RID: 5229 RVA: 0x0018379E File Offset: 0x0018199E
	public float Single_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.CHANGE_WEAPON_PERIOD;
		}
	}

	// Token: 0x17000495 RID: 1173
	// (get) Token: 0x0600146E RID: 5230 RVA: 0x001837BA File Offset: 0x001819BA
	public bool CanChangeToSecondWeapons
	{
		get
		{
			return this.CanChangeToSecondWeapons_1;
		}
	}

	// Token: 0x0600146F RID: 5231 RVA: 0x001837C2 File Offset: 0x001819C2
	public BotWeaponSelector(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001470 RID: 5232 RVA: 0x001837D9 File Offset: 0x001819D9
	public virtual void Activate()
	{
	}

	// Token: 0x06001471 RID: 5233 RVA: 0x001837DB File Offset: 0x001819DB
	public bool TakePrevWeapon()
	{
		if (this.LastEquipmentSlot_1 == EquipmentSlot.SecondPrimaryWeapon)
		{
			return this.method_0();
		}
		return this.ChangeToMain();
	}

	// Token: 0x06001472 RID: 5234 RVA: 0x002BC664 File Offset: 0x002BA864
	public bool CanChangeWeaponCauseEnemyDistance()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && goalEnemy.Distance > this.BotOwner_0.Settings.FileSettings.Shoot.LOW_DIST_TO_CHANGE_WEAPON && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Shoot.FAR_DIST_TO_CHANGE_WEAPON;
	}

	// Token: 0x06001473 RID: 5235 RVA: 0x001837F3 File Offset: 0x001819F3
	public void TakeMainWeapon()
	{
		this.SetSlotItem(new Callback<IHandsController>(this.OnWeaponTaken), true);
	}

	// Token: 0x06001474 RID: 5236 RVA: 0x00183809 File Offset: 0x00181A09
	public bool TryChangeWeapon(bool ignoreDistance = false)
	{
		if (this.LastEquipmentSlot_1 == this.MainWeapon && (ignoreDistance || this.BotOwner_0.WeaponManager.Selector.CanChangeWeaponCauseEnemyDistance()))
		{
			return this.method_0();
		}
		return this.ChangeToMain();
	}

	// Token: 0x06001475 RID: 5237 RVA: 0x002BC6D4 File Offset: 0x002BA8D4
	public bool TryChangeToMain()
	{
		if (this.CanChangeToSupportWeapons && this.LastEquipmentSlot_1 == this.SupportWeapon)
		{
			if (this.BotOwner_0.Memory.GoalEnemy == null)
			{
				return this.ChangeToMain();
			}
			if (this.BotOwner_0.Memory.GoalEnemy.Distance > this.BotOwner_0.Settings.FileSettings.Shoot.DIST_TO_CHANGE_TO_MAIN)
			{
				return this.ChangeToMain();
			}
		}
		return false;
	}

	// Token: 0x06001476 RID: 5238 RVA: 0x002BC74C File Offset: 0x002BA94C
	public void TrySwitchToLauncherOrChangeWeapon()
	{
		BotWeaponManager weaponManager = this.BotOwner_0.WeaponManager;
		BotUnderbarrelLauncherController underbarrelLauncherController = weaponManager.UnderbarrelLauncherController;
		if (underbarrelLauncherController.CanUseInsteadOfReload())
		{
			underbarrelLauncherController.TryEnable(null);
			return;
		}
		if (this.BotOwner_0.Memory.HaveEnemy)
		{
			weaponManager.Selector.TryChangeWeapon(true);
			return;
		}
		underbarrelLauncherController.TryEnableReloadDisable(null);
	}

	// Token: 0x06001477 RID: 5239 RVA: 0x00183840 File Offset: 0x00181A40
	public bool method_0()
	{
		return this.CanChangeToSupportWeapons && this.TryChangeToSlot(this.SupportWeapon, false, null);
	}

	// Token: 0x06001478 RID: 5240 RVA: 0x0018385A File Offset: 0x00181A5A
	public void ChangeToMelee()
	{
		this.TryChangeToSlot(this.MeleeWeapon, false, null);
	}

	// Token: 0x06001479 RID: 5241 RVA: 0x0018386B File Offset: 0x00181A6B
	public bool ChangeToMain()
	{
		return this.TryChangeToSlot(this.MainWeapon, true, null);
	}

	// Token: 0x0600147A RID: 5242 RVA: 0x0018387B File Offset: 0x00181A7B
	public bool ChangeToSecond(Action<Result<IHandsController>> callback = null)
	{
		return this.TryChangeToSlot(this.SecondWeapon, false, callback);
	}

	// Token: 0x0600147B RID: 5243 RVA: 0x002BC7A4 File Offset: 0x002BA9A4
	public virtual bool TryChangeToSlot(EquipmentSlot slot, bool changeToMain, Action<Result<IHandsController>> callback = null)
	{
		BotWeaponSelector.Class208 @class = new BotWeaponSelector.Class208();
		@class.botWeaponSelector_0 = this;
		@class.slot = slot;
		@class.callback = callback;
		if (!this.IsWeaponReady)
		{
			return false;
		}
		bool flag;
		if (changeToMain)
		{
			flag = true;
		}
		else if (@class.slot == EquipmentSlot.Scabbard)
		{
			flag = this.CanChangeToMeleeWeapons;
		}
		else if (@class.slot == EquipmentSlot.SecondPrimaryWeapon)
		{
			flag = this.CanChangeToSecondWeapons;
		}
		else
		{
			flag = this.CanChangeToSupportWeapons;
		}
		if (flag && !this.BotOwner_0.WeaponManager.Reload.Reloading && this.NextChangeTime < Time.time)
		{
			this.NextChangeTime = Time.time + this.Single_0;
			this.IsWeaponReady = false;
			this.StartChangeTime = Time.time;
			this.BotOwner_0.WeaponManager.Reload.TryFillMagazines();
			this.BotOwner_0.GetPlayer.SetSlotItem(@class.slot, new Callback<IHandsController>(@class.method_0));
			return true;
		}
		return false;
	}

	// Token: 0x0600147C RID: 5244 RVA: 0x002BC890 File Offset: 0x002BAA90
	public virtual void OnWeaponTaken(Result<IHandsController> x)
	{
		this.IsChanging = false;
		bool flag = false;
		if (x.Succeed)
		{
			this.BotOwner_0.WeaponManager.UpdateHandsController(x.Value, out flag);
		}
		if (this.BotOwner_0.BotState != EBotState.Active)
		{
			if (this.BotOwner_0.BotState != EBotState.PreActive)
			{
				this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 0.5f, new Action(this.TakeMainWeapon));
			}
			return;
		}
		if (!flag)
		{
			this.ErrorCounter++;
			if (this.ErrorCounter < 20)
			{
				this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 0.5f, new Action(this.TakeMainWeapon));
			}
		}
	}

	// Token: 0x0600147D RID: 5245 RVA: 0x002BC950 File Offset: 0x002BAB50
	public virtual void SetSlotItem(Callback<IHandsController> onSpawn, bool order)
	{
		this.FindItemsInSlots(false);
		this.IsChanging = true;
		Player getPlayer = this.BotOwner_0.GetPlayer;
		if (order)
		{
			if (this.FirstPrimaryWeaponItem_1 != null)
			{
				if (getPlayer.HandsController.Item == this.FirstPrimaryWeaponItem_1)
				{
					onSpawn(new Result<IHandsController>(getPlayer.HandsController));
					return;
				}
				this.MainWeapon = EquipmentSlot.FirstPrimaryWeapon;
				getPlayer.SetSlotItem(this.MainWeapon, onSpawn);
				return;
			}
			else if (this.SecondPrimaryWeaponItem_1 != null)
			{
				if (getPlayer.HandsController.Item == this.SecondPrimaryWeaponItem_1)
				{
					onSpawn(new Result<IHandsController>(getPlayer.HandsController));
					return;
				}
				this.MainWeapon = EquipmentSlot.SecondPrimaryWeapon;
				getPlayer.SetSlotItem(EquipmentSlot.SecondPrimaryWeapon, onSpawn);
				return;
			}
		}
		else if (this.SecondPrimaryWeaponItem_1 != null)
		{
			if (getPlayer.HandsController.Item == this.SecondPrimaryWeaponItem_1)
			{
				onSpawn(new Result<IHandsController>(getPlayer.HandsController));
				return;
			}
			getPlayer.SetSlotItem(EquipmentSlot.SecondPrimaryWeapon, onSpawn);
			return;
		}
		else if (this.FirstPrimaryWeaponItem_1 != null)
		{
			if (getPlayer.HandsController.Item == this.FirstPrimaryWeaponItem_1)
			{
				onSpawn(new Result<IHandsController>(getPlayer.HandsController));
				return;
			}
			getPlayer.SetSlotItem(EquipmentSlot.FirstPrimaryWeapon, onSpawn);
			return;
		}
		if (this.HolsterItem == null)
		{
			string str = getPlayer.InventoryController.Inventory.Equipment.AllSlots.Aggregate("", new Func<string, Slot, string>(BotWeaponSelector.Class207.class207_0.method_0));
			Debug.LogError("Bot can't find weapon for self: " + str);
			return;
		}
		if (getPlayer.HandsController.Item == this.HolsterItem)
		{
			onSpawn(new Result<IHandsController>(getPlayer.HandsController));
			return;
		}
		this.MainWeapon = EquipmentSlot.Holster;
		getPlayer.SetSlotItem(EquipmentSlot.Holster, onSpawn);
	}

	// Token: 0x0600147E RID: 5246 RVA: 0x0018388B File Offset: 0x00181A8B
	public void UpdateWeaponsList()
	{
		this.FindItemsInSlots(true);
	}

	// Token: 0x0600147F RID: 5247 RVA: 0x002BCAF8 File Offset: 0x002BACF8
	public virtual void FindItemsInSlots(bool anyway)
	{
		if (this.IsFound && !anyway)
		{
			return;
		}
		InventoryEquipment equipment = this.BotOwner_0.GetPlayer.InventoryController.Inventory.Equipment;
		this.FirstPrimaryWeaponItem_1 = equipment.GetSlot(EquipmentSlot.FirstPrimaryWeapon).ContainedItem;
		this.SecondPrimaryWeaponItem_1 = equipment.GetSlot(EquipmentSlot.SecondPrimaryWeapon).ContainedItem;
		this.HolsterItem = equipment.GetSlot(EquipmentSlot.Holster).ContainedItem;
		this.Melee = equipment.GetSlot(EquipmentSlot.Scabbard).ContainedItem;
		this.CanChangeToMeleeWeapons = (this.Melee != null);
		this.IsFound = true;
		Weapon weapon = null;
		Weapon weapon2 = null;
		Weapon weapon3 = this.SecondPrimaryWeaponItem_1 as Weapon;
		if (weapon3 != null)
		{
			this.SupportWeapon = EquipmentSlot.SecondPrimaryWeapon;
			this.SecondWeapon = EquipmentSlot.SecondPrimaryWeapon;
			weapon = (weapon2 = weapon3);
		}
		else
		{
			Weapon weapon4 = this.HolsterItem as Weapon;
			if (weapon4 != null)
			{
				this.SupportWeapon = EquipmentSlot.Holster;
				weapon = weapon4;
			}
		}
		this.CanChangeToSupportWeapons = (this.FirstPrimaryWeaponItem_1 is Weapon && weapon != null);
		this.CanChangeToSecondWeapons_1 = (weapon2 != null);
	}

	// Token: 0x06001480 RID: 5248 RVA: 0x002BCBF0 File Offset: 0x002BADF0
	public void TryChangeWeaponCauseNoAmmo()
	{
		bool flag;
		if (!(flag = (this.LastEquipmentSlot_1 == this.MainWeapon)))
		{
			this.CanChangeToSecondWeapons_1 = false;
			this.CanChangeToSupportWeapons = false;
		}
		if (this.BotOwner_0.Settings.FileSettings.Shoot.TRY_CHANGE_WEAPON_WHEN_RELOAD || !flag)
		{
			this.TrySwitchToLauncherOrChangeWeapon();
		}
	}

	// Token: 0x06001481 RID: 5249 RVA: 0x002BCC44 File Offset: 0x002BAE44
	public bool ShallChangeIfNoAmmo(EnemyInfo goalEnemy)
	{
		if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.CanUseInsteadOfReload())
		{
			return true;
		}
		if (goalEnemy == null)
		{
			return false;
		}
		if (!goalEnemy.IsVisible)
		{
			return false;
		}
		if (!this.CanChangeToSupportWeapons)
		{
			return false;
		}
		if (this.LastEquipmentSlot_1 != this.MainWeapon)
		{
			return false;
		}
		if (this.PrevChangeWeaponTime + 25f > Time.time)
		{
			return false;
		}
		if (goalEnemy.Distance <= this.BotOwner_0.Settings.FileSettings.Shoot.LOW_DIST_TO_CHANGE_WEAPON)
		{
			return false;
		}
		if (goalEnemy.Distance >= this.BotOwner_0.Settings.FileSettings.Shoot.FAR_DIST_TO_CHANGE_WEAPON)
		{
			return false;
		}
		this.PrevChangeWeaponTime = Time.time;
		if (this.SupportWeapon == EquipmentSlot.Holster && this.BotOwner_0.WeaponManager.PistolWeaponInfo != null)
		{
			BotWeaponInfo pistolWeaponInfo = this.BotOwner_0.WeaponManager.PistolWeaponInfo;
			if (pistolWeaponInfo != null && pistolWeaponInfo.BulletCount == 0)
			{
				return false;
			}
		}
		if (this.SupportWeapon == EquipmentSlot.SecondPrimaryWeapon && this.BotOwner_0.WeaponManager.SecondWeaponInfo != null && this.BotOwner_0.WeaponManager.SecondWeaponInfo.BulletCount == 0)
		{
			return false;
		}
		if (GClass856.IsTrue100(goalEnemy.Person.AIData.HaveHelmet ? this.BotOwner_0.Settings.FileSettings.Shoot.CHANCE_TO_CHANGE_WEAPON_WITH_HELMET : this.BotOwner_0.Settings.FileSettings.Shoot.CHANCE_TO_CHANGE_WEAPON))
		{
			this.method_0();
			return true;
		}
		return false;
	}

	// Token: 0x06001482 RID: 5250 RVA: 0x002BCDCC File Offset: 0x002BAFCC
	public virtual void ManualUpdate()
	{
		if (!this.ErrorStuckLog && this.StartChangeTime > 0f && Time.time - this.StartChangeTime > 20f)
		{
			this.ErrorStuckLog = true;
		}
		if (this.CanChangeToSupportWeapons && this.IsWeaponReady)
		{
			if (this.LastEquipmentSlot_1 == this.SupportWeapon)
			{
				EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
				if (goalEnemy == null)
				{
					this.ChangeToMain();
					return;
				}
				if (Time.time - goalEnemy.TimeLastSeen > 30f)
				{
					this.ChangeToMain();
				}
				return;
			}
		}
	}

	// Token: 0x06001483 RID: 5251 RVA: 0x00183894 File Offset: 0x00181A94
	public void Dispose()
	{
	}

	// Token: 0x04000F84 RID: 3972
	[NonSerialized]
	public const int MAX_ERRORS = 20;

	// Token: 0x04000F85 RID: 3973
	[NonSerialized]
	public const float CHANGE_WEAPON_PERIOD = 25f;

	// Token: 0x04000F86 RID: 3974
	[NonSerialized]
	public Item FirstPrimaryWeaponItem_1;

	// Token: 0x04000F87 RID: 3975
	[NonSerialized]
	public Item SecondPrimaryWeaponItem_1;

	// Token: 0x04000F88 RID: 3976
	[NonSerialized]
	public EquipmentSlot LastEquipmentSlot_1;

	// Token: 0x04000F89 RID: 3977
	[NonSerialized]
	public bool CanChangeToSecondWeapons_1;

	// Token: 0x04000F8A RID: 3978
	[NonSerialized]
	public Item HolsterItem;

	// Token: 0x04000F8B RID: 3979
	[NonSerialized]
	public Item Melee;

	// Token: 0x04000F8C RID: 3980
	[NonSerialized]
	public EquipmentSlot MainWeapon;

	// Token: 0x04000F8D RID: 3981
	[NonSerialized]
	public EquipmentSlot SecondWeapon = EquipmentSlot.SecondPrimaryWeapon;

	// Token: 0x04000F8E RID: 3982
	[NonSerialized]
	public EquipmentSlot MeleeWeapon = EquipmentSlot.Scabbard;

	// Token: 0x04000F8F RID: 3983
	[NonSerialized]
	public EquipmentSlot SupportWeapon;

	// Token: 0x04000F91 RID: 3985
	[NonSerialized]
	public bool ErrorStuckLog;

	// Token: 0x04000F92 RID: 3986
	[NonSerialized]
	public bool IsFound;

	// Token: 0x04000F93 RID: 3987
	[NonSerialized]
	public bool CanChangeToSupportWeapons;

	// Token: 0x04000F94 RID: 3988
	[NonSerialized]
	public float NextChangeTime;

	// Token: 0x04000F95 RID: 3989
	[NonSerialized]
	public int ErrorCounter;

	// Token: 0x04000F96 RID: 3990
	[NonSerialized]
	public float PrevChangeWeaponTime;

	// Token: 0x04000F97 RID: 3991
	[NonSerialized]
	public float StartChangeTime;

	// Token: 0x04000F9A RID: 3994
	public Action<EquipmentSlot> OnActiveEquipmentSlotChanged;

	// Token: 0x0200228C RID: 8844
	[CompilerGenerated]
	[Serializable]
	public class Class207
	{
		// Token: 0x06010E81 RID: 69249 RVA: 0x0064576C File Offset: 0x0064396C
		public string method_0(string current, Slot slot)
		{
			return string.Concat(new string[]
			{
				current,
				"  id:",
				slot.ID,
				"   item:",
				(slot.ContainedItem != null).ToString()
			});
		}

		// Token: 0x0400D10A RID: 53514
		public static readonly BotWeaponSelector.Class207 class207_0 = new BotWeaponSelector.Class207();

		// Token: 0x0400D10B RID: 53515
		public static Func<string, Slot, string> func_0;
	}

	// Token: 0x0200228D RID: 8845
	[CompilerGenerated]
	public class Class208
	{
		// Token: 0x06010E83 RID: 69251 RVA: 0x006457B8 File Offset: 0x006439B8
		public void method_0(Result<IHandsController> x)
		{
			this.botWeaponSelector_0.StartChangeTime = -1f;
			this.botWeaponSelector_0.LastEquipmentSlot_1 = this.slot;
			Action<EquipmentSlot> onActiveEquipmentSlotChanged = this.botWeaponSelector_0.OnActiveEquipmentSlotChanged;
			if (onActiveEquipmentSlotChanged != null)
			{
				onActiveEquipmentSlotChanged(this.slot);
			}
			this.botWeaponSelector_0.OnWeaponTaken(x);
			Action<Result<IHandsController>> action = this.callback;
			if (action == null)
			{
				return;
			}
			action(x);
		}

		// Token: 0x0400D10C RID: 53516
		public BotWeaponSelector botWeaponSelector_0;

		// Token: 0x0400D10D RID: 53517
		public EquipmentSlot slot;

		// Token: 0x0400D10E RID: 53518
		public Action<Result<IHandsController>> callback;
	}
}
