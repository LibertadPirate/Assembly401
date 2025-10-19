using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020002D8 RID: 728
public abstract class BaseLogicLayerSimpleAbstractClass : BaseLogicLayerAbstractClass
{
	// Token: 0x060014D0 RID: 5328 RVA: 0x002BE290 File Offset: 0x002BC490
	public static BotLogicDecision TryMoveToEnemy(BotOwner bot, BotLogicDecision runDecision = BotLogicDecision.runToEnemy)
	{
		Vector3 currPosition = bot.Memory.GoalEnemy.CurrPosition;
		NavMeshPath navMeshPath = new NavMeshPath();
		if (NavMesh.CalculatePath(bot.Position, currPosition, -1, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete)
		{
			return runDecision;
		}
		float maxDistance = 10f;
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(currPosition, out navMeshHit, maxDistance, -1))
		{
			navMeshPath = new NavMeshPath();
			if (NavMesh.CalculatePath(bot.Position, navMeshHit.position, -1, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete)
			{
				return runDecision;
			}
		}
		if (Time.time > bot.Memory.nextTryMoveToEnemyLogTime)
		{
			bot.Memory.nextTryMoveToEnemyLogTime = Time.time + 3f;
		}
		return BaseLogicLayerAbstractClass.HoldOrCover(bot);
	}

	// Token: 0x060014D1 RID: 5329 RVA: 0x002BE334 File Offset: 0x002BC534
	public static bool CheckMedsToStop(BotOwner bot)
	{
		if (bot.Memory.HaveEnemy)
		{
			bot.EnemyLookData.DoCheck();
			EnemyInfo goalEnemy = bot.Memory.GoalEnemy;
			if (goalEnemy.Distance < 10f)
			{
				return true;
			}
			if (goalEnemy.Distance < 30f && (bot.EnemyLookData.IsEnemyLookAtMeForPeriod(2f) || goalEnemy.IsVisible))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060014D2 RID: 5330 RVA: 0x002BE3A0 File Offset: 0x002BC5A0
	public static bool IsPointInsideDangerZone(BotOwner bot, Vector3 point)
	{
		BotZoneDangerAreas zoneDangerAreas = bot.BotsGroup.BotZone.ZoneDangerAreas;
		if (zoneDangerAreas.ActiveAreas.Count == 0)
		{
			return false;
		}
		using (HashSet<AIDangerArea>.Enumerator enumerator = zoneDangerAreas.ActiveAreas.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsPointInside(point))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060014D3 RID: 5331 RVA: 0x00183C20 File Offset: 0x00181E20
	public BaseLogicLayerSimpleAbstractClass(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060014D4 RID: 5332 RVA: 0x00183C2A File Offset: 0x00181E2A
	public bool method_3()
	{
		return this.BotOwner_0.DogFight.DogFightState > BotDogFightStatus.none;
	}

	// Token: 0x060014D5 RID: 5333 RVA: 0x00183C3F File Offset: 0x00181E3F
	public virtual CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		return this.method_11(data, p, checkCurrent);
	}

	// Token: 0x060014D6 RID: 5334 RVA: 0x002BE41C File Offset: 0x002BC61C
	public AICoreActionResultStruct<BotLogicDecision, GClass26>? InFightLogic()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.method_4())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>?(new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "ShootImmediately", null));
		}
		string reason;
		if (this.method_6(out reason))
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>?(new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromCover, reason, null));
		}
		if (this.BotOwner_0.NearDoorData.RecentlyClosedDoorCheckTime + 0.3f < Time.time && this.BotOwner_0.BotsGroup.EnemyLastSeenTimeReal + 7f >= Time.time && this.method_10(goalEnemy))
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
		}
		return null;
	}

	// Token: 0x060014D7 RID: 5335 RVA: 0x00183C4A File Offset: 0x00181E4A
	public void CalcActionNextFrame(BotLogicDecision? nextLogic = null)
	{
		this.Nullable_0 = nextLogic;
		this.Bool_1 = true;
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x002BE4E0 File Offset: 0x002BC6E0
	public bool method_4()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool flag = ((goalEnemy != null && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Shoot.SHOOT_IMMEDIATELY_DIST) || this.BotOwner_0.BotsGroup.AnyBodyShootImmediately) && goalEnemy.CanShoot && Time.time - goalEnemy.AddTime < 5f;
		bool isActive = this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.IsActive;
		this.BotOwner_0.BotsGroup.AnyBodyShootImmediately = (flag || isActive);
		return this.BotOwner_0.BotsGroup.AnyBodyShootImmediately;
	}

	// Token: 0x060014D9 RID: 5337 RVA: 0x002BE590 File Offset: 0x002BC790
	public bool method_5(EnemyInfo info)
	{
		if (info == null)
		{
			return false;
		}
		Vector3 end = info.EnemyLastPositionReal + Vector3.up * 1.6f;
		RaycastHit raycastHit;
		return !Physics.Linecast(this.BotOwner_0.WeaponRoot.position, end, out raycastHit, LayerMaskClass.HighPolyWithTerrainMask);
	}

	// Token: 0x060014DA RID: 5338 RVA: 0x002BE5E4 File Offset: 0x002BC7E4
	public bool method_6(out string cause)
	{
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			cause = "IsInCover";
			return false;
		}
		bool flag;
		if (!this.BotOwner_0.LookSensor.EnoughDistToShoot(out flag))
		{
			cause = "EnoughDistToShoot";
			return false;
		}
		if (!this.BotOwner_0.Memory.CurCustomCoverPoint.CanShootToTargetCast(this.BotOwner_0, this.BotOwner_0.Settings.FileSettings.Cover.DELTA_SEEN_FROM_COVE_LAST_POS))
		{
			cause = "CanShootToTargetCast";
			return false;
		}
		if (this.BotOwner_0.WeaponManager.Stationary.ShallEndShootFromCurrent())
		{
			cause = "EndSho";
			return false;
		}
		cause = "allFine";
		return true;
	}

	// Token: 0x060014DB RID: 5339 RVA: 0x00183C5A File Offset: 0x00181E5A
	public bool method_7()
	{
		if (!this.Bool_2)
		{
			return false;
		}
		if (this.Float_2 < Time.time)
		{
			this.Bool_2 = false;
			return true;
		}
		return false;
	}

	// Token: 0x060014DC RID: 5340 RVA: 0x00183C7D File Offset: 0x00181E7D
	public virtual BotLogicDecision HoldFor(float sec)
	{
		if (sec > 0f)
		{
			this.Float_2 = Time.time + sec;
			this.Bool_2 = true;
		}
		return BotLogicDecision.holdPosition;
	}

	// Token: 0x060014DD RID: 5341 RVA: 0x002BE694 File Offset: 0x002BC894
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_8(float holdperiod = 0f, string pref = null)
	{
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, pref + "ASH", null);
		}
		if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromCover, pref + "ASH", null);
		}
		if (holdperiod > 0f)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(holdperiod), pref + "ASH", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, pref + "ASH", null);
	}

	// Token: 0x060014DE RID: 5342 RVA: 0x002BE738 File Offset: 0x002BC938
	public bool method_9()
	{
		return (float)this.BotOwner_0.WeaponManager.Reload.BulletCount / (float)this.BotOwner_0.WeaponManager.Reload.MaxBulletCount < this.BotOwner_0.Settings.FileSettings.Boss.PERCENT_BULLET_TO_RELOAD;
	}

	// Token: 0x060014DF RID: 5343 RVA: 0x002BE790 File Offset: 0x002BC990
	public bool method_10(EnemyInfo enemy)
	{
		NavMeshDoorLink nearestDoor = this.BotOwner_0.NearDoorData.GetNearestDoor();
		if (nearestDoor == null)
		{
			return false;
		}
		Vector3 position = this.BotOwner_0.Transform.position;
		Vector3 currPosition = enemy.CurrPosition;
		GClass365 gclass = new GClass365(position, currPosition);
		Vector3 a = nearestDoor.SegmentOpen.b - nearestDoor.SegmentOpen.a;
		Vector3 a2 = nearestDoor.SegmentOpen.a - a * 0.1f;
		Vector3 b = nearestDoor.SegmentOpen.b + a * 0.1f;
		return GClass369.GetCrossPoint(gclass.a, gclass.b, a2, b) != null;
	}

	// Token: 0x060014E0 RID: 5344 RVA: 0x002BE84C File Offset: 0x002BCA4C
	public CustomNavigationPoint method_11(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		CustomNavigationPoint result;
		if (checkCurrent && this.BotOwner_0.BotsGroup.CoverPointMaster.IsCurrentPointGood(data.SearchType, data, out result))
		{
			return result;
		}
		return p(data);
	}

	// Token: 0x060014E1 RID: 5345 RVA: 0x00183C9C File Offset: 0x00181E9C
	public override AICoreActionEndStruct EndRunAwayGrenade()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014E2 RID: 5346 RVA: 0x00183CA4 File Offset: 0x00181EA4
	public override AICoreActionEndStruct EndSimplePatrol()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014E3 RID: 5347 RVA: 0x002BE888 File Offset: 0x002BCA88
	public override AICoreActionEndStruct EndGoToPoint()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null || (goalEnemy.IsVisible && goalEnemy.CanShoot))
		{
			return new AICoreActionEndStruct("Enemy", true);
		}
		if (this.BotOwner_0.GoToSomePointData.IsCome())
		{
			return new AICoreActionEndStruct("Come", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060014E4 RID: 5348 RVA: 0x002BE8EC File Offset: 0x002BCAEC
	public override AICoreActionEndStruct EndLayNode()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.method_3())
		{
			return new AICoreActionEndStruct("StartD", true);
		}
		if (!this.BotOwner_0.BotLay.IsLay && this.BotOwner_0.BotLay.CanProne && this.BotOwner_0.BotLay.CanLayByPeriod())
		{
			return new AICoreActionEndStruct("!.BotL", true);
		}
		if (goalEnemy != null && !goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("!CanShoot", true);
		}
		if (this.BotOwner_0.WeaponManager.Stationary.ShallEndShootFromCurrent())
		{
			return new AICoreActionEndStruct("StationaryW", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060014E5 RID: 5349 RVA: 0x00183CAC File Offset: 0x00181EAC
	public override AICoreActionEndStruct EndAlternativePatrol()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014E6 RID: 5350 RVA: 0x00183CB4 File Offset: 0x00181EB4
	public override AICoreActionEndStruct EndFollowerPatrolItem()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014E7 RID: 5351 RVA: 0x00183CBC File Offset: 0x00181EBC
	public override AICoreActionEndStruct EndTakeItem()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014E8 RID: 5352 RVA: 0x00183CC4 File Offset: 0x00181EC4
	public override AICoreActionEndStruct EndDropItem()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014E9 RID: 5353 RVA: 0x00183CCC File Offset: 0x00181ECC
	public override AICoreActionEndStruct EndGestus()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014EA RID: 5354 RVA: 0x00183CD4 File Offset: 0x00181ED4
	public override AICoreActionEndStruct EndPeaceHardAim()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014EB RID: 5355 RVA: 0x00183CDC File Offset: 0x00181EDC
	public override AICoreActionEndStruct EndPeaceLook()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014EC RID: 5356 RVA: 0x00183CE4 File Offset: 0x00181EE4
	public override AICoreActionEndStruct EndEatDrink()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014ED RID: 5357 RVA: 0x00183CEC File Offset: 0x00181EEC
	public override AICoreActionEndStruct EndFriendlyTilt()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014EE RID: 5358 RVA: 0x00183CF4 File Offset: 0x00181EF4
	public override AICoreActionEndStruct EndDeadBody()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014EF RID: 5359 RVA: 0x00183CFC File Offset: 0x00181EFC
	public override AICoreActionEndStruct EndLeaveMap()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014F0 RID: 5360 RVA: 0x002BE9A0 File Offset: 0x002BCBA0
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.BotOwner_0.DogFight.ShallStartCauseHavePlace())
		{
			return new AICoreActionEndStruct("StartH", true);
		}
		if (this.method_3())
		{
			return new AICoreActionEndStruct("StartD", true);
		}
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		if (!goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("!enemy.CanS", true);
		}
		if (goalEnemy.Distance < 1f)
		{
			return new AICoreActionEndStruct("enemy.Dista", true);
		}
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			return new AICoreActionEndStruct(".Reloa", true);
		}
		if (this.BotOwner_0.WeaponManager.Stationary.ShallEndShootFromCurrent())
		{
			return new AICoreActionEndStruct("EndSho", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060014F1 RID: 5361 RVA: 0x00183D04 File Offset: 0x00181F04
	public override AICoreActionEndStruct EndGrenadeSuicide()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014F2 RID: 5362 RVA: 0x00183D0C File Offset: 0x00181F0C
	public override AICoreActionEndStruct EndAxeTarget()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014F3 RID: 5363 RVA: 0x00183D14 File Offset: 0x00181F14
	public override AICoreActionEndStruct EndHealAnotherTarget()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014F4 RID: 5364 RVA: 0x00183D1C File Offset: 0x00181F1C
	public override AICoreActionEndStruct EndStimulators()
	{
		if (!this.BotOwner_0.Medecine.Stimulators.Using)
		{
			return new AICoreActionEndStruct("end stim", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060014F5 RID: 5365 RVA: 0x002BEA78 File Offset: 0x002BCC78
	public override AICoreActionEndStruct EndSuppressStationary()
	{
		if (!this.BotOwner_0.WeaponManager.Stationary.IsClose())
		{
			return new AICoreActionEndStruct("not close", true);
		}
		StationaryWeaponLink curLink = this.BotOwner_0.WeaponManager.Stationary.CurLink;
		if (curLink == null)
		{
			return new AICoreActionEndStruct("linkisnull", true);
		}
		if (!curLink.HaveAmmo())
		{
			return new AICoreActionEndStruct("no ammo", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060014F6 RID: 5366 RVA: 0x002BEAF0 File Offset: 0x002BCCF0
	public override AICoreActionEndStruct EndRunToStationary()
	{
		if (this.BotOwner_0.WeaponManager.Stationary.CurLink == null)
		{
			return new AICoreActionEndStruct("no link", true);
		}
		if (this.BotOwner_0.WeaponManager.Stationary.IsClose())
		{
			return this.AICoreActionEndStruct;
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060014F7 RID: 5367 RVA: 0x00183D47 File Offset: 0x00181F47
	public override AICoreActionEndStruct EndPanicSitting()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014F8 RID: 5368 RVA: 0x00183D4F File Offset: 0x00181F4F
	public override AICoreActionEndStruct EndRunToEnemyZigZag()
	{
		return this.EndRunToEnemy();
	}

	// Token: 0x060014F9 RID: 5369 RVA: 0x002BEB4C File Offset: 0x002BCD4C
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return new AICoreActionEndStruct("enemy null", true);
		}
		this.Bool_3 = this.BotOwner_0.WeaponManager.Melee.ShallEndRun;
		if (!this.Bool_3 && Time.time - this.BotOwner_0.WeaponManager.Melee.LastTimeEnemyHit < 1f)
		{
			return new AICoreActionEndStruct("deltaLastHi", true);
		}
		if (this.Bool_3)
		{
			return new AICoreActionEndStruct("lastCanRunE", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060014FA RID: 5370 RVA: 0x002BEBE4 File Offset: 0x002BCDE4
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && (!goalEnemy.IsVisible || !goalEnemy.CanShoot))
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("CanSV", true);
	}

	// Token: 0x060014FB RID: 5371 RVA: 0x002BEC28 File Offset: 0x002BCE28
	public override AICoreActionEndStruct EndSuppressFire()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && (!goalEnemy.IsVisible || !goalEnemy.CanShoot) && !this.BotOwner_0.SuppressShoot.Complete)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("CanShoot", true);
	}

	// Token: 0x060014FC RID: 5372 RVA: 0x00183D57 File Offset: 0x00181F57
	public override AICoreActionEndStruct EndStandBy()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014FD RID: 5373 RVA: 0x00183D5F File Offset: 0x00181F5F
	public override AICoreActionEndStruct EndTurnAway()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060014FE RID: 5374 RVA: 0x002BEC80 File Offset: 0x002BCE80
	public override AICoreActionEndStruct EndDogFight()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if ((goalEnemy == null || goalEnemy.Distance > this.BotOwner_0.Settings.FileSettings.Mind.DOG_FIGHT_OUT) && !this.BotOwner_0.WeaponManager.Reload.Reloading && !this.BotOwner_0.Memory.BotCurrentCoverInfo.UseDogFight(this.BotOwner_0.Settings.FileSettings.Cover.DOG_FIGHT_AFTER_LEAVE))
		{
			return new AICoreActionEndStruct("DogFightEnd", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060014FF RID: 5375 RVA: 0x002BED20 File Offset: 0x002BCF20
	public override AICoreActionEndStruct EndShootFromCover()
	{
		string reason;
		if (this.method_6(out reason))
		{
			return default(AICoreActionEndStruct);
		}
		return new AICoreActionEndStruct(reason, true);
	}

	// Token: 0x06001500 RID: 5376 RVA: 0x00183D67 File Offset: 0x00181F67
	public override AICoreActionEndStruct EndSearch()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001501 RID: 5377 RVA: 0x002BED48 File Offset: 0x002BCF48
	public override AICoreActionEndStruct EndSuppressGrenade()
	{
		if (Time.time - this.BotOwner_0.Brain.Agent.LastPeriod > 6f)
		{
			return this.AICoreActionEndStruct;
		}
		if (this.BotOwner_0.WeaponManager.Grenades.ThrowindNow)
		{
			return this.AICoreActionEndStruct_1;
		}
		if (!this.BotOwner_0.SuppressGrenade.Complete)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001502 RID: 5378 RVA: 0x002BEDBC File Offset: 0x002BCFBC
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (goalEnemy != null && goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("VisibleCanS", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001503 RID: 5379 RVA: 0x002BEE20 File Offset: 0x002BD020
	public virtual bool CanSearchEnemy()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy == null || (!this.method_12(10f) && (!goalEnemy.IsVisible && !goalEnemy.CanShoot && goalEnemy.CanISearch) && (this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Attack) && this.BotOwner_0.Memory.LastEnemyVisionOld(LocalBotSettingsProviderClass.Core.COVER_SECONDS_AFTER_LOSE_VISION)));
	}

	// Token: 0x06001504 RID: 5380 RVA: 0x00183D6F File Offset: 0x00181F6F
	public bool method_12(float period)
	{
		return Time.time - this.BotOwner_0.Memory.LastTimeHit < period;
	}

	// Token: 0x06001505 RID: 5381 RVA: 0x00183D8A File Offset: 0x00181F8A
	public override AICoreActionEndStruct EndHeal()
	{
		if (!this.BotOwner_0.Medecine.Using)
		{
			return new AICoreActionEndStruct("1", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001506 RID: 5382 RVA: 0x002BEEA0 File Offset: 0x002BD0A0
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!this.method_3() && goalEnemy != null && (!goalEnemy.IsVisible || !goalEnemy.CanShoot))
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("DogFightCan", true);
	}

	// Token: 0x06001507 RID: 5383 RVA: 0x002BEEEC File Offset: 0x002BD0EC
	public override AICoreActionEndStruct EndAttackMoving()
	{
		if (this.method_3())
		{
			return new AICoreActionEndStruct("dog", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("inCvr", true);
		}
		if (this.BotOwner_0.WeaponManager.Stationary.ShallEndShootFromCurrent())
		{
			return new AICoreActionEndStruct("stationary", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("atCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001508 RID: 5384 RVA: 0x002BEF74 File Offset: 0x002BD174
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.method_7())
		{
			return new AICoreActionEndStruct("EndHol", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (goalEnemy == null)
		{
			if (this.CanSearchEnemy())
			{
				return new AICoreActionEndStruct("CanSearchEn", true);
			}
		}
		else
		{
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return new AICoreActionEndStruct("CanShoot", true);
			}
			if (goalEnemy.IsVisible && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Cover.END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE)
			{
				return new AICoreActionEndStruct("CLOSEANDVIS", true);
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001509 RID: 5385 RVA: 0x00183DB0 File Offset: 0x00181FB0
	public override AICoreActionEndStruct EndRunToCoverZigZag()
	{
		return this.EndRunToCover();
	}

	// Token: 0x0600150A RID: 5386 RVA: 0x002BF034 File Offset: 0x002BD234
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		if (!this.BotOwner_0.CanSprintPlayer)
		{
			return new AICoreActionEndStruct("CanSprintPl", true);
		}
		if (this.method_3())
		{
			return new AICoreActionEndStruct("StartD", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionEndStruct("IsSpotted", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0400101F RID: 4127
	[NonSerialized]
	public const float Float_0 = 5f;

	// Token: 0x04001020 RID: 4128
	[NonSerialized]
	public const float Float_1 = 6f;

	// Token: 0x04001021 RID: 4129
	[NonSerialized]
	public AICoreActionResultStruct<BotLogicDecision, GClass26> Gstruct8_0;

	// Token: 0x04001022 RID: 4130
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04001023 RID: 4131
	[NonSerialized]
	public float Float_2;

	// Token: 0x04001024 RID: 4132
	[NonSerialized]
	public BotLogicDecision? Nullable_0;

	// Token: 0x04001025 RID: 4133
	[NonSerialized]
	public bool Bool_3;
}
