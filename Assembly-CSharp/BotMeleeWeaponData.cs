using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020002BE RID: 702
public class BotMeleeWeaponData : GClass429
{
	// Token: 0x1700045C RID: 1116
	// (get) Token: 0x06001389 RID: 5001 RVA: 0x00182E0D File Offset: 0x0018100D
	// (set) Token: 0x0600138A RID: 5002 RVA: 0x00182E15 File Offset: 0x00181015
	public bool MeleeWeaponEquipped { get; set; }

	// Token: 0x1700045D RID: 1117
	// (get) Token: 0x0600138B RID: 5003 RVA: 0x00182E1E File Offset: 0x0018101E
	// (set) Token: 0x0600138C RID: 5004 RVA: 0x00182E26 File Offset: 0x00181026
	public bool HaveMelee { get; set; }

	// Token: 0x1700045E RID: 1118
	// (get) Token: 0x0600138D RID: 5005 RVA: 0x00182E2F File Offset: 0x0018102F
	public bool Boolean_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.USE_MELEE_COMBOS;
		}
	}

	// Token: 0x1700045F RID: 1119
	// (get) Token: 0x0600138E RID: 5006 RVA: 0x00182E4B File Offset: 0x0018104B
	// (set) Token: 0x0600138F RID: 5007 RVA: 0x00182E53 File Offset: 0x00181053
	public IKnifeController KnifeController { get; set; }

	// Token: 0x14000034 RID: 52
	// (add) Token: 0x06001390 RID: 5008 RVA: 0x002B8310 File Offset: 0x002B6510
	// (remove) Token: 0x06001391 RID: 5009 RVA: 0x002B8348 File Offset: 0x002B6548
	public event Action<BotOwner, Player> OnEnemyHitted;

	// Token: 0x14000035 RID: 53
	// (add) Token: 0x06001392 RID: 5010 RVA: 0x002B8380 File Offset: 0x002B6580
	// (remove) Token: 0x06001393 RID: 5011 RVA: 0x002B83B8 File Offset: 0x002B65B8
	public event Action<BotOwner> OnTryHit;

	// Token: 0x17000460 RID: 1120
	// (get) Token: 0x06001394 RID: 5012 RVA: 0x00182E5C File Offset: 0x0018105C
	public float Single_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.DIST_TO_HIT_MELEE;
		}
	}

	// Token: 0x17000461 RID: 1121
	// (get) Token: 0x06001395 RID: 5013 RVA: 0x00182E78 File Offset: 0x00181078
	public float Single_1
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.DIST_TO_STOP_SPRINT_MELEE;
		}
	}

	// Token: 0x17000462 RID: 1122
	// (get) Token: 0x06001396 RID: 5014 RVA: 0x00182E94 File Offset: 0x00181094
	public float Single_2
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.TRY_HIT_PERIOD_MELEE;
		}
	}

	// Token: 0x17000463 RID: 1123
	// (get) Token: 0x06001397 RID: 5015 RVA: 0x00182EB0 File Offset: 0x001810B0
	public bool meleeOptimize
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Move.MELEE_ATTACK_OPTIMIZE;
		}
	}

	// Token: 0x17000464 RID: 1124
	// (get) Token: 0x06001398 RID: 5016 RVA: 0x00182ECC File Offset: 0x001810CC
	// (set) Token: 0x06001399 RID: 5017 RVA: 0x00182ED4 File Offset: 0x001810D4
	public float LastTimeEnemyHit { get; set; } = -100000f;

	// Token: 0x17000465 RID: 1125
	// (get) Token: 0x0600139A RID: 5018 RVA: 0x00182EDD File Offset: 0x001810DD
	// (set) Token: 0x0600139B RID: 5019 RVA: 0x00182EE5 File Offset: 0x001810E5
	public bool ShallEndRun { get; set; }

	// Token: 0x0600139C RID: 5020 RVA: 0x002B83F0 File Offset: 0x002B65F0
	public BotMeleeWeaponData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600139D RID: 5021 RVA: 0x002B847C File Offset: 0x002B667C
	public void Activate()
	{
		this.HaveMelee = this.BotOwner_0.GetPlayer.method_130(EquipmentSlot.Scabbard);
		this.UseZigZag = this.BotOwner_0.Settings.FileSettings.Move.MELEE_ATTACK_ZIG_ZAG;
		if (this.meleeOptimize)
		{
			this.FarRecalc = 2f;
			this.MidRecalc = 1f;
			this.CloseRecalc = 0.7f;
			this.MidRecalcZZ = 0.8f;
			this.CloseRecalcZZ = 0.7f;
		}
	}

	// Token: 0x0600139E RID: 5022 RVA: 0x00182EEE File Offset: 0x001810EE
	public void method_0(float delay)
	{
		this.NextTryHitTime = Time.time + delay;
	}

	// Token: 0x0600139F RID: 5023 RVA: 0x002B8500 File Offset: 0x002B6700
	public bool RunToEnemyUpdate()
	{
		this.ShallEndRun = false;
		if (!this.BotOwner_0.WeaponManager.IsMelee)
		{
			if (!this.BotOwner_0.WeaponManager.Selector.CanChangeToMeleeWeapons)
			{
				this.ShallEndRun = true;
				return false;
			}
			this.BotOwner_0.WeaponManager.Selector.ChangeToMelee();
		}
		if (this.BotOwner_0.BotLay.IsLay)
		{
			this.BotOwner_0.BotLay.GetUp(false);
		}
		this.BotOwner_0.SetPose(1f);
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool flag;
		if (flag = (goalEnemy.Distance < this.Single_0))
		{
			this.BotOwner_0.Steering.LookToPoint(goalEnemy.GetBodyPartPosition());
			if (goalEnemy.Person.AIData.Player.MovementContext.IsInPronePose)
			{
				this.BotOwner_0.SetPose(0f);
			}
		}
		else
		{
			this.BotOwner_0.SetPose(1f);
			this.BotOwner_0.Steering.LookToMovingDirection();
		}
		this.BotOwner_0.Sprint(this.Running && goalEnemy.Distance > this.Single_1, true);
		if (this.NextTryHitTime < Time.time)
		{
			this.method_0((flag && this.method_2(goalEnemy)) ? 10f : this.TRY_HIT_PERIOD_FALSE);
		}
		if (this.BotOwner_0.Mover.HasPathAndNoComplete)
		{
			if (this.RunPathCheck < Time.time)
			{
				float num;
				if (this.UseZigZag)
				{
					num = ((goalEnemy.Distance > this.FAR_DIST) ? this.FarRecalc : ((goalEnemy.Distance > this.MID_DIST) ? this.MidRecalcZZ : this.CloseRecalcZZ));
				}
				else
				{
					num = ((goalEnemy.Distance > this.FAR_DIST) ? this.FarRecalc : ((goalEnemy.Distance > this.MID_DIST) ? this.MidRecalc : this.CloseRecalc));
				}
				this.RunPathCheck = Time.time + num;
				Vector3[] way;
				if (!this.CanRunToEnemyToHit(goalEnemy, out way))
				{
					this.ShallEndRun = true;
					return false;
				}
				if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Shoot.MELEE_STOP_MOVE_DISTANCE)
				{
					this.BotOwner_0.StopMove();
				}
				else
				{
					this.BotOwner_0.GoToByWay(way, -1f);
				}
			}
		}
		else
		{
			Vector3[] way2;
			if (!this.CanRunToEnemyToHit(goalEnemy, out way2))
			{
				this.ShallEndRun = true;
				return false;
			}
			if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Shoot.MELEE_STOP_MOVE_DISTANCE)
			{
				this.BotOwner_0.StopMove();
			}
			else
			{
				this.BotOwner_0.GoToByWay(way2, -1f);
			}
		}
		return true;
	}

	// Token: 0x060013A0 RID: 5024 RVA: 0x002B87BC File Offset: 0x002B69BC
	public bool CanRunToEnemyToHit([NotNull] EnemyInfo enemy, out Vector3[] pathToRun)
	{
		Vector3 targetPoint;
		if (enemy.Distance < 5f && enemy.Distance > 0f)
		{
			Vector3 b = GClass855.NormalizeFastSelf(enemy.Direction) * this.BotOwner_0.Settings.FileSettings.Shoot.MELEE_STOP_DIST;
			targetPoint = enemy.CurrPosition + b;
			if (this.method_1(targetPoint, out pathToRun))
			{
				return true;
			}
		}
		targetPoint = enemy.CurrPosition;
		return this.method_1(targetPoint, out pathToRun);
	}

	// Token: 0x060013A1 RID: 5025 RVA: 0x00182EFD File Offset: 0x001810FD
	public void HitCurrentEnemy(DamageInfoStruct damageInfo, float val, Player target)
	{
		this.LastTimeEnemyHit = Time.time;
		Action<BotOwner, Player> onEnemyHitted = this.OnEnemyHitted;
		if (onEnemyHitted == null)
		{
			return;
		}
		onEnemyHitted(this.BotOwner_0, target);
	}

	// Token: 0x060013A2 RID: 5026 RVA: 0x002B8838 File Offset: 0x002B6A38
	public bool method_1(Vector3 targetPoint, out Vector3[] pathToRun)
	{
		if ((this.LastTarget - targetPoint).sqrMagnitude < 0.09f && this.PathToRun != null)
		{
			pathToRun = this.LastCalcPath;
			return this.LastCanHitResult;
		}
		NavMeshPath navMeshPath = new NavMeshPath();
		NavMesh.CalculatePath(this.BotOwner_0.Position, targetPoint, -1, navMeshPath);
		bool flag;
		if (flag = (navMeshPath.status == NavMeshPathStatus.PathComplete))
		{
			Vector3 b = navMeshPath.corners[navMeshPath.corners.Length - 1];
			if ((targetPoint - b).magnitude > 2f)
			{
				flag = false;
			}
		}
		NavMeshHit navMeshHit;
		if (!flag && NavMesh.SamplePosition(targetPoint, out navMeshHit, 2.6f, -1))
		{
			navMeshPath = new NavMeshPath();
			NavMesh.CalculatePath(this.BotOwner_0.Position, navMeshHit.position, -1, navMeshPath);
			if (navMeshPath.status == NavMeshPathStatus.PathComplete)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			pathToRun = null;
			this.LastCanHitResult = false;
			return this.LastCanHitResult;
		}
		List<Vector3> list;
		if (this.UseZigZag && GClass635.ModifyZigZagPercentOffset(navMeshPath.corners, 1.2f, 100f, 1.4f, 0.5f, out list))
		{
			pathToRun = (this.LastCalcPath = list.ToArray());
			this.LastCanHitResult = true;
			return this.LastCanHitResult;
		}
		pathToRun = (this.LastCalcPath = navMeshPath.corners);
		this.LastCanHitResult = true;
		return this.LastCanHitResult;
	}

	// Token: 0x060013A3 RID: 5027 RVA: 0x002B898C File Offset: 0x002B6B8C
	public bool method_2(EnemyInfo enemy)
	{
		if (this.MeleeWeaponEquipped && enemy.IsVisible && Time.time - enemy.PersonalLastSeenTime < 0.2f && this.KnifeController != null)
		{
			if (GClass856.IsTrue100(100f))
			{
				this.BotOwner_0.BotTalk.DropNextSayPeriod();
				this.BotOwner_0.BotTalk.Say(EPhraseTrigger.KnifeKill, true, null);
			}
			bool result;
			if (this.BotOwner_0.Settings.FileSettings.Shoot.ALTERNATIVE_KNIFE_KICK)
			{
				result = this.KnifeController.MakeAlternativeKick();
			}
			else
			{
				result = this.KnifeController.MakeKnifeKick();
			}
			Action<BotOwner> onTryHit = this.OnTryHit;
			if (onTryHit != null)
			{
				onTryHit(this.BotOwner_0);
			}
			return result;
		}
		return false;
	}

	// Token: 0x060013A4 RID: 5028 RVA: 0x002B8A58 File Offset: 0x002B6C58
	public void UpdateKnifeController(IKnifeController knifeHandsController)
	{
		if (knifeHandsController != null)
		{
			if (this.KnifeController != null)
			{
				IKnifeController knifeController = this.KnifeController;
				knifeController.ComboPlanning = (Action)Delegate.Remove(knifeController.ComboPlanning, new Action(this.method_3));
				IKnifeController knifeController2 = this.KnifeController;
				knifeController2.OnAttackEnd = (Action)Delegate.Remove(knifeController2.OnAttackEnd, new Action(this.method_4));
			}
			this.KnifeController = knifeHandsController;
			if (this.Boolean_0)
			{
				this.KnifeController.SetBotParameters();
				IKnifeController knifeController3 = this.KnifeController;
				knifeController3.ComboPlanning = (Action)Delegate.Combine(knifeController3.ComboPlanning, new Action(this.method_3));
			}
			this.MeleeWeaponEquipped = true;
			this.BotOwner_0.WeaponManager.Selector.IsWeaponReady = true;
			IKnifeController knifeController4 = this.KnifeController;
			knifeController4.OnAttackEnd = (Action)Delegate.Combine(knifeController4.OnAttackEnd, new Action(this.method_4));
			return;
		}
		this.MeleeWeaponEquipped = false;
	}

	// Token: 0x060013A5 RID: 5029 RVA: 0x00182F21 File Offset: 0x00181121
	public void SetDebugCombo(bool state)
	{
		this.DebugComboEnabled = state;
	}

	// Token: 0x060013A6 RID: 5030 RVA: 0x002B8B50 File Offset: 0x002B6D50
	public void method_3()
	{
		if (this.DebugComboEnabled)
		{
			if (UnityEngine.Random.Range(0, 100) > 50)
			{
				this.KnifeController.ContinueCombo();
				return;
			}
			this.KnifeController.BrakeCombo();
			return;
		}
		else
		{
			if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.Owner != null && this.BotOwner_0.Memory.GoalEnemy.Person.Position.SqrDistance(this.BotOwner_0.Position) < this.BotOwner_0.Settings.FileSettings.Shoot.DIST_TO_HIT_MELEE_CONTINUE_COMBO)
			{
				this.KnifeController.ContinueCombo();
				return;
			}
			this.KnifeController.BrakeCombo();
			return;
		}
	}

	// Token: 0x060013A7 RID: 5031 RVA: 0x00182F2A File Offset: 0x0018112A
	public void method_4()
	{
		this.method_0(this.BotOwner_0.Settings.FileSettings.Shoot.MELEE_RESET_HIT_TIME);
	}

	// Token: 0x060013A8 RID: 5032 RVA: 0x00182F4C File Offset: 0x0018114C
	public void Dispose()
	{
		if (this.KnifeController != null)
		{
			IKnifeController knifeController = this.KnifeController;
			knifeController.OnAttackEnd = (Action)Delegate.Remove(knifeController.OnAttackEnd, new Action(this.method_4));
		}
	}

	// Token: 0x04000F0E RID: 3854
	[NonSerialized]
	public const float BIG_PERIOD = 10f;

	// Token: 0x04000F0F RID: 3855
	[NonSerialized]
	public const float CHANCE_TO_SAY = 100f;

	// Token: 0x04000F10 RID: 3856
	[NonSerialized]
	public const float SDIST_TOO_CLOSE = 4f;

	// Token: 0x04000F11 RID: 3857
	[NonSerialized]
	public const float SMAPLE_DIST = 2.6f;

	// Token: 0x04000F12 RID: 3858
	[NonSerialized]
	public const float TOOFAR_BASE_PATH_DIST = 2f;

	// Token: 0x04000F13 RID: 3859
	[NonSerialized]
	public float TRY_HIT_PERIOD_FALSE = 0.1f;

	// Token: 0x04000F14 RID: 3860
	[NonSerialized]
	public bool DebugComboEnabled;

	// Token: 0x04000F15 RID: 3861
	[NonSerialized]
	public float FAR_DIST = 8f;

	// Token: 0x04000F16 RID: 3862
	[NonSerialized]
	public float MID_DIST = 5f;

	// Token: 0x04000F17 RID: 3863
	[NonSerialized]
	public float FarRecalc = 1f;

	// Token: 0x04000F18 RID: 3864
	[NonSerialized]
	public float MidRecalc = 0.6f;

	// Token: 0x04000F19 RID: 3865
	[NonSerialized]
	public float CloseRecalc = 0.3f;

	// Token: 0x04000F1A RID: 3866
	[NonSerialized]
	public float MidRecalcZZ = 0.4f;

	// Token: 0x04000F1B RID: 3867
	[NonSerialized]
	public float CloseRecalcZZ = 0.2f;

	// Token: 0x04000F1C RID: 3868
	[NonSerialized]
	public Vector3 LastTarget = Vector3.zero;

	// Token: 0x04000F1D RID: 3869
	[NonSerialized]
	public const float NO_RECAL_CAUSE_TOO_CLOSE = 0.09f;

	// Token: 0x04000F1E RID: 3870
	[NonSerialized]
	public bool LastCanHitResult;

	// Token: 0x04000F1F RID: 3871
	[NonSerialized]
	public Vector3[] PathToRun;

	// Token: 0x04000F22 RID: 3874
	[NonSerialized]
	public float RunPathCheck;

	// Token: 0x04000F23 RID: 3875
	[NonSerialized]
	public float NextTryHitTime;

	// Token: 0x04000F25 RID: 3877
	[NonSerialized]
	public Vector3[] LastCalcPath;

	// Token: 0x04000F29 RID: 3881
	public bool Running = true;

	// Token: 0x04000F2A RID: 3882
	[NonSerialized]
	public bool UseZigZag;
}
