using System;
using EFT;
using UnityEngine;

// Token: 0x02000485 RID: 1157
public class Class280 : BotRequest
{
	// Token: 0x17000693 RID: 1683
	// (get) Token: 0x06002696 RID: 9878 RVA: 0x00190593 File Offset: 0x0018E793
	public override EBotRequestMode RequestMode
	{
		get
		{
			return EBotRequestMode.Fight;
		}
	}

	// Token: 0x06002697 RID: 9879 RVA: 0x0030DDE8 File Offset: 0x0030BFE8
	public Class280(Player requester, Vector3? nearestPoint, float period = 0f) : base(requester, BotRequestType.getInCover)
	{
		this.Nullable_0 = nearestPoint;
		if (this.Nullable_0 != null)
		{
			GClass369.DebugDrawArc(requester.Position, this.Nullable_0.Value, 5f, 5f, Color.yellow);
		}
		if (period > 0f)
		{
			this.Float_1 = Time.time + period;
		}
	}

	// Token: 0x06002698 RID: 9880 RVA: 0x00190596 File Offset: 0x0018E796
	public override bool CanRequest(BotOwner requester)
	{
		return requester.Memory.GoalEnemy == null || Time.time - requester.Memory.GoalEnemy.PersonalLastSeenTime >= 5f;
	}

	// Token: 0x06002699 RID: 9881 RVA: 0x0030DE58 File Offset: 0x0030C058
	public void method_0()
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = 3f + Time.time;
			this.CustomNavigationPoint_0 = this.Executor.BotsGroup.CoverPointMaster.GetCoverPointMain(this.method_1(), false);
			if (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0 != this.Executor.Memory.CurCustomCoverPoint)
			{
				this.Executor.Memory.Spotted(false, null, null);
			}
		}
	}

	// Token: 0x0600269A RID: 9882 RVA: 0x001905C5 File Offset: 0x0018E7C5
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.Executor.Memory.IsInCover)
		{
			this.method_0();
			return this.ContinueNodeLogic;
		}
		return this.FinishNodeLogic;
	}

	// Token: 0x0600269B RID: 9883 RVA: 0x0030DEE8 File Offset: 0x0030C0E8
	public override bool CanProceed()
	{
		if (!(this.Executor != null))
		{
			return false;
		}
		EnemyInfo goalEnemy = this.Executor.Memory.GoalEnemy;
		if (goalEnemy != null)
		{
			if (goalEnemy.IsVisible)
			{
				return false;
			}
			float num = Time.time - goalEnemy.PersonalLastSeenTime;
			return false;
		}
		else
		{
			if (this.Float_1 > 0f && this.Float_1 < Time.time)
			{
				this.EndIfCantExecute = true;
				return false;
			}
			return true;
		}
	}

	// Token: 0x0600269C RID: 9884 RVA: 0x0030DF58 File Offset: 0x0030C158
	public override bool FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> func, bool checkCurrent, out CustomNavigationPoint customNavigationPoint)
	{
		if (this.CustomNavigationPoint_0 != null && (this.CustomNavigationPoint_0.IsSpotted || !this.CustomNavigationPoint_0.IsFreeById(this.Executor.Id)))
		{
			this.CustomNavigationPoint_0 = null;
		}
		if (this.CustomNavigationPoint_0 != null)
		{
			customNavigationPoint = this.CustomNavigationPoint_0;
			return true;
		}
		if (this.Nullable_0 != null)
		{
			data.CenterPos = this.Nullable_0.Value;
		}
		data.SearchType = CoverSearchType.distToToCenter;
		data.ArrayType = PointsArrayType.both;
		data.CheckShootHide = ECheckSHootHide.hide;
		base.FindPoint(data, func, checkCurrent, out customNavigationPoint);
		if (customNavigationPoint == null)
		{
			CustomNavigationPoint customNavigationPoint_ = data.Bot.Covers.FindClosestPoint(data.CenterPos, false, null);
			this.CustomNavigationPoint_0 = customNavigationPoint_;
			customNavigationPoint = this.CustomNavigationPoint_0;
		}
		else
		{
			this.CustomNavigationPoint_0 = customNavigationPoint;
		}
		if (this.Nullable_0 != null && this.CustomNavigationPoint_0 != null)
		{
			GClass369.DebugDrawArc(data.CenterPos, this.CustomNavigationPoint_0.Position, 4f, 15f, Color.magenta);
		}
		return true;
	}

	// Token: 0x0600269D RID: 9885 RVA: 0x0030E060 File Offset: 0x0030C260
	public CoverSearchData method_1()
	{
		CoverSearchData coverSearchData = new CoverSearchData(this.Executor.Position, this.Executor.CoverSearchInfo, CoverShootType.shoot, 2500f, 0f, CoverSearchType.distToToCenter, null, null, null, ECheckSHootHide.hide, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, true, null, null, "Default");
		if (this.Nullable_0 != null)
		{
			coverSearchData.CenterPos = this.Nullable_0.Value;
		}
		coverSearchData.SearchType = CoverSearchType.distToToCenter;
		return coverSearchData;
	}

	// Token: 0x0600269E RID: 9886 RVA: 0x001905EC File Offset: 0x0018E7EC
	public override void Dispose()
	{
		base.Dispose();
	}

	// Token: 0x04001AE0 RID: 6880
	[NonSerialized]
	public Vector3? Nullable_0;

	// Token: 0x04001AE1 RID: 6881
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04001AE2 RID: 6882
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001AE3 RID: 6883
	[NonSerialized]
	public float Float_1 = -1f;
}
