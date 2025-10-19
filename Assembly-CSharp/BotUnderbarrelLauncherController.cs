using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020002C5 RID: 709
public class BotUnderbarrelLauncherController : GClass429
{
	// Token: 0x17000472 RID: 1138
	// (get) Token: 0x06001403 RID: 5123 RVA: 0x001832E8 File Offset: 0x001814E8
	public bool IsActive
	{
		get
		{
			return this.BotOwner_0.WeaponManager.CurrentWeapon.IsUnderBarrelDeviceActive;
		}
	}

	// Token: 0x06001404 RID: 5124 RVA: 0x001832FF File Offset: 0x001814FF
	public BotUnderbarrelLauncherController(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001405 RID: 5125 RVA: 0x002BB090 File Offset: 0x002B9290
	public void Activate()
	{
		this.TimeToCheckSwitchToGrenadeLauncher = Time.time + BotUnderbarrelLauncherController.smethod_3(this.BotOwner_0);
		this.NearTargetDistanceTresholdSqr = this.BotOwner_0.Settings.FileSettings.Shoot.DISTANCE_TO_TARGET_NEAR_ENEMY_TRESHOLD * this.BotOwner_0.Settings.FileSettings.Shoot.DISTANCE_TO_TARGET_NEAR_ENEMY_TRESHOLD;
		this.DeviationSqr = this.NearTargetDistanceTresholdSqr - Mathf.Pow(this.BotOwner_0.Settings.FileSettings.Shoot.DISTANCE_TO_TARGET_NEAR_ENEMY_TRESHOLD - this.BotOwner_0.Settings.FileSettings.Shoot.DISTANCE_TO_TARGET_NEAR_ENEMY_DEVIATION, 2f);
		this.method_1();
		this.BotOwner_0.Memory.OnGoalEnemyChanged += this.method_2;
	}

	// Token: 0x06001406 RID: 5126 RVA: 0x00183330 File Offset: 0x00181530
	public void ManualUpdate()
	{
	}

	// Token: 0x06001407 RID: 5127 RVA: 0x002BB160 File Offset: 0x002B9360
	public void TryEnableReloadDisable(Action finishCallback = null)
	{
		BotUnderbarrelLauncherController.Class202 @class = new BotUnderbarrelLauncherController.Class202();
		@class.botUnderbarrelLauncherController_0 = this;
		@class.finishCallback = finishCallback;
		this.LastSwitchReason = BotUnderbarrelLauncherController.ESwitchReason.PeaceReload;
		this.TryEnable(new Action(@class.method_0));
	}

	// Token: 0x06001408 RID: 5128 RVA: 0x002BB19C File Offset: 0x002B939C
	public bool CanUseInsteadOfReload()
	{
		if (this.IsActive)
		{
			return false;
		}
		if (this.CanUseInsteadOfReloadLastFrame == Time.frameCount)
		{
			return this.CanUseInsteadOfReloadLastFrameResult;
		}
		this.CanUseInsteadOfReloadLastFrame = Time.frameCount;
		LauncherItemClass launcherItemClass;
		if (!this.TryGetUnderbarrelWeapon(out launcherItemClass))
		{
			this.CanUseInsteadOfReloadLastFrameResult = false;
			return this.CanUseInsteadOfReloadLastFrameResult;
		}
		if (!BotUnderbarrelLauncherController.HasAmmoInChamber(launcherItemClass))
		{
			this.CanUseInsteadOfReloadLastFrameResult = false;
			return this.CanUseInsteadOfReloadLastFrameResult;
		}
		float distanceToEnemy = BotUnderbarrelLauncherController.smethod_2(this.BotOwner_0, launcherItemClass);
		if (!BotUnderbarrelLauncherController.smethod_1(this.BotOwner_0, distanceToEnemy))
		{
			this.CanUseInsteadOfReloadLastFrameResult = false;
			return this.CanUseInsteadOfReloadLastFrameResult;
		}
		if (!this.BotOwner_0.Memory.GoalEnemy.IsVisible)
		{
			this.CanUseInsteadOfReloadLastFrameResult = false;
			return this.CanUseInsteadOfReloadLastFrameResult;
		}
		this.LastSwitchReason = BotUnderbarrelLauncherController.ESwitchReason.UseInsteadOfReload;
		this.CanUseInsteadOfReloadLastFrameResult = true;
		return this.CanUseInsteadOfReloadLastFrameResult;
	}

	// Token: 0x06001409 RID: 5129 RVA: 0x002BB264 File Offset: 0x002B9464
	public bool CheckShootAttemptAndDisableIfNeeded()
	{
		if (Time.time - this.LastShootAttemptCheckTime < 0.25f)
		{
			return false;
		}
		this.LastShootAttemptCheckTime = Time.time;
		if (this.SuccessShootAttemptsAfterSwitch == 0 && !this.ToggleOperationFinished)
		{
			return false;
		}
		switch (this.CheckShootAttemptGdRules())
		{
		case BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.Unsuccessful:
			if (Time.time - this.LastEnableHandsTime >= 3f)
			{
				this.TryDisable(null);
			}
			return false;
		case BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.Successful:
			this.SuccessShootAttemptsAfterSwitch++;
			return true;
		case BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.UnsuccessfulWithDisable:
			this.TryDisable(null);
			return false;
		default:
			return false;
		}
	}

	// Token: 0x0600140A RID: 5130 RVA: 0x002BB2F4 File Offset: 0x002B94F4
	public BotUnderbarrelLauncherController.ELauncherShootAttemptStatus CheckShootAttemptGdRules()
	{
		LauncherItemClass launcherItemClass;
		if (!this.TryGetUnderbarrelWeapon(out launcherItemClass))
		{
			return BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.UnsuccessfulWithDisable;
		}
		if ((long)this.SuccessShootAttemptsAfterSwitch >= (long)((ulong)this.BotOwner_0.Settings.FileSettings.Shoot.MAX_SUCCESS_GRENADE_LAUNCHER_SHOOT_ATTEMPTS))
		{
			return BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.UnsuccessfulWithDisable;
		}
		if (this.SuccessShootAttemptsAfterSwitch == 0 && !GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Shoot.SHOOT_PROBABILITY_GRENADE_LAUNCHER))
		{
			return BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.Unsuccessful;
		}
		if (!BotUnderbarrelLauncherController.HasAmmoInChamber(launcherItemClass))
		{
			if (this.AmmoQuery(launcherItemClass).Count > 0)
			{
				return BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.Unsuccessful;
			}
			return BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.UnsuccessfulWithDisable;
		}
		else
		{
			float distanceToEnemy = BotUnderbarrelLauncherController.smethod_2(this.BotOwner_0, launcherItemClass);
			if (!BotUnderbarrelLauncherController.smethod_1(this.BotOwner_0, distanceToEnemy))
			{
				return BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.Unsuccessful;
			}
			if (this.BotOwner_0.Memory.GoalEnemy.IsVisible)
			{
				BotUnderbarrelLauncherController.ESwitchReason lastSwitchReason = this.LastSwitchReason;
				if (lastSwitchReason != BotUnderbarrelLauncherController.ESwitchReason.UseInsteadOfReload)
				{
					if (lastSwitchReason != BotUnderbarrelLauncherController.ESwitchReason.PeaceReload)
					{
						if (this.method_0())
						{
							return BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.Successful;
						}
						return BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.Unsuccessful;
					}
				}
				return BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.Successful;
			}
			if (Time.time - this.BotOwner_0.Memory.GoalEnemy.PersonalLastSeenTime > this.BotOwner_0.Settings.FileSettings.Shoot.MAX_TIME_SEEN_TO_SWITCH_TO_GRENADE_LAUNCHER)
			{
				return BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.Unsuccessful;
			}
			float lastBodyHitDistance = this.BotOwner_0.Memory.GoalEnemy.GetLastBodyHitDistance();
			if (lastBodyHitDistance > 0f && lastBodyHitDistance < 1f)
			{
				return BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.Unsuccessful;
			}
			return BotUnderbarrelLauncherController.ELauncherShootAttemptStatus.Successful;
		}
	}

