using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x0200032D RID: 813
public class GClass107 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001948 RID: 6472 RVA: 0x00186DC4 File Offset: 0x00184FC4
	public GClass107(BotOwner bot, int priority, bool secutiry) : base(bot, priority)
	{
		this.Bool_4 = secutiry;
		this.Gclass453_0 = new GClass453<GClass441>(bot);
		this.Gclass453_0.FindBoss(new Action(this.method_15));
	}

	// Token: 0x06001949 RID: 6473 RVA: 0x00186E03 File Offset: 0x00185003
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (!this.Bool_4)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "rn", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "go", null);
	}

	// Token: 0x0600194A RID: 6474 RVA: 0x002D3048 File Offset: 0x002D1248
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 != null && (!this.CustomNavigationPoint_0.IsFreeById(this.BotOwner_0.Id) || this.CustomNavigationPoint_0.IsSpotted))
		{
			this.CustomNavigationPoint_0 = null;
		}
		if (this.CustomNavigationPoint_0 != null)
		{
			return this.CustomNavigationPoint_0;
		}
		Vector3 b = GClass856.GreateRandom(this.Float_4) * this.Vector3_0;
		data.CenterPos = this.method_17() + b;
		CustomNavigationPoint freeClosePoint = this.BotOwner_0.BotsGroup.CoverPointMaster.GetFreeClosePoint(data.CenterPos, this.BotOwner_0.Covers, 1f);
		if (freeClosePoint != null)
		{
			return freeClosePoint;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x0600194B RID: 6475 RVA: 0x00186E3A File Offset: 0x0018503A
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.BotFollower.HaveBoss;
	}

	// Token: 0x0600194C RID: 6476 RVA: 0x00186E4C File Offset: 0x0018504C
	public override string Name()
	{
		return "ksPartol";
	}

	// Token: 0x0600194D RID: 6477 RVA: 0x002D30FC File Offset: 0x002D12FC
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("!InCover", true);
		}
		if (!this.BotOwner_0.Memory.CurCustomCoverPoint.IsFreeById(this.BotOwner_0.Id))
		{
			return new AICoreActionEndStruct("notFree", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600194E RID: 6478 RVA: 0x002D315C File Offset: 0x002D135C
	public void method_13(PatrolPointContainer obj)
	{
		GClass107.Class220 @class = new GClass107.Class220();
		@class.gclass107_0 = this;
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + 60f;
			this.Vector3_0 = GClass855.Rotate90(this.Vector3_0, GClass856.IsTrue100(50f) ? GClass855.SideTurn.right : GClass855.SideTurn.left);
		}
		if (!this.BotOwner_0.BotFollower.HaveBoss)
		{
			return;
		}
		this.CustomNavigationPoint_0 = null;
		CoverSearchData coverSearchData = this.method_14(obj);
		this.Float_3 = 3f + Time.time;
		Vector3 b = GClass856.GreateRandom(this.Float_4) * this.Vector3_0;
		BotOwner botOwner = null;
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner2 = this.BotOwner_0.BotsGroup.Member(i);
			if (botOwner2.Id != this.BotOwner_0.Id && botOwner2.Profile.Info.Settings.Role == WildSpawnType.followerKolontaySecurity)
			{
				botOwner = botOwner2;
				IL_100:
				@class.otherTrg = null;
				if (botOwner != null)
				{
					@class.otherTrg = (botOwner.Mover.HasPathAndNoComplete ? botOwner.Mover.TargetPoint : new Vector3?(this.BotOwner_0.Position));
				}
				this.CustomNavigationPoint_0 = this.BotOwner_0.Covers.GetClosestPoint(coverSearchData.CenterPos + b, new Func<GroupPoint, bool>(@class.method_0), false, 1000);
				if (this.CustomNavigationPoint_0 != null)
				{
					this.BotOwner_0.Memory.Spotted(false, null, null);
					this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
				}
				return;
			}
		}
		goto IL_100;
	}

	// Token: 0x0600194F RID: 6479 RVA: 0x002D332C File Offset: 0x002D152C
	public CoverSearchData method_14(PatrolPointContainer obj)
	{
		int num = 75;
		Vector3 b = GClass856.GreateRandom(this.Float_4) * this.Vector3_0;
		Vector3 centerPos = ((obj != null) ? obj.Position : this.method_17()) + b;
		int num2 = num * num;
		return new CoverSearchData(centerPos, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, (float)num2, 0f, CoverSearchType.distToToCenter, null, null, null, ECheckSHootHide.hide, new CoverSearchDefenceDataClass(-1f), PointsArrayType.byShootType, true, null, null, "Default")
		{
			PlaceInfo = this.Gclass453_0.BossLogic.AreaId
		};
	}

	// Token: 0x06001950 RID: 6480 RVA: 0x002D33D8 File Offset: 0x002D15D8
	public void method_15()
	{
		this.Gclass453_0.BossLogic.OnPatrolChanged += this.method_16;
		this.Float_4 = (this.Bool_4 ? 6f : 30f);
		this.Vector3_0 = this.Gclass453_0.BossLogic.GetOffset();
		this.method_13(null);
		this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 3f, new Action(this.method_18));
	}

	// Token: 0x06001951 RID: 6481 RVA: 0x00186E53 File Offset: 0x00185053
	public void method_16(PatrolPointContainer obj)
	{
		this.PatrolPointContainer_0 = obj;
		this.method_13(obj);
	}

	// Token: 0x06001952 RID: 6482 RVA: 0x002D3460 File Offset: 0x002D1660
	public Vector3 method_17()
	{
		Vector3 result;
		if (this.BotOwner_0.BotFollower.HaveBoss)
		{
			if (this.Gclass453_0.BossLogic.LastPatrol != null)
			{
				return this.Gclass453_0.BossLogic.LastPatrol.Position;
			}
			result = this.BotOwner_0.BotFollower.BossToFollow.PositionOrTargetCover;
		}
		else
		{
			result = this.BotOwner_0.Position;
		}
		return result;
	}

	// Token: 0x06001953 RID: 6483 RVA: 0x00186E63 File Offset: 0x00185063
	public override void Dispose()
	{
		if (this.Gclass453_0 != null && this.Gclass453_0.BossLogic != null)
		{
			this.Gclass453_0.BossLogic.OnPatrolChanged -= this.method_16;
		}
		base.Dispose();
	}

	// Token: 0x06001954 RID: 6484 RVA: 0x00186E9C File Offset: 0x0018509C
	[CompilerGenerated]
	public void method_18()
	{
		this.method_13(this.Gclass453_0.BossLogic.LastPatrol);
	}

	// Token: 0x040011B8 RID: 4536
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040011B9 RID: 4537
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040011BA RID: 4538
	[NonSerialized]
	public GClass453<GClass441> Gclass453_0;

	// Token: 0x040011BB RID: 4539
	[NonSerialized]
	public PatrolPointContainer PatrolPointContainer_0;

	// Token: 0x040011BC RID: 4540
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x040011BD RID: 4541
	[NonSerialized]
	public float Float_3;

	// Token: 0x040011BE RID: 4542
	[NonSerialized]
	public float Float_4;

	// Token: 0x040011BF RID: 4543
	[NonSerialized]
	public float Float_5 = 225f;

	// Token: 0x0200229A RID: 8858
	[CompilerGenerated]
	public class Class220
	{
		// Token: 0x06010EA7 RID: 69287 RVA: 0x006459DC File Offset: 0x00643BDC
		public bool method_0(GroupPoint point)
		{
			return !point.IsSpotted && point.IsFreeById(this.gclass107_0.BotOwner_0.Id) && (this.gclass107_0.Gclass453_0.BossLogic.AreaId == null || point.PlaceId == this.gclass107_0.Gclass453_0.BossLogic.AreaId.Value) && (this.otherTrg == null || (point.Position - this.otherTrg.Value).sqrMagnitude >= this.gclass107_0.Float_5);
		}

		// Token: 0x0400D12A RID: 53546
		public GClass107 gclass107_0;

		// Token: 0x0400D12B RID: 53547
		public Vector3? otherTrg;
	}
}
