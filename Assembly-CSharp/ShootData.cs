using System;
using Comfort.Common;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200049A RID: 1178
public class ShootData
{
	// Token: 0x14000065 RID: 101
	// (add) Token: 0x060027BC RID: 10172 RVA: 0x00311564 File Offset: 0x0030F764
	// (remove) Token: 0x060027BD RID: 10173 RVA: 0x0031159C File Offset: 0x0030F79C
	public event Action OnTriggerPressed;

	// Token: 0x170006C7 RID: 1735
	// (get) Token: 0x060027BE RID: 10174 RVA: 0x0019121B File Offset: 0x0018F41B
	public Vector3 WeaponRootOffset
	{
		get
		{
			return this.WeaponRootOffset_1;
		}
	}

	// Token: 0x170006C8 RID: 1736
	// (get) Token: 0x060027BF RID: 10175 RVA: 0x00191223 File Offset: 0x0018F423
	// (set) Token: 0x060027C0 RID: 10176 RVA: 0x0019122B File Offset: 0x0018F42B
	public float LastTriggerPressd { get; set; }

	// Token: 0x170006C9 RID: 1737
	// (get) Token: 0x060027C1 RID: 10177 RVA: 0x00191234 File Offset: 0x0018F434
	public IFirearmHandsController ShootController
	{
		get
		{
			return this.Owner.WeaponManager.ShootController;
		}
	}

	// Token: 0x170006CA RID: 1738
	// (get) Token: 0x060027C2 RID: 10178 RVA: 0x00191246 File Offset: 0x0018F446
	// (set) Token: 0x060027C3 RID: 10179 RVA: 0x0019124E File Offset: 0x0018F44E
	public bool Shooting { get; set; }

	// Token: 0x170006CB RID: 1739
	// (get) Token: 0x060027C4 RID: 10180 RVA: 0x00191257 File Offset: 0x0018F457
	public BotGlobalAimingSettings BotGlobalAimingSettings_0
	{
		get
		{
			return this.Owner.Settings.FileSettings.Aiming;
		}
	}

	// Token: 0x060027C5 RID: 10181 RVA: 0x003115D4 File Offset: 0x0030F7D4
	public ShootData(BotOwner owner, RecoilData recoilData)
	{
		this.TriggersTimeToRun = GClass856.GreateRandom(LocalBotSettingsProviderClass.Core.TRIGGERS_DOWN_TO_RUN_WHEN_MOVE);
		this.RecoilData = recoilData;
		this.Owner = owner;
		this.Player = this.Owner.GetPlayer;
		this.GameWorld = Singleton<GameWorld>.Instance;
	}

	// Token: 0x060027C6 RID: 10182 RVA: 0x00311634 File Offset: 0x0030F834
	public void Activate()
	{
		if (this.Owner.Settings.FileSettings.Shoot.CAN_STOP_SHOOT_CAUSE_ANIMATOR)
		{
			this.Owner.GetPlayer.MovementContext.OnStateChanged += this.method_1;
		}
		else
		{
			this.CanShootByState = true;
		}
		this.WeaponRootOffset_1 = Vector3.up * 1.4f;
		this.Owner.GetPlayer.MovementContext.OnStateChanged += this.method_1;
		this.Owner.AITaskManager.RegisterDelayedTask(this.Owner, 1f, new Action(this.method_0));
	}

	// Token: 0x060027C7 RID: 10183 RVA: 0x0019126E File Offset: 0x0018F46E
	public void SetCanShootByState(bool state)
	{
		this.CanShootByState = state;
	}

	// Token: 0x060027C8 RID: 10184 RVA: 0x00191277 File Offset: 0x0018F477
	public void method_0()
	{
		this.WeaponRootOffset_1 = this.Owner.WeaponRoot.position - this.Owner.Position;
	}

	// Token: 0x170006CC RID: 1740
	// (get) Token: 0x060027C9 RID: 10185 RVA: 0x0019129F File Offset: 0x0018F49F
	// (set) Token: 0x060027CA RID: 10186 RVA: 0x001912A7 File Offset: 0x0018F4A7
	public bool CanShootByState { get; set; }

