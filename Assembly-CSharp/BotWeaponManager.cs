using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020002C7 RID: 711
public class BotWeaponManager : GClass429
{
	// Token: 0x14000037 RID: 55
	// (add) Token: 0x06001420 RID: 5152 RVA: 0x002BBA28 File Offset: 0x002B9C28
	// (remove) Token: 0x06001421 RID: 5153 RVA: 0x002BBA60 File Offset: 0x002B9C60
	public event Action<IFirearmHandsController> WeaponHandsChangedEvent;

	// Token: 0x17000475 RID: 1141
	// (get) Token: 0x06001422 RID: 5154 RVA: 0x00183465 File Offset: 0x00181665
	public WeaponAIPreset WeaponAIPreset
	{
		get
		{
			return this.PresetCollection.WeaponAIPreset;
		}
	}

	// Token: 0x17000476 RID: 1142
	// (get) Token: 0x06001423 RID: 5155 RVA: 0x00183472 File Offset: 0x00181672
	// (set) Token: 0x06001424 RID: 5156 RVA: 0x0018347A File Offset: 0x0018167A
	public BotWeaponSelector Selector { get; set; }

	// Token: 0x17000477 RID: 1143
	// (get) Token: 0x06001425 RID: 5157 RVA: 0x00183483 File Offset: 0x00181683
	// (set) Token: 0x06001426 RID: 5158 RVA: 0x0018348B File Offset: 0x0018168B
	public BotMeleeWeaponData Melee { get; set; }

	// Token: 0x17000478 RID: 1144
	// (get) Token: 0x06001427 RID: 5159 RVA: 0x00183494 File Offset: 0x00181694
	// (set) Token: 0x06001428 RID: 5160 RVA: 0x0018349C File Offset: 0x0018169C
	public BotStationaryWeaponData Stationary { get; set; }

	// Token: 0x17000479 RID: 1145
	// (get) Token: 0x06001429 RID: 5161 RVA: 0x001834A5 File Offset: 0x001816A5
	// (set) Token: 0x0600142A RID: 5162 RVA: 0x001834AD File Offset: 0x001816AD
	public BotGrenadeController Grenades { get; set; }

