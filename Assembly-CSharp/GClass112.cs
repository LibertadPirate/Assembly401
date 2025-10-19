using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x0200032C RID: 812
public class GClass112 : GClass108
{
	// Token: 0x170004B7 RID: 1207
	// (get) Token: 0x0600192E RID: 6446 RVA: 0x00186D10 File Offset: 0x00184F10
	// (set) Token: 0x0600192F RID: 6447 RVA: 0x00186D18 File Offset: 0x00184F18
	public bool HaveCoverToShoot { get; set; }

	// Token: 0x170004B8 RID: 1208
	// (get) Token: 0x06001930 RID: 6448 RVA: 0x00186D21 File Offset: 0x00184F21
	// (set) Token: 0x06001931 RID: 6449 RVA: 0x00186D29 File Offset: 0x00184F29
	public CustomNavigationPoint _coverInMiddle { get; set; }

	// Token: 0x170004B9 RID: 1209
	// (get) Token: 0x06001932 RID: 6450 RVA: 0x00186D32 File Offset: 0x00184F32
	// (set) Token: 0x06001933 RID: 6451 RVA: 0x00186D3A File Offset: 0x00184F3A
	public CustomNavigationPoint _coverForAttack { get; set; }

	// Token: 0x06001934 RID: 6452 RVA: 0x002D25F0 File Offset: 0x002D07F0
	public GClass112(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass453_0 = new GClass453<GClass441>(bot);
	}

	// Token: 0x06001935 RID: 6453 RVA: 0x00186D43 File Offset: 0x00184F43
	public override string Name()
	{
		return "SecurityKln";
	}