	// Token: 0x060027CB RID: 10187 RVA: 0x003116E8 File Offset: 0x0030F8E8
	public void method_1(EPlayerState previousstate, EPlayerState nextstate)
	{
		switch (nextstate)
		{
		case EPlayerState.Sprint:
		case EPlayerState.Jump:
		case EPlayerState.FallDown:
		case EPlayerState.Transition:
		case EPlayerState.BreachDoor:
		case EPlayerState.Loot:
		case EPlayerState.Pickup:
		case EPlayerState.Open:
		case EPlayerState.Close:
		case EPlayerState.Unlock:
		case EPlayerState.DoorInteraction:
		case EPlayerState.Approach:
		case EPlayerState.Prone2Stand:
		case EPlayerState.Transit2Prone:
		case EPlayerState.Plant:
			this.ShootController.SetTriggerPressed(false);
			this.CanShootByState = false;
			return;
		}
		this.CanShootByState = true;
	}

	// Token: 0x060027CC RID: 10188 RVA: 0x001912B0 File Offset: 0x0018F4B0
	public void NullShootsBetween()
	{
		this.TriggersDownBetweenStops = 0f;
	}

	// Token: 0x060027CD RID: 10189 RVA: 0x001912BD File Offset: 0x0018F4BD
	public void ManualUpdate()
	{
		if (this.Shooting)
		{
			this.method_2();
			if (this.NextFingerUpTime < Time.time)
			{
				this.EndShoot();
				return;
			}
			if (!this.Owner.WeaponManager.HaveBullets)
			{
				this.EndShoot();
				return;
			}
		}
	}

	// Token: 0x060027CE RID: 10190 RVA: 0x00311774 File Offset: 0x0030F974
	public bool CheckFriendlyFire(Vector3 from, Vector3 to)
	{
		Player player = this.method_3(from, to);
		return player != null && player.Id != this.Owner.Id && (this.Owner.Memory.GoalEnemy == null || player.Id != this.Owner.Memory.GoalEnemy.Person.Id) && player.Profile.Info.Side == this.Player.Side;
	}