	// Token: 0x1700047A RID: 1146
	// (get) Token: 0x0600142B RID: 5163 RVA: 0x001834B6 File Offset: 0x001816B6
	public float Single_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.DITANCE_TO_OFF_AUTO_FIRE;
		}
	}

	// Token: 0x1700047B RID: 1147
	// (get) Token: 0x0600142C RID: 5164 RVA: 0x001834D2 File Offset: 0x001816D2
	public float Single_1
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.DITANCE_TO_ON_AUTO_FIRE;
		}
	}

	// Token: 0x1700047C RID: 1148
	// (get) Token: 0x0600142D RID: 5165 RVA: 0x001834EE File Offset: 0x001816EE
	public BotUnderbarrelLauncherController UnderbarrelLauncherController { get; }

	// Token: 0x1700047D RID: 1149
	// (get) Token: 0x0600142E RID: 5166 RVA: 0x001834F6 File Offset: 0x001816F6
	// (set) Token: 0x0600142F RID: 5167 RVA: 0x001834FE File Offset: 0x001816FE
	public BotMalfunctionData Malfunctions { get; set; }

	// Token: 0x1700047E RID: 1150
	// (get) Token: 0x06001430 RID: 5168 RVA: 0x00183507 File Offset: 0x00181707
	public bool IsMelee
	{
		get
		{
			return this.Melee.MeleeWeaponEquipped;
		}
	}

	// Token: 0x1700047F RID: 1151
	// (get) Token: 0x06001431 RID: 5169 RVA: 0x00183514 File Offset: 0x00181714
	// (set) Token: 0x06001432 RID: 5170 RVA: 0x0018351C File Offset: 0x0018171C
	public IFirearmHandsController ShootController { get; set; }

	// Token: 0x17000480 RID: 1152
	// (get) Token: 0x06001433 RID: 5171 RVA: 0x00183525 File Offset: 0x00181725
	public BotReload Reload
	{
		get
		{
			return this.CurrentWeaponInfo.Reload;
		}
	}

	// Token: 0x17000481 RID: 1153
	// (get) Token: 0x06001434 RID: 5172 RVA: 0x002BBA98 File Offset: 0x002B9C98
	public BotWeaponInfo PistolWeaponInfo
	{
		get
		{
			BotWeaponInfo result;
			if (this.Info.TryGetValue(EquipmentSlot.Holster, out result))
			{
				return result;
			}
			return null;
		}
	}

	// Token: 0x17000482 RID: 1154
	// (get) Token: 0x06001435 RID: 5173 RVA: 0x002BBAB8 File Offset: 0x002B9CB8
	public BotWeaponInfo MainWeaponInfo
	{
		get
		{
			BotWeaponInfo result;
			if (this.Info.TryGetValue(EquipmentSlot.FirstPrimaryWeapon, out result))
			{
				return result;
			}
			return null;
		}
	}

	// Token: 0x17000483 RID: 1155
	// (get) Token: 0x06001436 RID: 5174 RVA: 0x002BBAD8 File Offset: 0x002B9CD8
	public BotWeaponInfo SecondWeaponInfo
	{
		get
		{
			BotWeaponInfo result;
			if (this.Info.TryGetValue(EquipmentSlot.SecondPrimaryWeapon, out result))
			{
				return result;
			}
			return null;
		}
	}

	// Token: 0x17000484 RID: 1156
	// (get) Token: 0x06001437 RID: 5175 RVA: 0x002BBAF8 File Offset: 0x002B9CF8
	public BotWeaponInfo MeleeWeaponInfo
	{
		get
		{
			BotWeaponInfo result;
			if (this.Info.TryGetValue(EquipmentSlot.Scabbard, out result))
			{
				return result;
			}
			return null;
		}
	}

	// Token: 0x17000485 RID: 1157
	// (get) Token: 0x06001438 RID: 5176 RVA: 0x00183532 File Offset: 0x00181732
	// (set) Token: 0x06001439 RID: 5177 RVA: 0x0018353A File Offset: 0x0018173A
	public bool IsReady { get; set; }

	// Token: 0x17000486 RID: 1158
	// (get) Token: 0x0600143A RID: 5178 RVA: 0x00183543 File Offset: 0x00181743
	public bool HaveBullets
	{
		get
		{
			return (float)this.CurrentWeaponInfo.Reload.BulletCount > this.CriticalBulletCount;
		}
	}

	// Token: 0x17000487 RID: 1159
	// (get) Token: 0x0600143B RID: 5179 RVA: 0x0018355E File Offset: 0x0018175E
	public Weapon CurrentWeapon
	{
		get
		{
			if (this.ShootController != null && this.ShootController.Item != null)
			{
				return this.ShootController.Item;
			}
			return null;
		}
	}

	// Token: 0x0600143C RID: 5180 RVA: 0x002BBB18 File Offset: 0x002B9D18
	public void method_0(EquipmentSlot slot)
	{
		if (this.Info == null)
		{
			return;
		}
		BotWeaponInfo currentWeaponInfo;
		if (this.Info.TryGetValue(slot, out currentWeaponInfo))
		{
			this.CurrentWeaponInfo = currentWeaponInfo;
		}
	}

	// Token: 0x17000488 RID: 1160
	// (get) Token: 0x0600143D RID: 5181 RVA: 0x00183582 File Offset: 0x00181782
	public bool IsNowAutomatic
	{
		get
		{
			return this.CurrentWeaponInfo.IsNowAutomatic;
		}
	}

	// Token: 0x17000489 RID: 1161
	// (get) Token: 0x0600143E RID: 5182 RVA: 0x0018358F File Offset: 0x0018178F
	// (set) Token: 0x0600143F RID: 5183 RVA: 0x00183597 File Offset: 0x00181797
	public float AmbushDistance { get; set; } = 100f;

	// Token: 0x1700048A RID: 1162
	// (get) Token: 0x06001440 RID: 5184 RVA: 0x001835A0 File Offset: 0x001817A0
	// (set) Token: 0x06001441 RID: 5185 RVA: 0x001835A8 File Offset: 0x001817A8
	public bool IsCloseWeapon { get; set; }

	// Token: 0x1700048B RID: 1163
	// (get) Token: 0x06001442 RID: 5186 RVA: 0x001835B1 File Offset: 0x001817B1
	public bool IsWeaponReady
	{
		get
		{
			return this.Selector.IsWeaponReady;
		}
	}

	// Token: 0x06001443 RID: 5187 RVA: 0x002BBB48 File Offset: 0x002B9D48
	public BotWeaponManager(BotOwner owner) : base(owner)
	{
		this.PeriodCheckAutoFire = new GClass25(3f, new Action(this.method_6), false);
		this.IsCloseWeapon = false;
		this.PresetCollection = new GClass465(owner);
		this.Melee = new BotMeleeWeaponData(owner);
		this.Stationary = new BotStationaryWeaponData(owner);
		this.Grenades = new BotGrenadeController(owner);
		this.Malfunctions = new BotMalfunctionData(owner);
		this.UnderbarrelLauncherController = new BotUnderbarrelLauncherController(owner);
		WildSpawnType role = owner.Profile.Info.Settings.Role;
		if (role != WildSpawnType.followerBigPipe)
		{
			if (role - WildSpawnType.infectedAssault > 3)
			{
				this.Selector = new BotWeaponSelector(owner);
			}
			else
			{
				this.Selector = new GClass467(owner);
			}
		}
		else
		{
			this.Selector = new GClass466(owner);
		}
		BotWeaponSelector selector = this.Selector;
		selector.OnActiveEquipmentSlotChanged = (Action<EquipmentSlot>)Delegate.Combine(selector.OnActiveEquipmentSlotChanged, new Action<EquipmentSlot>(this.method_0));
	}

	// Token: 0x06001444 RID: 5188 RVA: 0x002BBC50 File Offset: 0x002B9E50
	public virtual void Activate()
	{
		this.Melee.Activate();
		this.Selector.Activate();
		this.Stationary.Activate();
		this.Grenades.Activate();
		this.UnderbarrelLauncherController.Activate();
		this.BotOwner_0.GetPlayer.GetPlayer.BeingHitAction += this.method_2;
		this.BotOwner_0.Memory.OnBulletNear += this.method_1;
	}

	// Token: 0x06001445 RID: 5189 RVA: 0x001835BE File Offset: 0x001817BE
	public void method_1(BotOwner arg1, IPlayer source)
	{
		if (source == null)
		{
			return;
		}
		this.method_3(source.Position);
	}

	// Token: 0x06001446 RID: 5190 RVA: 0x001835D0 File Offset: 0x001817D0
	public void method_2(DamageInfoStruct arg1, EBodyPart arg2, float arg3)
	{
		if (arg1.Player == null)
		{
			return;
		}
		this.method_3(arg1.Player.iPlayer.Position);
	}

	// Token: 0x06001447 RID: 5191 RVA: 0x002BBCD4 File Offset: 0x002B9ED4
	public void method_3(Vector3 from)
	{
		if (this.Single_0 <= 0.1f)
		{
			return;
		}
		if ((from - this.BotOwner_0.Position).sqrMagnitude > this.Single_0 * this.Single_0)
		{
			this.BlockAutoFireUntil = Time.time + 60f;
			this.CurrentWeaponInfo.ChangeFireMode(Weapon.EFireMode.single);
		}
	}

	// Token: 0x06001448 RID: 5192 RVA: 0x001835F1 File Offset: 0x001817F1
	public void PreActivate()
	{
		this.PresetCollection.PreActivate();
		this.BotOwner_0.GetPlayer.HandsController.FastForwardCurrentState();
		this.Selector.TakeMainWeapon();
	}

	// Token: 0x06001449 RID: 5193 RVA: 0x0018361E File Offset: 0x0018181E
	public void StationaryTaken(IFirearmHandsController fireArms, StationaryWeapon stationaryWeapon)
	{
		this.method_4(fireArms, stationaryWeapon);
	}

	// Token: 0x0600144A RID: 5194 RVA: 0x002BBD34 File Offset: 0x002B9F34
	public virtual void ManualUpdate()
	{
		this.PeriodCheckAutoFire.Update();
		this.Selector.ManualUpdate();
		this.Grenades.UpdateCheck();
		this.Grenades.CheckPeriodTime();
		this.Reload.ManualUpdate();
		this.UnderbarrelLauncherController.ManualUpdate();
	}

	// Token: 0x0600144B RID: 5195 RVA: 0x002BBD84 File Offset: 0x002B9F84
	public void CheckCurMainWeapon()
	{
		Player getPlayer = this.BotOwner_0.GetPlayer;
		bool flag = getPlayer.HandsController.Item != this.Selector.SecondPrimaryWeaponItem && getPlayer.HandsController.Item != this.Selector.FirstPrimaryWeaponItem;
		if (this.ShootController.Item != this.Selector.SecondPrimaryWeaponItem)
		{
			bool flag2 = this.ShootController.Item != this.Selector.FirstPrimaryWeaponItem;
		}
		if (!flag)
		{
			this.method_4((IFirearmHandsController)getPlayer.HandsController, null);
		}
	}

	// Token: 0x0600144C RID: 5196 RVA: 0x00183628 File Offset: 0x00181828
	public void UpdateWeaponsList()
	{
		this.Selector.UpdateWeaponsList();
	}

	// Token: 0x0600144D RID: 5197 RVA: 0x00183635 File Offset: 0x00181835
	public void CheckWeaponReady()
	{
		if (this.ShootController != null && this.ShootController.FirearmsAnimator != null && string.IsNullOrEmpty(this.ShootController.FirearmsAnimator.FullIdleStateName))
		{
			this.Selector.IsWeaponReady = true;
		}
	}

	// Token: 0x0600144E RID: 5198 RVA: 0x002BBE20 File Offset: 0x002BA020
	public bool InIdleState()
	{
		return this.ShootController.FirearmsAnimator != null && this.ShootController.FirearmsAnimator.Animator.GetCurrentAnimatorStateInfo(1).IsName(this.ShootController.FirearmsAnimator.FullIdleStateName);
	}

	// Token: 0x0600144F RID: 5199 RVA: 0x002BBE6C File Offset: 0x002BA06C
	public void UpdateHandsController(IHandsController handsController, out bool allFine)
	{
		allFine = false;
		IFirearmHandsController firearmHandsController = handsController as IFirearmHandsController;
		if (firearmHandsController != null)
		{
			this.BotOwner_0.WeaponManager.method_4(firearmHandsController, null);
			this.BotOwner_0.WeaponManager.Melee.UpdateKnifeController(null);
			allFine = true;
			return;
		}
		IKnifeController knifeController = handsController as IKnifeController;
		if (knifeController != null)
		{
			if (!this.Info.ContainsKey(EquipmentSlot.Scabbard))
			{
				this.CurrentWeaponInfo = new BotWeaponInfo(this.BotOwner_0, knifeController.Item as Weapon, EquipmentSlot.Scabbard, new Func<Weapon.EFireMode, bool>(this.method_5));
				this.Info.Add(EquipmentSlot.Scabbard, this.CurrentWeaponInfo);
			}
			this.BotOwner_0.WeaponManager.Melee.UpdateKnifeController(knifeController);
			allFine = true;
		}
	}

	// Token: 0x06001450 RID: 5200 RVA: 0x002BBF20 File Offset: 0x002BA120
	public void method_4(IFirearmHandsController firearmHandsController, [CanBeNull] StationaryWeapon stationaryWeapon)
	{
		if (this.Disposed)
		{
			return;
		}
		if (this.ShootController != null)
		{
			this.ShootController.Item.OnMalfunctionValidate -= this.Malfunctions.ValidateMalfunction;
		}
		this.ShootController = firearmHandsController;
		this.ShootController.Item.OnMalfunctionValidate += this.Malfunctions.ValidateMalfunction;
		if (this.BotOwner_0 == null)
		{
			return;
		}
		LookSensor lookSensor = this.BotOwner_0.LookSensor;
		if (lookSensor != null)
		{
			lookSensor.Init();
		}
		this.IsReady = true;
		if (this.ShootController != null)
		{
			Weapon item = this.ShootController.Item;
			if (item != null)
			{
				this.IsCloseWeapon = (item is PistolItemClass || item is ShotgunItemClass || item is RevolverItemClass);
				this.AmbushDistance = (this.IsCloseWeapon ? this.BotOwner_0.Settings.FileSettings.Mind.PISTOL_SHOTGUN_AMBUSH_DIST : this.BotOwner_0.Settings.FileSettings.Mind.STANDART_AMBUSH_DIST);
				this.Selector.IsWeaponReady = true;
				bool flag = false;
				if (this.BotOwner_0.Settings.FileSettings.Mind.CAN_USE_LONG_COVER_POINTS)
				{
					flag = (item is AssaultRifleItemClass || item is ShotgunItemClass || item is MarksmanRifleItemClass || item is SniperRifleItemClass);
				}
				if (flag)
				{
					this.BotOwner_0.Covers.SetLong();
				}
				else
				{
					this.BotOwner_0.Covers.SetClose();
				}
				this.BotOwner_0.AimingManager.SetWeapon(item);
				this.BotOwner_0.BotPersonalStats.SetWeapon(item);
				if (!this.Info.ContainsKey(this.Selector.EquipmentSlot))
				{
					this.CurrentWeaponInfo = new BotWeaponInfo(this.BotOwner_0, item, this.Selector.EquipmentSlot, new Func<Weapon.EFireMode, bool>(this.method_5));
					this.Info.Add(this.Selector.EquipmentSlot, this.CurrentWeaponInfo);
				}
				this.BotOwner_0.BotLight.FindLight();
				this.PresetCollection.UpdateFirearmsController(stationaryWeapon, this.IsNowAutomatic);
			}
			this.BotOwner_0.AIData.CalcPower();
			Action<IFirearmHandsController> weaponHandsChangedEvent = this.WeaponHandsChangedEvent;
			if (weaponHandsChangedEvent == null)
			{
				return;
			}
			weaponHandsChangedEvent(this.ShootController);
		}
	}

	// Token: 0x06001451 RID: 5201 RVA: 0x0018366F File Offset: 0x0018186F
	public bool method_5(Weapon.EFireMode obj)
	{
		return this.ShootController.ChangeFireMode(obj);
	}

	// Token: 0x06001452 RID: 5202 RVA: 0x002BC174 File Offset: 0x002BA374
	public void method_6()
	{
		if (this.ShootController != null)
		{
			Weapon item = this.ShootController.Item;
			this.method_7(item);
		}
	}

	// Token: 0x06001453 RID: 5203 RVA: 0x002BC19C File Offset: 0x002BA39C
	public void method_7(Weapon weapon)
	{
		if (weapon == null)
		{
			return;
		}
		this.CanBeAutomatic = weapon.WeapFireType.Contains(Weapon.EFireMode.fullauto);
		if (!this.CanBeAutomatic)
		{
			return;
		}
		bool flag = this.BlockAutoFireUntil < Time.time;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (flag)
		{
			if (this.Single_0 > 0f && goalEnemy != null && goalEnemy.Distance > this.Single_0)
			{
				flag = false;
			}
		}
		else if (this.Single_0 > 0f && goalEnemy != null && goalEnemy.Distance < this.Single_1)
		{
			flag = true;
		}
		if (flag)
		{
			if (!this.CurrentWeaponInfo.IsNowAutomatic && weapon.FireMode.FireMode != Weapon.EFireMode.fullauto && (float)GClass856.RandomInclude(0, 100) <= this.BotOwner_0.Settings.FileSettings.Shoot.CHANCE_TO_CHANGE_TO_AUTOMATIC_FIRE_100)
			{
				this.CurrentWeaponInfo.ChangeFireMode(Weapon.EFireMode.fullauto);
				if (!this.IsScatteringFixed)
				{
					this.IsScatteringFixed = true;
					this.BotOwner_0.Settings.FileSettings.Core.ScatteringPerMeter *= this.BotOwner_0.Settings.FileSettings.Shoot.AUTOMATIC_FIRE_SCATTERING_COEF;
					return;
				}
			}
		}
		else if (this.CurrentWeaponInfo.IsNowAutomatic && weapon.FireMode.FireMode == Weapon.EFireMode.fullauto)
		{
			this.CurrentWeaponInfo.ChangeFireMode(Weapon.EFireMode.single);
			this.BlockAutoFireUntil = Time.time + 60f;
		}
	}

	// Token: 0x06001454 RID: 5204 RVA: 0x002BC308 File Offset: 0x002BA508
	public void Dispose()
	{
		this.BotOwner_0.GetPlayer.GetPlayer.BeingHitAction -= this.method_2;
		this.BotOwner_0.Memory.OnBulletNear -= this.method_1;
		BotWeaponSelector selector = this.Selector;
		if (selector != null)
		{
			selector.Dispose();
		}
		this.Selector = null;
		BotMeleeWeaponData melee = this.Melee;
		if (melee != null)
		{
			melee.Dispose();
		}
		this.Melee = null;
		BotStationaryWeaponData stationary = this.Stationary;
		if (stationary != null)
		{
			stationary.Dispose();
		}
		this.Stationary = null;
		BotGrenadeController grenades = this.Grenades;
		if (grenades != null)
		{
			grenades.Dispose();
		}
		this.Grenades = null;
		BotMalfunctionData malfunctions = this.Malfunctions;
		if (malfunctions != null)
		{
			malfunctions.Dispose();
		}
		if (this.ShootController != null && this.ShootController.Item != null && this.Malfunctions != null)
		{
			this.ShootController.Item.OnMalfunctionValidate -= this.Malfunctions.ValidateMalfunction;
		}
		this.Malfunctions = null;
		Dictionary<EquipmentSlot, BotWeaponInfo> info = this.Info;
		if (info != null)
		{
			info.Clear();
		}
		this.Info = null;
		this.ShootController = null;
		this.Disposed = true;
	}

	// Token: 0x06001455 RID: 5205 RVA: 0x0018367D File Offset: 0x0018187D
	public void TryReloadWeaponOrUnderbarrelLauncher()
	{
		if (this.UnderbarrelLauncherController.IsActive)
		{
			if (this.UnderbarrelLauncherController.NeedToReload())
			{
				this.UnderbarrelLauncherController.TryReload(null);
				return;
			}
		}
		else if (!this.HaveBullets)
		{
			this.Reload.TryReload();
		}
	}

	// Token: 0x06001456 RID: 5206 RVA: 0x002BC430 File Offset: 0x002BA630
	public bool CanChangeHands()
	{
		Player getPlayer = this.BotOwner_0.GetPlayer;
		return !(getPlayer == null) && !(getPlayer.HandsController == null) && getPlayer.HealthController.IsAlive && !getPlayer.InventoryController.IsChangingWeapon && !getPlayer.IsInventoryOpened && getPlayer.StateIsSuitableForHandInput && !getPlayer.HandsController.IsInInteractionStrictCheck() && getPlayer.HandsController.CanRemove();
	}

	// Token: 0x04000F6C RID: 3948
	[NonSerialized]
	public GClass465 PresetCollection;

	// Token: 0x04000F6D RID: 3949
	[NonSerialized]
	public Dictionary<EquipmentSlot, BotWeaponInfo> Info = new Dictionary<EquipmentSlot, BotWeaponInfo>();

	// Token: 0x04000F6E RID: 3950
	[NonSerialized]
	public BotWeaponInfo CurrentWeaponInfo;

	// Token: 0x04000F6F RID: 3951
	[NonSerialized]
	public GClass25 PeriodCheckAutoFire;

	// Token: 0x04000F73 RID: 3955
	[NonSerialized]
	public const float BLOCK_AUTO_FIRE_PERIOD = 60f;

	// Token: 0x04000F77 RID: 3959
	[NonSerialized]
	public bool CanBeAutomatic;

	// Token: 0x04000F78 RID: 3960
	[NonSerialized]
	public bool IsScatteringFixed;

	// Token: 0x04000F7B RID: 3963
	public float CriticalBulletCount;

	// Token: 0x04000F7C RID: 3964
	[NonSerialized]
	public float BlockAutoFireUntil;

	// Token: 0x04000F7D RID: 3965
	[NonSerialized]
	public bool Disposed;
}