	// Token: 0x0600140B RID: 5131 RVA: 0x002BB430 File Offset: 0x002B9630
	public bool TryEnable(Action operationFinishedCallback = null)
	{
		BotUnderbarrelLauncherController.Class203 @class = new BotUnderbarrelLauncherController.Class203();
		@class.botUnderbarrelLauncherController_0 = this;
		@class.operationFinishedCallback = operationFinishedCallback;
		LauncherItemClass launcherItemClass;
		if (!this.TryGetUnderbarrelWeapon(out launcherItemClass) || !this.ToggleOperationFinished)
		{
			return false;
		}
		if (Time.time - this.LastEnableTime < this.BotOwner_0.Settings.FileSettings.Shoot.SWITCH_TO_UNDERBARREL_WEAPON_COOLDOWN)
		{
			return false;
		}
		this.ToggleOperationFinished = false;
		bool flag = !this.BotOwner_0.WeaponManager.ShootController.IsInLauncherMode() & this.BotOwner_0.WeaponManager.ShootController.ToggleLauncher(new Action(@class.method_0));
		if (flag)
		{
			this.LastEnableTime = Time.time;
			this.SuccessShootAttemptsAfterSwitch = 0;
			return flag;
		}
		this.ToggleOperationFinished = true;
		return flag;
	}