	// Token: 0x06001936 RID: 6454 RVA: 0x002D26C8 File Offset: 0x002D08C8
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.Gclass453_0.BossLogic.SecutiryMovingClose)
		{
			this.method_18();
			BotLogicDecision botLogicDecision;
			if (this.Gclass453_0.BossLogic.DistanceToEnemy > 20f)
			{
				botLogicDecision = this.Gclass1881_0.Random();
			}
			else if (this._coverInMiddle != this.BotOwner_0.Memory.CurCustomCoverPoint)
			{
				botLogicDecision = this.Gclass1881_1.Random();
			}
			else
			{
				botLogicDecision = this.Gclass1881_2.Random();
			}
			if (botLogicDecision == BotLogicDecision.runToEnemy && goalEnemy.IsVisible)
			{
				return base.method_15("jf1");
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(botLogicDecision, "rnd", null);
		}
		else if (this.Gclass453_0.BossLogic.AssaultCanKill)
		{
			if (goalEnemy.IsVisible)
			{
				return base.method_15("jf2");
			}
			this.method_16();
			if (this._coverForAttack != null && this._coverForAttack.IsFreeById(this.BotOwner_0.Id) && !this.BotOwner_0.Memory.IsInCover)
			{
				this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this._coverForAttack, true);
				if (GClass856.IsTrue100(40f) && goalEnemy.Distance > (this._coverForAttack.Position - this.BotOwner_0.Position).magnitude)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "a56TC", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "accRTC", null);
			}
			else
			{
				if (GClass856.IsTrue100(50f))
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "spr1", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToEnemy, "spr2", null);
			}
		}
		else
		{
			if ((this.BotOwner_0.Medecine.FirstAid.Have2Do || this.BotOwner_0.Medecine.SurgicalKit.HaveWork) && this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal", null);
			}
			return base.method_13();
		}
	}

	// Token: 0x06001937 RID: 6455 RVA: 0x002D28E4 File Offset: 0x002D0AE4
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && (!goalEnemy.IsVisible || !goalEnemy.CanShoot))
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("endNN", true);
	}

	// Token: 0x06001938 RID: 6456 RVA: 0x002D2928 File Offset: 0x002D0B28
	public override AICoreActionEndStruct EndDogFight()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		if (!goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("!visible", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001939 RID: 6457 RVA: 0x002D2970 File Offset: 0x002D0B70
	public void method_16()
	{
		if (this.Float_7 > Time.time)
		{
			return;
		}
		float num = Time.time - this.BotOwner_0.Memory.ComeToCoverTime;
		if (this.BotOwner_0.Memory.IsInCover && num < 1f)
		{
			return;
		}
		CoverSearchData coverSearchData = this.method_17();
		coverSearchData.UseSelfFindPoint = false;
		this.Float_7 = 3f + Time.time;
		this._coverForAttack = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, false);
		if (this._coverForAttack != null && (!this._coverForAttack.IsFreeById(this.BotOwner_0.Id) || this._coverForAttack.IsSpotted))
		{
			this._coverForAttack = null;
		}
	}

	// Token: 0x0600193A RID: 6458 RVA: 0x002D2A30 File Offset: 0x002D0C30
	public CoverSearchData method_17()
	{
		int num = 75;
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		Vector3 centerPos = (shootPointClass != null) ? ((shootPointClass.Point + this.BotOwner_0.Position) * 0.5f) : this.BotOwner_0.Position;
		int num2 = num * num;
		return new CoverSearchData(centerPos, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, (float)num2, 0f, CoverSearchType.distToBot, shootPointClass, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(-1f), PointsArrayType.byShootType, true, null, null, "Default")
		{
			PlaceInfo = this.Gclass453_0.BossLogic.AreaId
		};
	}

	// Token: 0x0600193B RID: 6459 RVA: 0x002D2AEC File Offset: 0x002D0CEC
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.Gclass453_0.BossLogic.AssaultCanKill)
		{
			if (this._coverForAttack != null && (!this._coverForAttack.IsFreeById(this.BotOwner_0.Id) || this._coverForAttack.IsSpotted))
			{
				this._coverForAttack = null;
			}
			if (this._coverForAttack != null)
			{
				return this._coverForAttack;
			}
		}
		if (this._coverInMiddle != null && (!this._coverInMiddle.IsFreeById(this.BotOwner_0.Id) || this._coverInMiddle.IsSpotted))
		{
			this._coverInMiddle = null;
		}
		if (this._coverInMiddle != null)
		{
			return this._coverInMiddle;
		}
		data.CenterPos = this.method_20();
		CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(data.CenterPos, new Func<GroupPoint, bool>(this.method_21), false, 1000);
		if (closestPoint != null)
		{
			return closestPoint;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x0600193C RID: 6460 RVA: 0x00186D4A File Offset: 0x00184F4A
	public override bool ShallUseNow()
	{
		this.Gclass453_0.FindBoss(null);
		return this.BotOwner_0.Memory.HaveEnemy && this.Gclass453_0.HaveLogic();
	}

	// Token: 0x0600193D RID: 6461 RVA: 0x002D2BD4 File Offset: 0x002D0DD4
	public void method_18()
	{
		if (this.Float_8 < Time.time)
		{
			if (!this.BotOwner_0.BotFollower.HaveBoss)
			{
				return;
			}
			if (this._coverInMiddle != null && (!this._coverInMiddle.IsFreeById(this.BotOwner_0.Id) || this._coverInMiddle.IsSpotted))
			{
				this._coverInMiddle = null;
			}
			CoverSearchData data = this.method_19();
			this.Float_8 = 3f + Time.time;
			CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
			if (this.BotOwner_0.Memory.CurCustomCoverPoint == null)
			{
				this._coverInMiddle = coverPointMain;
				return;
			}
			if (coverPointMain != null)
			{
				Vector3 positionOrTargetCover = this.BotOwner_0.BotFollower.BossToFollow.PositionOrTargetCover;
				float sqrMagnitude = (this.BotOwner_0.Memory.CurCustomCoverPoint.Position - positionOrTargetCover).sqrMagnitude;
				if ((coverPointMain.Position - positionOrTargetCover).sqrMagnitude < sqrMagnitude)
				{
					this._coverInMiddle = coverPointMain;
				}
			}
		}
	}

	// Token: 0x0600193E RID: 6462 RVA: 0x002D2CE0 File Offset: 0x002D0EE0
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		if (!goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("!Cs", true);
		}
		if (!goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("!Vs", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600193F RID: 6463 RVA: 0x002D2D3C File Offset: 0x002D0F3C
	public CoverSearchData method_19()
	{
		ShootPointClass shoot2point = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		return new CoverSearchData(this.method_20(), this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, 5625f, 0f, CoverSearchType.distToToCenter, shoot2point, null, null, ECheckSHootHide.hide, new CoverSearchDefenceDataClass(-1f), PointsArrayType.byShootType, true, null, null, "Default")
		{
			PlaceInfo = this.Gclass453_0.BossLogic.AreaId
		};
	}

	// Token: 0x06001940 RID: 6464 RVA: 0x002D2DC8 File Offset: 0x002D0FC8
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		if (base.method_14())
		{
			this.Float_4 = Time.time;
			return new AICoreActionEndStruct("CvrNtFnd", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001941 RID: 6465 RVA: 0x00186D77 File Offset: 0x00184F77
	public override void OnActivate()
	{
		this.Gclass453_0.FindBoss(null);
		base.OnActivate();
	}

	// Token: 0x06001942 RID: 6466 RVA: 0x00186D8B File Offset: 0x00184F8B
	public override AICoreActionEndStruct EndSuppressFire()
	{
		if (!this.Gclass453_0.BossLogic.SecutiryMovingClose)
		{
			return new AICoreActionEndStruct("stp", true);
		}
		return base.EndSuppressFire();
	}

	// Token: 0x06001943 RID: 6467 RVA: 0x002D2E18 File Offset: 0x002D1018
	public override AICoreActionEndStruct EndHoldPosition()
	{
		this.method_18();
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (!this.BotOwner_0.Memory.CurCustomCoverPoint.IsFreeById(this.BotOwner_0.Id))
		{
			return new AICoreActionEndStruct("notFree", true);
		}
		if (this._coverInMiddle != null && this._coverInMiddle != this.BotOwner_0.Memory.CurCustomCoverPoint)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this._coverInMiddle, true);
			return new AICoreActionEndStruct("haveCOver", true);
		}
		if (this.Gclass453_0.BossLogic.SecutiryMovingClose)
		{
			return new AICoreActionEndStruct("SMC1", true);
		}
		if (this.Gclass453_0.BossLogic.AssaultCanKill)
		{
			return new AICoreActionEndStruct("ACC1", true);
		}
		if (goalEnemy != null && goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("CanShoot", true);
		}
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do && !this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("ShallHeal", true);
	}

	// Token: 0x06001944 RID: 6468 RVA: 0x002D2F88 File Offset: 0x002D1188
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001945 RID: 6469 RVA: 0x002D2F9C File Offset: 0x002D119C
	public Vector3 method_20()
	{
		Vector3 result;
		if (this.BotOwner_0.BotFollower.HaveBoss)
		{
			result = this.BotOwner_0.BotFollower.BossToFollow.PositionOrTargetCover;
		}
		else
		{
			result = this.BotOwner_0.Position;
		}
		return result;
	}

	// Token: 0x06001946 RID: 6470 RVA: 0x00186DB1 File Offset: 0x00184FB1
	public override void Dispose()
	{
		this.Gclass453_0.Dispose();
		base.Dispose();
	}

	// Token: 0x06001947 RID: 6471 RVA: 0x002D2FE0 File Offset: 0x002D11E0
	[CompilerGenerated]
	public bool method_21(GroupPoint point)
	{
		return !point.IsSpotted && point.IsFreeById(this.BotOwner_0.Id) && (this.Gclass453_0.BossLogic.AreaId == null || point.PlaceId == this.Gclass453_0.BossLogic.AreaId.Value);
	}

	// Token: 0x040011AE RID: 4526
	[NonSerialized]
	public GClass453<GClass441> Gclass453_0;

	// Token: 0x040011AF RID: 4527
	[NonSerialized]
	public float Float_6;

	// Token: 0x040011B0 RID: 4528
	[NonSerialized]
	public float Float_7;

	// Token: 0x040011B1 RID: 4529
	[NonSerialized]
	public float Float_8;

	// Token: 0x040011B2 RID: 4530
	[NonSerialized]
	public GClass1881<BotLogicDecision> Gclass1881_0 = new GClass1881<BotLogicDecision>(new KeyValuePair<BotLogicDecision, float>[]
	{
		new KeyValuePair<BotLogicDecision, float>(BotLogicDecision.suppressFire, 1f),
		new KeyValuePair<BotLogicDecision, float>(BotLogicDecision.attackMovingWithSuppress, 1f)
	});

	// Token: 0x040011B3 RID: 4531
	[NonSerialized]
	public GClass1881<BotLogicDecision> Gclass1881_1 = new GClass1881<BotLogicDecision>(new KeyValuePair<BotLogicDecision, float>[]
	{
		new KeyValuePair<BotLogicDecision, float>(BotLogicDecision.suppressFire, 1f),
		new KeyValuePair<BotLogicDecision, float>(BotLogicDecision.attackMovingWithSuppress, 1f),
		new KeyValuePair<BotLogicDecision, float>(BotLogicDecision.runToEnemy, 1f)
	});

	// Token: 0x040011B4 RID: 4532
	[NonSerialized]
	public GClass1881<BotLogicDecision> Gclass1881_2 = new GClass1881<BotLogicDecision>(new KeyValuePair<BotLogicDecision, float>[]
	{
		new KeyValuePair<BotLogicDecision, float>(BotLogicDecision.suppressFire, 1f),
		new KeyValuePair<BotLogicDecision, float>(BotLogicDecision.runToEnemy, 1f)
	});

	// Token: 0x040011B5 RID: 4533
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040011B6 RID: 4534
	[CompilerGenerated]
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x040011B7 RID: 4535
	[CompilerGenerated]
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_1;
}
