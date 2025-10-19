using System;
using EFT;
using UnityEngine;

// Token: 0x02000347 RID: 839
public class GClass135 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001A68 RID: 6760 RVA: 0x00188047 File Offset: 0x00186247
	public GClass135(BotOwner bot, int priority, bool tryFinGreenFirst, CoverLevel minGreenPointCoverLevel = CoverLevel.Lay, bool usePeriodForceReched = false) : base(bot, priority)
	{
		this.CoverLevel_0 = minGreenPointCoverLevel;
		this.Bool_5 = usePeriodForceReched;
		this.Bool_6 = tryFinGreenFirst;
	}

	// Token: 0x06001A69 RID: 6761 RVA: 0x002D879C File Offset: 0x002D699C
	public void SetCorePosition(Vector3 corePosition)
	{
		if (this.Vector3_0.sqrMagnitude < 0.1f)
		{
			this.Vector3_0 = (this.BotOwner_0.BotFollower.HaveBoss ? this.BotOwner_0.BotFollower.BossToFollow.PositionOrTargetCover : this.BotOwner_0.Position);
		}
		GClass369.DebugDrawArc(this.BotOwner_0.Position, corePosition, 30f, 40f, Color.yellow);
		this.Bool_4 = ((corePosition - this.Vector3_0).sqrMagnitude > 1f);
		this.Vector3_0 = corePosition;
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null)
		{
			float sqrMagnitude = (this.Vector3_0 - this.BotOwner_0.Memory.CurCustomCoverPoint.Position).sqrMagnitude;
			this.Bool_4 = (sqrMagnitude > 100f);
			this.BotOwner_0.Memory.Spotted(false, null, null);
		}
	}

	// Token: 0x06001A6A RID: 6762 RVA: 0x00188073 File Offset: 0x00186273
	public override void ManualUpdate()
	{
		this.BotOwner_0.PatrollingData.TryToTalk(true);
		base.ManualUpdate();
	}

	// Token: 0x06001A6B RID: 6763 RVA: 0x0018808C File Offset: 0x0018628C
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 == null)
		{
			this.CustomNavigationPoint_0 = this.GetPoint();
		}
		return this.CustomNavigationPoint_0;
	}

	// Token: 0x06001A6C RID: 6764 RVA: 0x002D88AC File Offset: 0x002D6AAC
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal", null);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run", null);
		}
		this.method_16();
		if (this.BotOwner_0.Memory.CurCustomCoverPoint == this.CustomNavigationPoint_0 || this.CustomNavigationPoint_0 == null)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "no better", null);
		}
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
		if (this.BotOwner_0.CanSprintPlayer)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "!=", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "CntSprint", null);
	}

	// Token: 0x06001A6D RID: 6765 RVA: 0x001880A8 File Offset: 0x001862A8
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x06001A6E RID: 6766 RVA: 0x002D8974 File Offset: 0x002D6B74
	public override void OnDrawGizmos()
	{
		Gizmos.color = Color.blue;
		Vector3 b = Vector3.up * 0.3f;
		Gizmos.DrawLine(this.Vector3_0 + b, this.BotOwner_0.Position + b);
		if (this.CustomNavigationPoint_0 != null)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawLine(this.CustomNavigationPoint_0.Position + b, this.BotOwner_0.Position + b);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null)
		{
			Gizmos.color = Color.yellow;
			Gizmos.DrawLine(this.BotOwner_0.Memory.CurCustomCoverPoint.Position + b, this.BotOwner_0.Position + b);
		}
	}

	// Token: 0x06001A6F RID: 6767 RVA: 0x001880AB File Offset: 0x001862AB
	public override string Name()
	{
		return "StayAtPos";
	}

	// Token: 0x06001A70 RID: 6768 RVA: 0x002D8A44 File Offset: 0x002D6C44
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionEndStruct("nedHeal", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		if (!this.BotOwner_0.CanSprintPlayer)
		{
			return new AICoreActionEndStruct("CanSprintPl", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionEndStruct("IsSpotted", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A71 RID: 6769 RVA: 0x001880B2 File Offset: 0x001862B2
	public override AICoreActionEndStruct EndAlternativePatrol()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A72 RID: 6770 RVA: 0x001880BA File Offset: 0x001862BA
	public override AICoreActionEndStruct EndSimplePatrol()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A73 RID: 6771 RVA: 0x001880C2 File Offset: 0x001862C2
	public override AICoreActionEndStruct EndFollowerPatrolItem()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A74 RID: 6772 RVA: 0x002D8AE8 File Offset: 0x002D6CE8
	public override AICoreActionEndStruct EndHoldPosition()
	{
		this.method_16();
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionEndStruct("nedHeal", true);
		}
		if (this.IsPointGood(this.BotOwner_0.Memory.CurCustomCoverPoint))
		{
			return this.AICoreActionEndStruct_1;
		}
		if (this.CustomNavigationPoint_0 == this.BotOwner_0.Memory.CurCustomCoverPoint)
		{
			return this.AICoreActionEndStruct_1;
		}
		if (this.PointBetter(this.CustomNavigationPoint_0, this.BotOwner_0.Memory.CurCustomCoverPoint) == this.CustomNavigationPoint_0)
		{
			return new AICoreActionEndStruct("bettePoint", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A75 RID: 6773 RVA: 0x002D8B94 File Offset: 0x002D6D94
	public virtual bool IsPointGood(CustomNavigationPoint cachedPoint)
	{
		return cachedPoint != null && (cachedPoint.Position - this.Vector3_0).sqrMagnitude < this.Float_3;
	}

	// Token: 0x06001A76 RID: 6774 RVA: 0x002D8BC8 File Offset: 0x002D6DC8
	public virtual CustomNavigationPoint PointBetter(CustomNavigationPoint b, CustomNavigationPoint a)
	{
		if (a == null)
		{
			return b;
		}
		if (b == null)
		{
			return a;
		}
		float sqrMagnitude = (a.Position - this.Vector3_0).sqrMagnitude;
		float sqrMagnitude2 = (b.Position - this.Vector3_0).sqrMagnitude;
		if (sqrMagnitude < sqrMagnitude2)
		{
			return a;
		}
		return b;
	}

	// Token: 0x06001A77 RID: 6775 RVA: 0x002D8C18 File Offset: 0x002D6E18
	public virtual CustomNavigationPoint GetPoint()
	{
		if (!this.Bool_4 && this.CustomNavigationPoint_0 != null)
		{
			return this.CustomNavigationPoint_0;
		}
		CustomNavigationPoint customNavigationPoint = this.method_13();
		this.BotOwner_0.Memory.SetCoverPoints(customNavigationPoint, "");
		return customNavigationPoint;
	}

	// Token: 0x06001A78 RID: 6776 RVA: 0x002D8C5C File Offset: 0x002D6E5C
	public CustomNavigationPoint method_13()
	{
		if (this.Vector3_0.sqrMagnitude <= 0.1f)
		{
			try
			{
				this.Vector3_0 = (this.BotOwner_0.BotFollower.HaveBoss ? this.BotOwner_0.BotFollower.BossToFollow.PositionOrTargetCover : this.BotOwner_0.Position);
			}
			catch (Exception)
			{
				this.Vector3_0 = this.BotOwner_0.Position;
			}
		}
		Vector3? vector = this.BotOwner_0.Covers.ClosestFriendCoverPoint(this.Vector3_0);
		float minDistToFriend = this.BotOwner_0.Settings.FileSettings.Cover.CHECK_CLOSEST_FRIEND_DIST * this.BotOwner_0.Settings.FileSettings.Cover.CHECK_CLOSEST_FRIEND_DIST;
		CoverPointMaster.GStruct10? friendClose = null;
		if (vector != null)
		{
			friendClose = new CoverPointMaster.GStruct10?(new CoverPointMaster.GStruct10
			{
				MinDistToFriend = minDistToFriend,
				CoverPos = vector.Value
			});
		}
		if (this.Bool_6)
		{
			CustomNavigationPoint result;
			if (this.method_15(friendClose, out result))
			{
				return result;
			}
			CustomNavigationPoint result2;
			if (this.method_14(out result2))
			{
				return result2;
			}
		}
		else
		{
			CustomNavigationPoint result3;
			if (this.method_14(out result3))
			{
				return result3;
			}
			CustomNavigationPoint result4;
			if (this.method_15(friendClose, out result4))
			{
				return result4;
			}
		}
		return this.BotOwner_0.BotsGroup.CoverPointMaster.GetFreeClosePoint(this.Vector3_0, this.BotOwner_0.Covers, -1f);
	}

	// Token: 0x06001A79 RID: 6777 RVA: 0x002D8DCC File Offset: 0x002D6FCC
	public bool method_14(out CustomNavigationPoint cachedPoint)
	{
		CustomNavigationPoint customNavigationPoint = this.BotOwner_0.Covers.FindHidePoint(this.Vector3_0, 50f, null, false, null, false);
		if (customNavigationPoint != null)
		{
			cachedPoint = customNavigationPoint;
			return true;
		}
		CoverSearchData coverSearchData = new CoverSearchData(this.Vector3_0, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, 30f, 0f, CoverSearchType.distToToCenter, null, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(-1f), PointsArrayType.byShootType, false, null, null, "Default");
		coverSearchData.ArrayType = PointsArrayType.both;
		coverSearchData.UseSelfFindPoint = false;
		CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, true);
		if (this.CustomNavigationPoint_0 == null && coverPointMain != null)
		{
			this.CustomNavigationPoint_0 = coverPointMain;
			cachedPoint = this.CustomNavigationPoint_0;
			return true;
		}
		CustomNavigationPoint customNavigationPoint2 = this.PointBetter(this.CustomNavigationPoint_0, coverPointMain);
		if (customNavigationPoint2 != null)
		{
			cachedPoint = customNavigationPoint2;
			return true;
		}
		CustomNavigationPoint freeClosePoint = this.BotOwner_0.BotsGroup.CoverPointMaster.GetFreeClosePoint(this.Vector3_0, this.BotOwner_0.Covers, -1f);
		cachedPoint = freeClosePoint;
		return cachedPoint != null;
	}

	// Token: 0x06001A7A RID: 6778 RVA: 0x002D8F00 File Offset: 0x002D7100
	public bool method_15(CoverPointMaster.GStruct10? friendClose, out CustomNavigationPoint point)
	{
		if (this.Bool_6)
		{
			float num;
			CustomNavigationPoint customNavigationPoint = this.BotOwner_0.BotsGroup.CoverPointMaster.ClosestGreenPoint(this.Vector3_0, this.BotOwner_0, friendClose, null, this.CoverLevel_0, out num);
			if (customNavigationPoint != null && num < 900f)
			{
				point = customNavigationPoint;
				return true;
			}
		}
		point = null;
		return false;
	}

	// Token: 0x06001A7B RID: 6779 RVA: 0x002D8F60 File Offset: 0x002D7160
	public void method_16()
	{
		if (this.Bool_5 && this.Float_5 < Time.time)
		{
			this.Float_5 = Time.time + 10f;
			this.Bool_4 = true;
		}
		if (this.Float_4 < Time.time)
		{
			this.Float_4 = Time.time + 1f;
			this.CustomNavigationPoint_0 = this.GetPoint();
		}
	}

	// Token: 0x0400123A RID: 4666
	public const float SDIST_TREE_CLOSE = 900f;

	// Token: 0x0400123B RID: 4667
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400123C RID: 4668
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x0400123D RID: 4669
	[NonSerialized]
	public float Float_3 = 400f;

	// Token: 0x0400123E RID: 4670
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400123F RID: 4671
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04001240 RID: 4672
	[NonSerialized]
	public float Float_4;

	// Token: 0x04001241 RID: 4673
	[NonSerialized]
	public float Float_5;

	// Token: 0x04001242 RID: 4674
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x04001243 RID: 4675
	[NonSerialized]
	public CoverLevel CoverLevel_0;
}