	// Token: 0x0600140C RID: 5132 RVA: 0x002BB4F4 File Offset: 0x002B96F4
	public bool TryDisable(Action operationFinishedCallback = null)
	{
		BotUnderbarrelLauncherController.Class204 @class = new BotUnderbarrelLauncherController.Class204();
		@class.botUnderbarrelLauncherController_0 = this;
		@class.operationFinishedCallback = operationFinishedCallback;
		if (!this.ToggleOperationFinished)
		{
			return false;
		}
		this.ToggleOperationFinished = false;
		bool flag = this.BotOwner_0.WeaponManager.ShootController.IsInLauncherMode();
		bool flag2 = false;
		if (flag)
		{
			flag2 = this.BotOwner_0.WeaponManager.ShootController.ToggleLauncher(new Action(@class.method_0));
		}
		bool flag3 = flag && flag2;
		if (!flag3)
		{
			this.ToggleOperationFinished = true;
		}
		return flag3;
	}

	// Token: 0x0600140D RID: 5133 RVA: 0x002BB570 File Offset: 0x002B9770
	public bool TryReload(Callback reloadFinishedCallback = null)
	{
		LauncherItemClass launcher;
		if (!this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.TryGetUnderbarrelWeapon(out launcher))
		{
			return false;
		}
		IList<AmmoItemClass> list = this.AmmoQuery(launcher);
		if (list.Count != 0 && this.BotOwner_0.WeaponManager.ShootController.CanStartReload())
		{
			this.BotOwner_0.WeaponManager.ShootController.ReloadGrenadeLauncher(new AmmoPackReloadingClass(list), reloadFinishedCallback);
			return true;
		}
		this.BotOwner_0.WeaponManager.ShootController.ReloadMagNotFound();
		return false;
	}

	// Token: 0x0600140E RID: 5134 RVA: 0x002BB5F4 File Offset: 0x002B97F4
	public bool TryGetUnderbarrelWeapon(out LauncherItemClass underbarrelWeapon)
	{
		underbarrelWeapon = this.BotOwner_0.WeaponManager.CurrentWeapon.GetUnderbarrelWeapon();
		LauncherItemClass launcherItemClass = underbarrelWeapon;
		return launcherItemClass != null && launcherItemClass.IsUnderbarrelWeapon;
	}

	// Token: 0x0600140F RID: 5135 RVA: 0x002BB628 File Offset: 0x002B9828
	public IList<AmmoItemClass> AmmoQuery(LauncherItemClass launcher)
	{
		BotUnderbarrelLauncherController.Class205 @class = new BotUnderbarrelLauncherController.Class205();
		@class.launcher = launcher;
		this.FoundAmmosBuffer.Clear();
		this.BotOwner_0.GetPlayer.InventoryController.GetAcceptableItemsNonAlloc<AmmoItemClass>(BotUnderbarrelLauncherController.AvailableEquipmentSlots, this.FoundAmmosBuffer, new Predicate<AmmoItemClass>(@class.method_0), null);
		return this.FoundAmmosBuffer;
	}

