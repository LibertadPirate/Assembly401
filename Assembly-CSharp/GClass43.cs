using System;
using EFT;
using UnityEngine;

// Token: 0x020002DF RID: 735
public class GClass43 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004A8 RID: 1192
	// (get) Token: 0x0600159E RID: 5534 RVA: 0x002BFF84 File Offset: 0x002BE184
	public virtual Vector3? TargetPosition
	{
		get
		{
			if (this.BotOwner_0.Memory.GoalEnemy != null)
			{
				return new Vector3?(this.BotOwner_0.Memory.GoalEnemy.EnemyLastPositionReal);
			}
			if (this.BotOwner_0.Memory.LastEnemy != null)
			{
				return new Vector3?(this.BotOwner_0.Memory.LastEnemy.EnemyLastPositionReal);
			}
			return null;
		}
	}

	// Token: 0x170004A9 RID: 1193
	// (get) Token: 0x0600159F RID: 5535 RVA: 0x002BFFF4 File Offset: 0x002BE1F4
	public virtual int TargetEnvironmentId
	{
		get
		{
			if (this.BotOwner_0.Memory.GoalEnemy != null)
			{
				return this.BotOwner_0.Memory.GoalEnemy.Person.AIData.EnvironmentId;
			}
			if (this.BotOwner_0.Memory.LastEnemy != null)
			{
				return this.BotOwner_0.Memory.LastEnemy.Person.AIData.EnvironmentId;
			}
			return 0;
		}
	}

	// Token: 0x060015A0 RID: 5536 RVA: 0x00184424 File Offset: 0x00182624
	public GClass43(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060015A1 RID: 5537 RVA: 0x002C0068 File Offset: 0x002BE268
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null)
		{
			AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
			if (aicoreActionResultStruct != null)
			{
				return aicoreActionResultStruct.Value;
			}
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "shotNow", null);
			}
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run", null);
		}
		if (this.method_17())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hold1", null);
		}
		this.HoldFor(5f);
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hold2", null);
	}

	// Token: 0x060015A2 RID: 5538 RVA: 0x002C010C File Offset: 0x002BE30C
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		data = this.method_14();
		CustomNavigationPoint customNavigationPoint = p(data);
		if (customNavigationPoint != null)
		{
			int environmentId = customNavigationPoint.EnvironmentId;
			int? environmentId2 = data.EnvironmentId;
			if (environmentId == environmentId2.GetValueOrDefault() & environmentId2 != null)
			{
				this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(customNavigationPoint, true);
				return customNavigationPoint;
			}
		}
		Vector3 trg = (this.TargetPosition != null) ? this.TargetPosition.Value : this.BotOwner_0.Position;
		CustomNavigationPoint customNavigationPoint2 = this.BotOwner_0.Covers.FindClosestPoint(data.CenterPos, 3f, trg, false, new Func<GroupPoint, bool>(this.method_15), false);
		if (customNavigationPoint2 != null)
		{
			int environmentId3 = customNavigationPoint2.EnvironmentId;
			int? environmentId2 = data.EnvironmentId;
			if (!(environmentId3 == environmentId2.GetValueOrDefault() & environmentId2 != null))
			{
				Debug.LogError(string.Format("WRONG closets.EnvironmentId:{0}", customNavigationPoint2.EnvironmentId));
			}
		}
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(customNavigationPoint2, true);
		return customNavigationPoint2;
	}

	// Token: 0x060015A3 RID: 5539 RVA: 0x002C0218 File Offset: 0x002BE418
	public override bool ShallUseNow()
	{
		return (this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.Memory.GoalEnemy.Person.AIData.EnvironmentId > 0 && Time.time - this.BotOwner_0.Memory.GoalEnemy.GroupInfo.EnemyLastSeenTimeReal < 900f) || (this.BotOwner_0.Memory.LastEnemy != null && this.BotOwner_0.Memory.LastEnemy.Person.AIData.EnvironmentId > 0 && Time.time - this.BotOwner_0.Memory.LastEnemy.GroupInfo.EnemyLastSeenTimeReal < 900f);
	}

	// Token: 0x060015A4 RID: 5540 RVA: 0x0018442E File Offset: 0x0018262E
	public override string Name()
	{
		return "Enemy Building";
	}

	// Token: 0x060015A5 RID: 5541 RVA: 0x002C02E0 File Offset: 0x002BE4E0
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("cantShoot", true);
	}

	// Token: 0x060015A6 RID: 5542 RVA: 0x00184435 File Offset: 0x00182635
	public override AICoreActionEndStruct EndSuppressGrenade()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015A7 RID: 5543 RVA: 0x0018443D File Offset: 0x0018263D
	public override void ManualUpdate()
	{
		this.method_13();
		this.BotOwner_0.AssaultBuildingData.PeriodCheckStart();
		base.ManualUpdate();
	}

	// Token: 0x060015A8 RID: 5544 RVA: 0x0018445B File Offset: 0x0018265B
	public override AICoreActionEndStruct EndAttackMoving()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015A9 RID: 5545 RVA: 0x002C0320 File Offset: 0x002BE520
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.Memory.CurCustomCoverPoint == null || this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionEndStruct("null or spotted", true);
		}
		if (Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 25f && this.method_16())
		{
			this.BotOwner_0.Memory.CheckIsInCover2();
			return new AICoreActionEndStruct("better", true);
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHol", true);
		}
		if (!this.BotOwner_0.Memory.CurCustomCoverPoint.IsFreeById(this.BotOwner_0.Id))
		{
			return new AICoreActionEndStruct("notMy", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (goalEnemy != null && goalEnemy.IsVisible)
		{
			if (goalEnemy.CanShoot)
			{
				return new AICoreActionEndStruct("CanShoot", true);
			}
			string text;
			if (base.method_6(out text))
			{
				return new AICoreActionEndStruct("sfc5", true);
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x00184463 File Offset: 0x00182663
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		return new AICoreActionEndStruct("end", true);
	}

	// Token: 0x060015AB RID: 5547 RVA: 0x00184470 File Offset: 0x00182670
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		return new AICoreActionEndStruct("end", true);
	}

	// Token: 0x060015AC RID: 5548 RVA: 0x0018447D File Offset: 0x0018267D
	public override AICoreActionEndStruct EndGoToPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015AD RID: 5549 RVA: 0x002C0458 File Offset: 0x002BE658
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		if (base.method_3())
		{
			return new AICoreActionEndStruct("StartD", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionEndStruct("IsSpotted", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060015AE RID: 5550 RVA: 0x00184485 File Offset: 0x00182685
	public override AICoreActionEndStruct EndRunToEnemyZigZag()
	{
		return new AICoreActionEndStruct("end", true);
	}

	// Token: 0x060015AF RID: 5551 RVA: 0x002C04D4 File Offset: 0x002BE6D4
	public void method_13()
	{
		if (this.Float_4 > Time.time)
		{
			return;
		}
		this.Float_4 = Time.time + 5f;
		Vector3? targetPosition = this.TargetPosition;
		if (this.BotOwner_0.BotRequestController.GetRequestsCount<GClass601>() > 0)
		{
			return;
		}
		if (targetPosition != null)
		{
			int targetEnvironmentId = this.TargetEnvironmentId;
			BotZoneEntrance closest = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.EntranceInfo.GetClosest(targetPosition.Value, targetEnvironmentId);
			if (closest == null)
			{
				return;
			}
			GClass601 gclass;
			this.BotOwner_0.BotRequestController.TryActivateThrowGrenadeRequest(closest.PointOutSide, null, out gclass);
			this.Float_4 = Time.time + 25f;
		}
	}

	// Token: 0x060015B0 RID: 5552 RVA: 0x002C0590 File Offset: 0x002BE790
	public CoverSearchData method_14()
	{
		Vector3 vector = this.TargetPosition ?? this.BotOwner_0.Position;
		int targetEnvironmentId = this.TargetEnvironmentId;
		if (targetEnvironmentId > 0)
		{
			BotZoneEntrance closest = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.EntranceInfo.GetClosest(vector, targetEnvironmentId);
			Vector3 vector2 = (closest != null) ? closest.PointOutSide : vector;
			return new CoverSearchData(vector2, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, 50f, 64f, CoverSearchType.distToToCenter, new ShootPointClass(vector2, 1f), null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, true, null, null, "Default")
			{
				MinSDistToCarePos = 16f,
				CarePositions = 
				{
					vector2
				},
				EnvironmentId = new int?(0)
			};
		}
		CoverSearchData coverSearchData;
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			Vector3 partToShoot = this.BotOwner_0.Memory.GoalEnemy.GetPartToShoot();
			coverSearchData = new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, 50f, 64f, CoverSearchType.distToToCenter, new ShootPointClass(partToShoot, 1f), null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, true, null, null, "Default");
		}
		else
		{
			coverSearchData = new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, 50f, 64f, CoverSearchType.distToBot, null, null, null, ECheckSHootHide.hide, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, true, null, null, "Default");
		}
		coverSearchData.MinSDistToCarePos = 16f;
		coverSearchData.EnvironmentId = new int?(0);
		return coverSearchData;
	}

	// Token: 0x060015B1 RID: 5553 RVA: 0x00184492 File Offset: 0x00182692
	public bool method_15(GroupPoint point)
	{
		return point.IdEnvironment == 0;
	}

	// Token: 0x060015B2 RID: 5554 RVA: 0x002C07A4 File Offset: 0x002BE9A4
	public bool method_16()
	{
		if (this.Float_3 > Time.time)
		{
			return false;
		}
		this.Float_3 = Time.time + 2f;
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			return false;
		}
		CoverSearchData data = this.method_14();
		CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
		if (coverPointMain != this.BotOwner_0.Memory.CurCustomCoverPoint)
		{
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(coverPointMain, true);
			return true;
		}
		return false;
	}

	// Token: 0x060015B3 RID: 5555 RVA: 0x002C0834 File Offset: 0x002BEA34
	public bool method_17()
	{
		CustomNavigationPoint curCustomCoverPoint = this.BotOwner_0.Memory.CurCustomCoverPoint;
		if (curCustomCoverPoint != null && curCustomCoverPoint.EnvironmentId <= 0 && !curCustomCoverPoint.IsSpotted && curCustomCoverPoint.IsFreeById(this.BotOwner_0.Id))
		{
			return true;
		}
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(null, true);
		this.method_16();
		return false;
	}

	// Token: 0x04001034 RID: 4148
	public const float PERIOD_NO_VISION = 1f;

	// Token: 0x04001035 RID: 4149
	public const float WAIT_PERIOD_SEC = 900f;

	// Token: 0x04001036 RID: 4150
	[NonSerialized]
	public const bool Bool_4 = true;

	// Token: 0x04001037 RID: 4151
	[NonSerialized]
	public float Float_3;

	// Token: 0x04001038 RID: 4152
	[NonSerialized]
	public float Float_4;
}