	// Token: 0x060027CF RID: 10191 RVA: 0x00311800 File Offset: 0x0030FA00
	public bool Shoot()
	{
		BotWeaponManager weaponManager = this.Owner.WeaponManager;
		if (this.Owner.Settings.FileSettings.Shoot.USE_BTR_CANSHOOT && !this.Owner.BotBtrData.CanShoot())
		{
			return false;
		}
		if (weaponManager.IsMelee)
		{
			weaponManager.Selector.TryChangeWeapon(false);
			return false;
		}
		if (!weaponManager.IsWeaponReady)
		{
			return false;
		}
		if (this.Owner.WeaponManager.Reload.Reloading)
		{
			return false;
		}
		if (!this.CanShootByState)
		{
			return false;
		}
		BotUnderbarrelLauncherController underbarrelLauncherController = this.Owner.WeaponManager.UnderbarrelLauncherController;
		if (underbarrelLauncherController.IsActive)
		{
			if (underbarrelLauncherController.NeedToReload() && !underbarrelLauncherController.TryReload(null))
			{
				underbarrelLauncherController.TryDisable(null);
				return false;
			}
			if (!underbarrelLauncherController.CheckShootAttemptAndDisableIfNeeded())
			{
				return false;
			}
			this.NextFingerDownCan = Time.time - 0.1f;
		}
		else if (!this.Owner.WeaponManager.HaveBullets)
		{
			this.Owner.WeaponManager.Reload.TryReload();
		}
		if (!this.Shooting && this.NextFingerDownCan < Time.time)
		{
			this.Owner.Memory.DangerData.ShootDone();
			this.Owner.Memory.BotCurrentCoverInfo.ShootsFromCover++;
			this.method_6();
			if (!this.Owner.Memory.IsInCover && !this.Owner.BotLay.IsLay)
			{
				this.TriggersDownBetweenStops += 1f;
			}
			this.Shooting = true;
			this.TimeFingerDown = Time.time;
			this.LastTriggerPressd = Time.time;
			if (this.ShootController != null)
			{
				this.ShootController.IsInLauncherMode();
				this.ShootController.SetTriggerPressed(true);
				this.Owner.AimingManager.CurrentAiming.TriggerPressedDone();
				Action onTriggerPressed = this.OnTriggerPressed;
				if (onTriggerPressed != null)
				{
					onTriggerPressed();
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x060027D0 RID: 10192 RVA: 0x003119F8 File Offset: 0x0030FBF8
	public void ShootDoneWeapon()
	{
		this.Owner.EnemiesController.ShootDone();
		BotPersonalStats botPersonalStats = this.Owner.BotPersonalStats;
		if (botPersonalStats != null)
		{
			BotMemoryClass memory = this.Owner.Memory;
			EnemyInfo person = (memory != null) ? memory.GoalEnemy : null;
			IBotAiming currentAiming = this.Owner.AimingManager.CurrentAiming;
			botPersonalStats.ShootToTarget(person, (currentAiming != null) ? new Vector3?(currentAiming.EndTargetPoint) : null);
		}
		IBotAiming currentAiming2 = this.Owner.AimingManager.CurrentAiming;
		if (currentAiming2 == null)
		{
			return;
		}
		currentAiming2.ShootDone(this.Owner.WeaponManager.CurrentWeapon);
	}

	// Token: 0x060027D1 RID: 10193 RVA: 0x001912FA File Offset: 0x0018F4FA
	public void EndShoot()
	{
		if (this.Shooting)
		{
			this.method_5();
			this.Shooting = false;
			IFirearmHandsController shootController = this.ShootController;
			if (shootController == null)
			{
				return;
			}
			shootController.SetTriggerPressed(false);
		}
	}

	// Token: 0x060027D2 RID: 10194 RVA: 0x00191322 File Offset: 0x0018F522
	public bool IsManySHootsOnAttack()
	{
		return this.TriggersDownBetweenStops > this.TriggersTimeToRun;
	}

	// Token: 0x060027D3 RID: 10195 RVA: 0x00191332 File Offset: 0x0018F532
	public void method_2()
	{
		if (Time.time - this.TimeFingerDown > this.Owner.Settings.FileSettings.Shoot.RECOIL_DELTA_PRESS)
		{
			this.TimeFingerDown = Time.time;
			this.RecoilData.Recoil();
		}
	}

	// Token: 0x060027D4 RID: 10196 RVA: 0x00311A98 File Offset: 0x0030FC98
	[CanBeNull]
	public Player method_3(Vector3 weaponRootPos, Vector3 aimTo)
	{
		Player player = null;
		float shpere_FRIENDY_FIRE_SIZE = this.Owner.Settings.FileSettings.Aiming.SHPERE_FRIENDY_FIRE_SIZE;
		float num = 0.6f;
		LayerMask playerMask = LayerMaskClass.PlayerMask;
		if (shpere_FRIENDY_FIRE_SIZE > 0f)
		{
			num += shpere_FRIENDY_FIRE_SIZE;
		}
		Vector3 v = aimTo - weaponRootPos;
		Vector3 vector = GClass855.NormalizeFastSelf(v);
		weaponRootPos += vector * num;
		RaycastHit raycastHit2;
		if (shpere_FRIENDY_FIRE_SIZE > 0f)
		{
			RaycastHit[] array = new RaycastHit[1];
			if (Physics.SphereCastNonAlloc(new Ray(weaponRootPos, vector), shpere_FRIENDY_FIRE_SIZE, array, v.magnitude, playerMask) > 0)
			{
				foreach (RaycastHit raycastHit in array)
				{
					if (raycastHit.collider != null)
					{
						player = this.method_4(raycastHit.collider);
						if (player != null)
						{
							break;
						}
					}
				}
			}
		}
		else if (Physics.Linecast(weaponRootPos, aimTo, out raycastHit2, playerMask))
		{
			player = this.method_4(raycastHit2.collider);
		}
		return player;
	}

	// Token: 0x060027D5 RID: 10197 RVA: 0x00191372 File Offset: 0x0018F572
	[CanBeNull]
	public Player method_4(Collider collider)
	{
		return this.GameWorld.GetPlayerByCollider(collider);
	}

	// Token: 0x060027D6 RID: 10198 RVA: 0x00311B9C File Offset: 0x0030FD9C
	public void method_5()
	{
		float num = this.Owner.WeaponManager.WeaponAIPreset.HoldTriggerUpTime();
		if (this.Owner.IsRole(WildSpawnType.marksman))
		{
			num = Mathf.Clamp((this.Owner.AimingManager.CurrentAiming.RealTargetPoint - this.Owner.Transform.position).magnitude / this.Owner.Settings.FileSettings.Shoot.MARKSMAN_DIST_SEK_COEF, this.Owner.Settings.FileSettings.Shoot.WAIT_NEXT_SINGLE_SHOT_LONG_MIN, this.Owner.Settings.FileSettings.Shoot.WAIT_NEXT_SINGLE_SHOT_LONG_MAX);
		}
		if (this.Owner.Settings.FileSettings.Shoot.USE_SINGLE_SHOT_SERIES && Time.time > this.NextLongWaitBegin)
		{
			if (this.NextLongWaitBegin > 0f)
			{
				num += this.Owner.Settings.FileSettings.Shoot.NEXT_SINGLE_SHOT_PAUSE;
			}
			this.NextLongWaitBegin = Time.time + this.Owner.Settings.FileSettings.Shoot.NEXT_SINGLE_SHOT_PAUSE + GClass856.Random(this.Owner.Settings.FileSettings.Shoot.SINGLE_SHOT_SERIES_TIME_MIN, this.Owner.Settings.FileSettings.Shoot.SINGLE_SHOT_SERIES_TIME_MAX);
		}
		float num2 = num * UnityEngine.Random.Range(0.5f, 1.5f);
		this.NextFingerDownCan = Time.time + num2;
	}

	// Token: 0x060027D7 RID: 10199 RVA: 0x00191380 File Offset: 0x0018F580
	public void Dispose()
	{
		this.Owner.GetPlayer.MovementContext.OnStateChanged -= this.method_1;
	}

	// Token: 0x060027D8 RID: 10200 RVA: 0x00311D34 File Offset: 0x0030FF34
	public void method_6()
	{
		float num = this.Owner.WeaponManager.WeaponAIPreset.TriggerDownTime();
		this.NextFingerUpTime = Time.time + num;
	}

	// Token: 0x060027D9 RID: 10201 RVA: 0x001913A3 File Offset: 0x0018F5A3
	public void BlockFor(float period)
	{
		this.NextFingerDownCan = Mathf.Max(this.NextFingerDownCan, Time.time + period);
		this.NextFingerUpTime = Time.time;
	}

	// Token: 0x04001B86 RID: 7046
	[NonSerialized]
	public BotOwner Owner;

	// Token: 0x04001B87 RID: 7047
	[NonSerialized]
	public Player Player;

	// Token: 0x04001B88 RID: 7048
	[NonSerialized]
	public float NextFingerUpTime;

	// Token: 0x04001B89 RID: 7049
	[NonSerialized]
	public float TimeFingerDown;

	// Token: 0x04001B8A RID: 7050
	[NonSerialized]
	public float TriggersTimeToRun;

	// Token: 0x04001B8B RID: 7051
	[NonSerialized]
	public float TriggersDownBetweenStops;

	// Token: 0x04001B8C RID: 7052
	[NonSerialized]
	public float NextFingerDownCan;

	// Token: 0x04001B8D RID: 7053
	[NonSerialized]
	public RecoilData RecoilData;

	// Token: 0x04001B8E RID: 7054
	[NonSerialized]
	public GameWorld GameWorld;

	// Token: 0x04001B90 RID: 7056
	[NonSerialized]
	public Vector3 WeaponRootOffset_1;

	// Token: 0x04001B91 RID: 7057
	[NonSerialized]
	public float NextLongWaitBegin = -1f;
}