	// Token: 0x06001410 RID: 5136 RVA: 0x002BB680 File Offset: 0x002B9880
	public bool NeedToReload()
	{
		LauncherItemClass launcherItemClass;
		return this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.TryGetUnderbarrelWeapon(out launcherItemClass) && !BotUnderbarrelLauncherController.HasAmmoInChamber(launcherItemClass) && this.AmmoQuery(launcherItemClass).Count > 0;
	}

	// Token: 0x06001411 RID: 5137 RVA: 0x00183332 File Offset: 0x00181532
	public static bool HasAmmoInChamber(LauncherItemClass underbarrelWeapon)
	{
		return underbarrelWeapon.ChamberAmmoCount != 0;
	}

	// Token: 0x06001412 RID: 5138 RVA: 0x002BB6C0 File Offset: 0x002B98C0
	public bool CanSwitchInFight(BotOwner owner)
	{
		if (this.IsActive || this.TimeToCheckSwitchToGrenadeLauncher >= Time.time)
		{
			return false;
		}
		this.TimeToCheckSwitchToGrenadeLauncher = Time.time + BotUnderbarrelLauncherController.smethod_3(owner);
		LauncherItemClass launcherItemClass;
		if (!this.TryGetUnderbarrelWeapon(out launcherItemClass))
		{
			return false;
		}
		if (!BotUnderbarrelLauncherController.HasAmmoInChamber(launcherItemClass) && this.AmmoQuery(launcherItemClass).Count == 0)
		{
			return false;
		}
		float distanceToEnemy = BotUnderbarrelLauncherController.smethod_2(owner, launcherItemClass);
		if (!BotUnderbarrelLauncherController.smethod_1(this.BotOwner_0, distanceToEnemy))
		{
			return false;
		}
		if (owner.Memory.GoalEnemy.IsVisible)
		{
			return this.method_0();
		}
		if (Time.time - owner.Memory.GoalEnemy.PersonalLastSeenTime > owner.Settings.FileSettings.Shoot.MAX_TIME_SEEN_TO_SWITCH_TO_GRENADE_LAUNCHER)
		{
			return false;
		}
		this.method_1();
		this.LastSwitchReason = BotUnderbarrelLauncherController.ESwitchReason.ForceSwitchInFight;
		return true;
	}

