using System;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000326 RID: 806
public abstract class GClass103 : GClass102
{
	// Token: 0x060018D9 RID: 6361 RVA: 0x00186937 File Offset: 0x00184B37
	public GClass103([NotNull] BotOwner owner, int priority) : base(owner, priority)
	{
	}

	// Token: 0x060018DA RID: 6362 RVA: 0x002D072C File Offset: 0x002CE92C
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		CustomNavigationPoint customNavigationPoint = base.FindPoint(data, p, checkCurrent);
		this._haveGoodCover = customNavigationPoint.CanIShootToEnemy;
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(customNavigationPoint, true);
		return customNavigationPoint;
	}

	// Token: 0x060018DB RID: 6363 RVA: 0x002D0768 File Offset: 0x002CE968
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.ShallAttack())
		{
			bool flag;
			if (this.BotOwner_0.Memory.IsInCover && ((this.BotOwner_0.LookSensor.EnoughDistToShoot(out flag) && this.BotOwner_0.Memory.CurCustomCoverPoint.CanShootToTargetCast(this.BotOwner_0, this.BotOwner_0.Settings.FileSettings.Cover.DELTA_SEEN_FROM_COVE_LAST_POS)) || this.method_16()))
			{
				if (!this._haveGoodCover)
				{
					this._haveGoodCover = true;
					GInterface6 ginterface6_ = base.GInterface6_0;
					if (ginterface6_ != null)
					{
						ginterface6_.SetHaveGoodCover(this.BotOwner_0, this._haveGoodCover);
					}
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromCover, "shootFromCo", null);
			}
			if (!this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.CanSprintPlayer && this.BotOwner_0.Settings.FileSettings.Core.CanRun && this.BotOwner_0.BotRun.ShallRunAnyway())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "RunAnyway", null);
			}
		}
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "StartDogFig", null);
		}
		if (this.Nullable_0 != null)
		{
			BotLogicDecision value = this.Nullable_0.Value;
			this.Nullable_0 = null;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(value, "nextLogic", null);
		}
		if (this.ShallAttack())
		{
			return this.method_21();
		}
		this.method_18();
		if (this.BotOwner_0.Memory.IsInCover && this.IsCurPosGood)
		{
			this.IAmReady = true;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "CurPosGood", null);
		}
		this.IAmReady = false;
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "CurPosGood", null);
	}

	// Token: 0x060018DC RID: 6364 RVA: 0x00186941 File Offset: 0x00184B41
	public override void OnActivate()
	{
		this.BotOwner_0.GetPlayer.ActiveHealthController.DoPainKiller();
	}

	// Token: 0x060018DD RID: 6365 RVA: 0x00186958 File Offset: 0x00184B58
	public bool IsCoverGoodForRun([CanBeNull] CustomNavigationPoint targetCustomNavigPoint)
	{
		return targetCustomNavigPoint != null && !this._haveGoodCover;
	}

	// Token: 0x060018DE RID: 6366 RVA: 0x0018696A File Offset: 0x00184B6A
	public void SetCorePosition(Vector3 corePos)
	{
		this.Vector3_1 = corePos;
	}

	// Token: 0x060018DF RID: 6367 RVA: 0x002D0918 File Offset: 0x002CEB18
	public override AICoreActionEndStruct EndShootFromCover()
	{
		bool flag;
		if (this.BotOwner_0.Memory.IsInCover && ((this.BotOwner_0.LookSensor.EnoughDistToShoot(out flag) && this.BotOwner_0.Memory.CurCustomCoverPoint.CanShootToTargetCast(this.BotOwner_0, this.BotOwner_0.Settings.FileSettings.Cover.DELTA_SEEN_FROM_COVE_LAST_POS)) || this.method_16()))
		{
			return default(AICoreActionEndStruct);
		}
		return new AICoreActionEndStruct("cause1", true);
	}

	// Token: 0x060018E0 RID: 6368
	public abstract Vector3 GetTargetToLook();

	// Token: 0x060018E1 RID: 6369 RVA: 0x00186973 File Offset: 0x00184B73
	public override bool CanSearchEnemy()
	{
		return false;
	}

	// Token: 0x060018E2 RID: 6370 RVA: 0x002D09A0 File Offset: 0x002CEBA0
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		AICoreActionEndStruct aicoreActionEndStruct = base.EndShootFromPlace();
		if (aicoreActionEndStruct.Value)
		{
			return aicoreActionEndStruct;
		}
		if (this.Float_12 < Time.time)
		{
			this.Float_12 = Time.time + 1f;
			if (this.BotOwner_0.BotLay.CanShootPos(this.BotOwner_0.Memory.GoalEnemy, true, false))
			{
				return new AICoreActionEndStruct("nextLayTime", true);
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060018E3 RID: 6371 RVA: 0x002D0A14 File Offset: 0x002CEC14
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return new AICoreActionEndStruct("Enemynull", true);
		}
		if (!this._haveGoodCover && this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("!haveGoodCo", true);
		}
		if (Time.time - this.BotOwner_0.Memory.GoalEnemy.TimeLastSeenReal > this.BotOwner_0.Settings.FileSettings.Boss.KOJANIY_TAKE_CARE_ABOULT_ENEMY_DELTA && this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("KOJANIYDELT", true);
		}
		this.method_22();
		return base.EndRunToCover();
	}

	// Token: 0x060018E4 RID: 6372 RVA: 0x002D0ACC File Offset: 0x002CECCC
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null || (goalEnemy.IsVisible && goalEnemy.CanShoot))
		{
			return new AICoreActionEndStruct("VisibleCanS", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("!InCover", true);
		}
		if (this.Bool_2)
		{
			if (this.Float_2 < Time.time)
			{
				this.Bool_2 = false;
				return new AICoreActionEndStruct("endHoldEnab", true);
			}
			return this.AICoreActionEndStruct_1;
		}
		else
		{
			if (base.method_14())
			{
				return new AICoreActionEndStruct("SomeeSeeEne", true);
			}
			return this.AICoreActionEndStruct_1;
		}
	}

	// Token: 0x060018E5 RID: 6373 RVA: 0x002D0B70 File Offset: 0x002CED70
	public override AICoreActionEndStruct EndLayNode()
	{
		AICoreActionEndStruct result = base.EndLayNode();
		if (!this.BotOwner_0.BotLay.CheckDistGood())
		{
			return new AICoreActionEndStruct("CheckDistGo", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && !goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("!IsVisible", true);
		}
		return result;
	}

	// Token: 0x060018E6 RID: 6374 RVA: 0x002D0BCC File Offset: 0x002CEDCC
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		AICoreActionEndStruct aicoreActionEndStruct = base.EndGoToCoverPoint();
		if (aicoreActionEndStruct.Value)
		{
			return aicoreActionEndStruct;
		}
		if (this.ShallAttack() && this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("Attack", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060018E7 RID: 6375 RVA: 0x002D0C1C File Offset: 0x002CEE1C
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		if (!this.method_24())
		{
			return new AICoreActionEndStruct("EnemyCloseL", true);
		}
		if (!base.method_14())
		{
			return new AICoreActionEndStruct("!SomeeSeeEn", true);
		}
		if (Time.time - this.BotOwner_0.Memory.GoalEnemy.GroupInfo.EnemyLastSeenTimeReal > 9f)
		{
			return new AICoreActionEndStruct("RUNTOENEMYD", true);
		}
		return base.EndRunToEnemy();
	}

	// Token: 0x060018E8 RID: 6376 RVA: 0x002D0C8C File Offset: 0x002CEE8C
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (base.GInterface6_0.IsNearLoot(goalEnemy))
		{
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return new AICoreActionEndStruct("VCS2", true);
			}
			return this.AICoreActionEndStruct_1;
		}
		else
		{
			if (Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal > 9f)
			{
				return new AICoreActionEndStruct("RUNTOENEMYD", true);
			}
			if (!base.GInterface6_0.EnoughtHaveGoodCovers)
			{
				return new AICoreActionEndStruct("!EnoughtHav", true);
			}
			return base.EndGoToEnemy();
		}
	}

	// Token: 0x060018E9 RID: 6377
	public abstract bool IsEverybodyRun();

	// Token: 0x060018EA RID: 6378 RVA: 0x002D0D20 File Offset: 0x002CEF20
	public override AICoreActionEndStruct EndAttackMoving()
	{
		if (Time.time - this.BotOwner_0.ShootData.LastTriggerPressd > 9f)
		{
			return new AICoreActionEndStruct("MAXATTACKMO", true);
		}
		if (base.method_3())
		{
			return new AICoreActionEndStruct("StartD", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060018EB RID: 6379 RVA: 0x002D0D90 File Offset: 0x002CEF90
	public bool method_16()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && Time.time - goalEnemy.PersonalLastShootTime < 5f;
	}

	// Token: 0x060018EC RID: 6380 RVA: 0x002D0DC8 File Offset: 0x002CEFC8
	public ShootPointClass method_17()
	{
		Vector3 point;
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			if (this.Nullable_1 != null)
			{
				if (Time.time - this.Float_9 < 3f)
				{
					point = this.Nullable_1.Value;
				}
				else
				{
					ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
					if (shootPointClass != null)
					{
						point = shootPointClass.Point;
					}
					else
					{
						point = this.Nullable_1.Value;
					}
				}
			}
			else
			{
				ShootPointClass shootPointClass2 = this.BotOwner_0.CurrentEnemyTargetPosition(true);
				if (shootPointClass2 != null)
				{
					point = shootPointClass2.Point;
				}
				else
				{
					point = this.BotOwner_0.Position;
				}
			}
		}
		else
		{
			point = this.GetTargetToLook();
		}
		return new ShootPointClass(point, 1f);
	}

	// Token: 0x060018ED RID: 6381 RVA: 0x002D0E78 File Offset: 0x002CF078
	public void method_18()
	{
		if (this.Float_11 < Time.time && !this.method_16())
		{
			this.Float_11 = Time.time + 1.2f;
			this.BotOwner_0.BotAttackManager.TryPointGetting(this.Vector3_1, CoverShootType.shoot, LocalBotSettingsProviderClass.Core.START_DIST_TO_COV, CoverSearchType.distToToCenter, this.method_17(), new Action<CustomNavigationPoint>(this.method_27), null, false, false, true, null);
		}
	}

	// Token: 0x060018EE RID: 6382 RVA: 0x002D0EEC File Offset: 0x002CF0EC
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_19()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			if (GClass369.CanShootToTarget(this.BotOwner_0.CurrentEnemyTargetPosition(true), this.BotOwner_0.Memory.CurCustomCoverPoint, this.BotOwner_0.LookSensor.Mask, false))
			{
				return this.method_23();
			}
			if (Time.time - this.BotOwner_0.Memory.ComeToCoverTime >= 6f)
			{
				return this.method_25("1");
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(6f), "HOLDINCOVER", null);
		}
		else if (base.method_14())
		{
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return this.method_25("3");
			}
			if (Time.time - this.BotOwner_0.Memory.ComeToCoverTime >= 6f)
			{
				return this.method_25("2");
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(6f), "SomeeSeeEne", null);
		}
		else
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "InCover", null);
			}
			if (Time.time - this.BotOwner_0.Memory.GoalEnemy.GroupInfo.EnemyLastSeenTimeReal < 2f)
			{
				return this.method_25("4");
			}
			if (Time.time - this.BotOwner_0.Memory.GoalEnemy.TimeLastSeen > this.BotOwner_0.Settings.FileSettings.Boss.KOJANIY_WANNA_GO_TO_CLOSEST_COVER || (!base.method_14() && !this.method_24()))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "KOJANIYWANN", null);
			}
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(10f), "HoldFor10fL", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run Last", null);
		}
	}

	// Token: 0x060018EF RID: 6383 RVA: 0x002D10D4 File Offset: 0x002CF2D4
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_20()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			if (!base.method_14())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(5f), "ManyEnemies", null);
			}
			if (Time.time - this.BotOwner_0.Memory.ComeToCoverTime >= 6f)
			{
				return this.method_25("5");
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(6f), "ManyEnemies", null);
		}
		else
		{
			if (!this._haveGoodCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "!haveGoodCo", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "haveGoodCov", null);
		}
	}

	// Token: 0x060018F0 RID: 6384 RVA: 0x00186976 File Offset: 0x00184B76
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_21()
	{
		if (base.GInterface6_0.TooManyEnemies())
		{
			return this.method_20();
		}
		return this.method_19();
	}

	// Token: 0x060018F1 RID: 6385 RVA: 0x002D1174 File Offset: 0x002CF374
	public void method_22()
	{
		if (this.Float_10 < Time.time)
		{
			this.Float_10 = Time.time + 3f;
			Vector3? closeFriendCover = this.BotOwner_0.Covers.ClosestFriendCoverPoint();
			CoverSearchData data = new CoverSearchData(this.Vector3_1, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, LocalBotSettingsProviderClass.Core.START_DIST_TO_COV, 0f, CoverSearchType.distToToCenter, this.method_17(), closeFriendCover, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
			this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, true);
		}
	}

	// Token: 0x060018F2 RID: 6386 RVA: 0x002D123C File Offset: 0x002CF43C
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_23()
	{
		if (GClass369.CanShoot(this.BotOwner_0, this.BotOwner_0.Memory.GoalEnemy) && this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_26(), "canSHootChe", null);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal < 10f)
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				if (Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 20f && base.method_14())
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToEnemy, "SomeeSeeEne", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(2f), "SomeeSeeEne", null);
			}
			else
			{
				if (this.method_24() && base.method_14())
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToEnemy, "EnemyCloseL", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "EnemyCloseL", null);
			}
		}
		else
		{
			if (base.GInterface6_0.IsNearLoot(goalEnemy))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "nearLoot", null);
			}
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(10f), "IsInCover", null);
			}
			if (this._haveGoodCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "haveGoodCov", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(10f), "RunIfCantSh", null);
		}
	}

	// Token: 0x060018F3 RID: 6387 RVA: 0x002D13B4 File Offset: 0x002CF5B4
	public bool method_24()
	{
		return this.BotOwner_0.Memory.GoalEnemy != null && (base.GInterface6_0.LootPosition - this.BotOwner_0.Memory.GoalEnemy.EnemyLastPositionReal).sqrMagnitude < 10000f;
	}

	// Token: 0x060018F4 RID: 6388 RVA: 0x00186992 File Offset: 0x00184B92
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_25(string info)
	{
		this.method_22();
		if (!this._haveGoodCover)
		{
			return this.method_23();
		}
		if (this.IsEverybodyRun())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "isEveryBody", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "isEveryBody", null);
	}

	// Token: 0x060018F5 RID: 6389 RVA: 0x001869CA File Offset: 0x00184BCA
	public BotLogicDecision method_26()
	{
		if (this.BotOwner_0.BotLay.CanShootPos(this.BotOwner_0.Memory.GoalEnemy, true, false))
		{
			return BotLogicDecision.lay;
		}
		return BotLogicDecision.shootFromPlace;
	}

	// Token: 0x060018F6 RID: 6390 RVA: 0x001869F4 File Offset: 0x00184BF4
	[CompilerGenerated]
	public void method_27(CustomNavigationPoint point)
	{
		this.IsCurPosGood = (this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint == point);
		this.Float_11 = -1f;
	}

	// Token: 0x04001187 RID: 4487
	[NonSerialized]
	public const float Float_3 = 6f;

	// Token: 0x04001188 RID: 4488
	[NonSerialized]
	public const float Float_4 = 10000f;

	// Token: 0x04001189 RID: 4489
	[NonSerialized]
	public const float Float_5 = 9f;

	// Token: 0x0400118A RID: 4490
	[NonSerialized]
	public const float Float_6 = 10f;

	// Token: 0x0400118B RID: 4491
	[NonSerialized]
	public const float Float_7 = 2f;

	// Token: 0x0400118C RID: 4492
	[NonSerialized]
	public const float Float_8 = 2f;

	// Token: 0x0400118D RID: 4493
	public bool _haveGoodCover;

	// Token: 0x0400118E RID: 4494
	public bool IAmReady;

	// Token: 0x0400118F RID: 4495
	public bool IsCurPosGood;

	// Token: 0x04001190 RID: 4496
	[NonSerialized]
	public float Float_9;

	// Token: 0x04001191 RID: 4497
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04001192 RID: 4498
	[NonSerialized]
	public float Float_10;

	// Token: 0x04001193 RID: 4499
	[NonSerialized]
	public float Float_11;

	// Token: 0x04001194 RID: 4500
	[NonSerialized]
	public float Float_12;
}