	// Token: 0x06001413 RID: 5139 RVA: 0x002BB794 File Offset: 0x002B9994
	public bool method_0()
	{
		BotUnderbarrelLauncherController.Class206 @class = new BotUnderbarrelLauncherController.Class206();
		@class.botUnderbarrelLauncherController_0 = this;
		@class.goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		Vector3 currPosition = @class.goalEnemy.CurrPosition;
		this.NearGoalEnemyVoxelsIdsSet.Clear();
		foreach (ushort item in @class.goalEnemy.Owner.VoxelesPersonalData.GetVoxelesExtended(currPosition, 1, false).Select(new Func<NavGraphVoxelSimple, ushort>(BotUnderbarrelLauncherController.Class201.class201_0.method_0)))
		{
			this.NearGoalEnemyVoxelsIdsSet.Add(item);
		}
		IEnumerable<KeyValuePair<IPlayer, EnemyInfo>> enemyInfos = this.BotOwner_0.EnemiesController.EnemyInfos;
		Func<KeyValuePair<IPlayer, EnemyInfo>, bool> predicate;
		if ((predicate = @class.func_0) == null)
		{
			predicate = (@class.func_0 = new Func<KeyValuePair<IPlayer, EnemyInfo>, bool>(@class.method_0));
		}
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in enemyInfos.Where(predicate))
		{
			int id = keyValuePair.Key.Id;
			EHysteresisState ehysteresisState = GClass855.Hysteresis(currPosition.SqrDistance(keyValuePair.Value.CurrPosition), this.NearTargetDistanceTresholdSqr, this.DeviationSqr);
			BotUnderbarrelLauncherController.Struct11 @struct;
			bool flag;
			if (this.GoalToOtherEnemiesHysteresisMap.TryGetValue(id, out @struct))
			{
				flag = BotUnderbarrelLauncherController.smethod_0(@struct.LastHysteresisState, @struct.LastEvaluation, ehysteresisState);
				@struct.LastHysteresisState = ehysteresisState;
				@struct.LastEvaluation = flag;
			}
			else
			{
				flag = BotUnderbarrelLauncherController.smethod_0(EHysteresisState.LessThanTreshold, false, ehysteresisState);
				this.GoalToOtherEnemiesHysteresisMap.Add(id, new BotUnderbarrelLauncherController.Struct11(ehysteresisState, flag));
			}
			if (flag)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001414 RID: 5140 RVA: 0x0018333D File Offset: 0x0018153D
	public void method_1()
	{
		this.LastEnableTime = Time.time - this.BotOwner_0.Settings.FileSettings.Shoot.SWITCH_TO_UNDERBARREL_WEAPON_COOLDOWN - 1f;
	}

	// Token: 0x06001415 RID: 5141 RVA: 0x0018336B File Offset: 0x0018156B
	public void method_2(BotOwner obj)
	{
		this.GoalToOtherEnemiesHysteresisMap.Clear();
	}

	// Token: 0x06001416 RID: 5142 RVA: 0x00183378 File Offset: 0x00181578
	public static bool smethod_0(EHysteresisState lastState, bool lastEvaluation, EHysteresisState currentState)
	{
		if (lastState < currentState)
		{
			if (currentState == EHysteresisState.AboveTreshold)
			{
				return false;
			}
			if (currentState - EHysteresisState.BetweenThresholds <= 1)
			{
				return true;
			}
		}
		else if (lastState > currentState)
		{
			if (currentState <= EHysteresisState.BetweenThresholds)
			{
				return false;
			}
			if (currentState == EHysteresisState.LessThanTreshold)
			{
				return true;
			}
		}
		return lastEvaluation;
	}

	// Token: 0x06001417 RID: 5143 RVA: 0x0018339E File Offset: 0x0018159E
	public static bool smethod_1(BotOwner owner, float distanceToEnemy)
	{
		return owner.Memory.HaveEnemy && owner.Memory.GoalEnemy.Distance >= distanceToEnemy;
	}

	// Token: 0x06001418 RID: 5144 RVA: 0x002BB968 File Offset: 0x002B9B68
	public static float smethod_2(BotOwner owner, LauncherItemClass launcher)
	{
		float low_DIST_K_FOR_GRENADE_LAUNCHER = owner.Settings.FileSettings.Shoot.LOW_DIST_K_FOR_GRENADE_LAUNCHER;
		owner.GetPlayer.Id.ToString();
		Slot[] chambers = launcher.Chambers;
		for (int i = 0; i < chambers.Length; i++)
		{
			AmmoItemClass ammoItemClass = chambers[i].ContainedItem as AmmoItemClass;
			if (ammoItemClass != null)
			{
				AmmoTemplate ammoTemplate = ammoItemClass.AmmoTemplate;
				return low_DIST_K_FOR_GRENADE_LAUNCHER * ammoTemplate.InitialSpeed * ammoTemplate.FuzeArmTimeSec;
			}
		}
		return owner.Settings.FileSettings.Shoot.DEFAULT_LOW_DIST_TO_USE_GRENADE_LAUNCHER;
	}

	// Token: 0x06001419 RID: 5145 RVA: 0x001833C5 File Offset: 0x001815C5
	public static float smethod_3(BotOwner owner)
	{
		return GClass856.Random(owner.Settings.FileSettings.Shoot.MIN_TIME_TO_CHECK_FORCE_SWITCH_TO_GRENADE_LAUNCHER, owner.Settings.FileSettings.Shoot.MAX_TIME_TO_CHECK_FORCE_SWITCH_TO_GRENADE_LAUNCHER);
	}

	// Token: 0x04000F57 RID: 3927
	[NonSerialized]
	public static EquipmentSlot[] AvailableEquipmentSlots = new EquipmentSlot[]
	{
		EquipmentSlot.Pockets,
		EquipmentSlot.TacticalVest,
		EquipmentSlot.Backpack,
		EquipmentSlot.SecuredContainer
	};

	// Token: 0x04000F58 RID: 3928
	[NonSerialized]
	public IList<AmmoItemClass> FoundAmmosBuffer = new List<AmmoItemClass>();

	// Token: 0x04000F59 RID: 3929
	[NonSerialized]
	public Dictionary<int, BotUnderbarrelLauncherController.Struct11> GoalToOtherEnemiesHysteresisMap = new Dictionary<int, BotUnderbarrelLauncherController.Struct11>();

	// Token: 0x04000F5A RID: 3930
	[NonSerialized]
	public HashSet<ushort> NearGoalEnemyVoxelsIdsSet = new HashSet<ushort>();

	// Token: 0x04000F5B RID: 3931
	[NonSerialized]
	public float LastEnableTime;

	// Token: 0x04000F5C RID: 3932
	[NonSerialized]
	public int SuccessShootAttemptsAfterSwitch;

	// Token: 0x04000F5D RID: 3933
	[NonSerialized]
	public float NearTargetDistanceTresholdSqr;

	// Token: 0x04000F5E RID: 3934
	[NonSerialized]
	public float DeviationSqr;

	// Token: 0x04000F5F RID: 3935
	[NonSerialized]
	public float TimeToCheckSwitchToGrenadeLauncher;

	// Token: 0x04000F60 RID: 3936
	[NonSerialized]
	public BotUnderbarrelLauncherController.ESwitchReason LastSwitchReason;

	// Token: 0x04000F61 RID: 3937
	[NonSerialized]
	public bool ToggleOperationFinished = true;

	// Token: 0x04000F62 RID: 3938
	[NonSerialized]
	public float LastEnableHandsTime;

	// Token: 0x04000F63 RID: 3939
	[NonSerialized]
	public float LastShootAttemptCheckTime;

	// Token: 0x04000F64 RID: 3940
	[NonSerialized]
	public int CanUseInsteadOfReloadLastFrame;

	// Token: 0x04000F65 RID: 3941
	[NonSerialized]
	public bool CanUseInsteadOfReloadLastFrameResult;

	// Token: 0x04000F66 RID: 3942
	[NonSerialized]
	public const int TIME_FOR_UNSUCCESSFUL_ATTEMPTS = 3;

	// Token: 0x04000F67 RID: 3943
	[NonSerialized]
	public const float SHOOT_ATTEMT_CHECK_COOLDOWN = 0.25f;

	// Token: 0x02002283 RID: 8835
	public enum ELauncherShootAttemptStatus
	{
		// Token: 0x0400D0F4 RID: 53492
		Unsuccessful,
		// Token: 0x0400D0F5 RID: 53493
		Successful,
		// Token: 0x0400D0F6 RID: 53494
		UnsuccessfulWithDisable
	}

	// Token: 0x02002284 RID: 8836
	public enum ESwitchReason
	{
		// Token: 0x0400D0F8 RID: 53496
		UseInsteadOfReload,
		// Token: 0x0400D0F9 RID: 53497
		ForceSwitchInFight,
		// Token: 0x0400D0FA RID: 53498
		PeaceReload
	}

	// Token: 0x02002285 RID: 8837
	public struct Struct11
	{
		// Token: 0x06010E70 RID: 69232 RVA: 0x0022FE71 File Offset: 0x0022E071
		public Struct11(EHysteresisState lastHysteresisState, bool lastEvaluation)
		{
			this.LastHysteresisState = lastHysteresisState;
			this.LastEvaluation = lastEvaluation;
		}

		// Token: 0x0400D0FB RID: 53499
		public EHysteresisState LastHysteresisState;

		// Token: 0x0400D0FC RID: 53500
		public bool LastEvaluation;
	}

	// Token: 0x02002286 RID: 8838
	[CompilerGenerated]
	[Serializable]
	public class Class201
	{
		// Token: 0x06010E73 RID: 69235 RVA: 0x0022FE95 File Offset: 0x0022E095
		public ushort method_0(NavGraphVoxelSimple voxel)
		{
			return voxel.Id;
		}

		// Token: 0x0400D0FD RID: 53501
		public static readonly BotUnderbarrelLauncherController.Class201 class201_0 = new BotUnderbarrelLauncherController.Class201();

		// Token: 0x0400D0FE RID: 53502
		public static Func<NavGraphVoxelSimple, ushort> func_0;
	}

	// Token: 0x02002287 RID: 8839
	[CompilerGenerated]
	public class Class202
	{
		// Token: 0x06010E75 RID: 69237 RVA: 0x00645648 File Offset: 0x00643848
		public void method_0()
		{
			BotUnderbarrelLauncherController botUnderbarrelLauncherController = this.botUnderbarrelLauncherController_0;
			Callback reloadFinishedCallback;
			if ((reloadFinishedCallback = this.callback_0) == null)
			{
				reloadFinishedCallback = (this.callback_0 = new Callback(this.method_1));
			}
			botUnderbarrelLauncherController.TryReload(reloadFinishedCallback);
		}

		// Token: 0x06010E76 RID: 69238 RVA: 0x0022FEA5 File Offset: 0x0022E0A5
		public void method_1(IResult _)
		{
			this.botUnderbarrelLauncherController_0.TryDisable(this.finishCallback);
		}

		// Token: 0x0400D0FF RID: 53503
		public BotUnderbarrelLauncherController botUnderbarrelLauncherController_0;

		// Token: 0x0400D100 RID: 53504
		public Action finishCallback;

		// Token: 0x0400D101 RID: 53505
		public Callback callback_0;
	}

	// Token: 0x02002288 RID: 8840
	[CompilerGenerated]
	public class Class203
	{
		// Token: 0x06010E78 RID: 69240 RVA: 0x00645680 File Offset: 0x00643880
		public void method_0()
		{
			this.botUnderbarrelLauncherController_0.LastEnableHandsTime = Time.time;
			this.botUnderbarrelLauncherController_0.ToggleOperationFinished = true;
			this.botUnderbarrelLauncherController_0.BotOwner_0.AimingManager.SetAimingType(EAimingType.UnderbarrelLauncher);
			Action action = this.operationFinishedCallback;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400D102 RID: 53506
		public BotUnderbarrelLauncherController botUnderbarrelLauncherController_0;

		// Token: 0x0400D103 RID: 53507
		public Action operationFinishedCallback;
	}

	// Token: 0x02002289 RID: 8841
	[CompilerGenerated]
	public class Class204
	{
		// Token: 0x06010E7A RID: 69242 RVA: 0x0022FEC9 File Offset: 0x0022E0C9
		public void method_0()
		{
			this.botUnderbarrelLauncherController_0.ToggleOperationFinished = true;
			this.botUnderbarrelLauncherController_0.BotOwner_0.AimingManager.SetAimingType(EAimingType.CommonAiming);
			Action action = this.operationFinishedCallback;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400D104 RID: 53508
		public BotUnderbarrelLauncherController botUnderbarrelLauncherController_0;

		// Token: 0x0400D105 RID: 53509
		public Action operationFinishedCallback;
	}

	// Token: 0x0200228A RID: 8842
	[CompilerGenerated]
	public class Class205
	{
		// Token: 0x06010E7C RID: 69244 RVA: 0x006456D0 File Offset: 0x006438D0
		public bool method_0(AmmoItemClass ammo)
		{
			return this.launcher.Chamber.CanAccept(ammo) && ammo.CheckAction(null).Succeeded;
		}

		// Token: 0x0400D106 RID: 53510
		public LauncherItemClass launcher;
	}

	// Token: 0x0200228B RID: 8843
	[CompilerGenerated]
	public class Class206
	{
		// Token: 0x06010E7E RID: 69246 RVA: 0x00645704 File Offset: 0x00643904
		public bool method_0(KeyValuePair<IPlayer, EnemyInfo> enemyInfo)
		{
			return this.botUnderbarrelLauncherController_0.NearGoalEnemyVoxelsIdsSet.Contains(this.botUnderbarrelLauncherController_0.BotOwner_0.CoverSearchInfo.GetVoxelSafe(enemyInfo.Key.Position).Id) && enemyInfo.Key.Id != this.goalEnemy.Person.Id;
		}

		// Token: 0x0400D107 RID: 53511
		public BotUnderbarrelLauncherController botUnderbarrelLauncherController_0;

		// Token: 0x0400D108 RID: 53512
		public EnemyInfo goalEnemy;

		// Token: 0x0400D109 RID: 53513
		public Func<KeyValuePair<IPlayer, EnemyInfo>, bool> func_0;
	}
}
