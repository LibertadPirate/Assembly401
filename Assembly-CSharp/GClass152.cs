using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000356 RID: 854
public class GClass152 : GClass150
{
	// Token: 0x06001B56 RID: 6998 RVA: 0x00188F8B File Offset: 0x0018718B
	public GClass152(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001B57 RID: 6999 RVA: 0x00188FAB File Offset: 0x001871AB
	public void SetBoss(GClass448 sectantPriest)
	{
	}

	// Token: 0x06001B58 RID: 7000 RVA: 0x00188FAD File Offset: 0x001871AD
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x06001B59 RID: 7001 RVA: 0x00188FBF File Offset: 0x001871BF
	public override string Name()
	{
		return this.String_2;
	}

	// Token: 0x06001B5A RID: 7002 RVA: 0x00188FC7 File Offset: 0x001871C7
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		return this.FindPointForHide(data, this.CustomNavigationPoint_0);
	}

	// Token: 0x06001B5B RID: 7003 RVA: 0x00188FD6 File Offset: 0x001871D6
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		this.method_16(null);
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hold", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "hold", null);
	}

	// Token: 0x06001B5C RID: 7004 RVA: 0x0018900A File Offset: 0x0018720A
	public void SetInside(bool isInside)
	{
		this.Bool_4 = isInside;
		this.Float_9 = (this.Bool_4 ? 10f : 20f);
		this.String_2 = (this.Bool_4 ? "R&H_IN" : "R&H_OUT");
	}

	// Token: 0x06001B5D RID: 7005 RVA: 0x002DE200 File Offset: 0x002DC400
	public CustomNavigationPoint FindPointForHide([CanBeNull] CoverSearchData data, [CanBeNull] CustomNavigationPoint prevPoint)
	{
		float num = Time.time - this.BotOwner_0.Memory.UnderFireTime;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (prevPoint == null)
		{
			prevPoint = this.BotOwner_0.Memory.CurCustomCoverPoint;
		}
		if (num > 30f)
		{
			if (prevPoint != null && this.method_17(prevPoint))
			{
				return prevPoint;
			}
			float num2 = 0f;
			CustomNavigationPoint customNavigationPoint = null;
			if (!this.Bool_4)
			{
				if (goalEnemy == null)
				{
					if (this.BotOwner_0.Settings.FileSettings.Boss.RUN_HIDE_CAN_USE_TREE_COVRES)
					{
						if (data != null)
						{
							customNavigationPoint = this.BotOwner_0.BotsGroup.CoverPointMaster.ClosestGreenPoint(data.CenterPos, this.BotOwner_0, null, null, out num2);
						}
						else
						{
							customNavigationPoint = this.BotOwner_0.BotsGroup.CoverPointMaster.ClosestGreenPoint(this.BotOwner_0.Position, this.BotOwner_0, null, null, out num2);
						}
					}
				}
				else
				{
					customNavigationPoint = this.BotOwner_0.BotsGroup.CoverPointMaster.ClosestGreenPoint(this.BotOwner_0.Position, this.BotOwner_0, 25f, goalEnemy.CurrPosition, null, out num2);
				}
				if (customNavigationPoint != null && num2 < 900f)
				{
					return customNavigationPoint;
				}
			}
		}
		CustomNavigationPoint customNavigationPoint2 = null;
		if (goalEnemy != null)
		{
			customNavigationPoint2 = this.BotOwner_0.Covers.FindClosestPoint(this.BotOwner_0.Position, 25f, goalEnemy.CurrPosition, false, null, false);
		}
		if (customNavigationPoint2 != null && this.method_17(customNavigationPoint2))
		{
			return customNavigationPoint2;
		}
		CoverSearchData coverSearchData = new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, 25f, 0f, CoverSearchType.distToBot, null, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.both, true, null, new int?(15), "Default");
		coverSearchData.SearchType = CoverSearchType.distToBot;
		coverSearchData.UseSelfFindPoint = false;
		coverSearchData.ArrayType = PointsArrayType.both;
		coverSearchData.UseLineCastToCover = true;
		coverSearchData.PointToBeClose = null;
		coverSearchData.shootType = CoverShootType.hide;
		coverSearchData.MinSDistToCarePos = 625f;
		CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, false);
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(coverPointMain, true);
		return coverPointMain;
	}

	// Token: 0x06001B5E RID: 7006 RVA: 0x00189047 File Offset: 0x00187247
	public void SetCorePosition(Vector3 pointForBoss)
	{
	}

	// Token: 0x06001B5F RID: 7007 RVA: 0x002DE480 File Offset: 0x002DC680
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (!this.BotOwner_0.Memory.IsInCover && (this.BotOwner_0.Memory.CurCustomCoverPoint == null || !this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted))
		{
			return this.AICoreActionEndStruct_1;
		}
		this.BotOwner_0.BotRun.EndMove();
		return new AICoreActionEndStruct("at cover", true);
	}

	// Token: 0x06001B60 RID: 7008 RVA: 0x002DE4EC File Offset: 0x002DC6EC
	public override AICoreActionEndStruct EndHoldPosition()
	{
		this.method_16(null);
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("no in cov", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint == null)
		{
			return new AICoreActionEndStruct("covisnull", true);
		}
		if (!this.Bool_4)
		{
			return this.method_15();
		}
		if (!this.method_17(this.BotOwner_0.Memory.CurCustomCoverPoint))
		{
			return new AICoreActionEndStruct("insidenotgo", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001B61 RID: 7009 RVA: 0x002DE578 File Offset: 0x002DC778
	public float method_13(Vector3 from, Vector3 pos)
	{
		if (this.Float_10 < Time.time)
		{
			this.Float_10 = Time.time + 2f;
			NavMeshPath navMeshPath = new NavMeshPath();
			NavMesh.CalculatePath(pos, from, -1, navMeshPath);
			if (navMeshPath.status == NavMeshPathStatus.PathComplete)
			{
				float float_ = navMeshPath.CalculatePathLength();
				this.Float_11 = float_;
			}
			else
			{
				this.Float_11 = float.MaxValue;
			}
		}
		return this.Float_11;
	}

	// Token: 0x06001B62 RID: 7010 RVA: 0x002DE5DC File Offset: 0x002DC7DC
	public bool method_14(Vector3 place)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		Vector3 vector = goalEnemy.CurrPosition - place;
		return Mathf.Abs(vector.y) > 1.5f || (vector.magnitude >= 8f && (!(goalEnemy.Person.AIData.PlaceInfo != null) || goalEnemy.Person.AIData.PlaceInfo.AreaId != this.BotOwner_0.AIData.PlaceInfo.AreaId || goalEnemy.Distance >= this.Float_9 || this.method_13(place, goalEnemy.CurrPosition) >= this.Float_9 * 1.5f));
	}

	// Token: 0x06001B63 RID: 7011 RVA: 0x002DE69C File Offset: 0x002DC89C
	public AICoreActionEndStruct method_15()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if ((Mathf.Abs(goalEnemy.CurrPosition.y - this.BotOwner_0.Position.y) < 1.5f || goalEnemy.IsVisible) && goalEnemy.Distance < this.Float_9 && !this.method_17(this.BotOwner_0.Memory.CurCustomCoverPoint))
		{
			return new AICoreActionEndStruct("lot params", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001B64 RID: 7012 RVA: 0x002DE724 File Offset: 0x002DC924
	public void method_16([CanBeNull] CoverSearchData data)
	{
		if (this.Float_8 < Time.time)
		{
			this.Float_8 = Time.time + 1f;
			this.CustomNavigationPoint_0 = this.FindPointForHide(data, this.CustomNavigationPoint_0);
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
		}
	}

	// Token: 0x06001B65 RID: 7013 RVA: 0x002DE780 File Offset: 0x002DC980
	public bool method_17(CustomNavigationPoint point)
	{
		if (point.IsSpotted)
		{
			return false;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return true;
		}
		if (this.Bool_4)
		{
			return point.CanIHideFromPos(0f, true, false, goalEnemy.CurrPosition) && this.method_14(point.Position);
		}
		Vector3 vector = point.Position - goalEnemy.CurrPosition;
		float sqrMagnitude = vector.sqrMagnitude;
		float num = Mathf.Abs(vector.y);
		float num2 = this.Float_9 * this.Float_9;
		return sqrMagnitude >= num2 || (num >= 1.5f && !goalEnemy.IsVisible);
	}

	// Token: 0x040012C3 RID: 4803
	[NonSerialized]
	public const float Float_3 = 25f;

	// Token: 0x040012C4 RID: 4804
	[NonSerialized]
	public const float Float_4 = 10f;

	// Token: 0x040012C5 RID: 4805
	[NonSerialized]
	public const float Float_5 = 20f;

	// Token: 0x040012C6 RID: 4806
	[NonSerialized]
	public const float Float_6 = 8f;

	// Token: 0x040012C7 RID: 4807
	public const float UNDER_FIRE_DELTA = 30f;

	// Token: 0x040012C8 RID: 4808
	public const float SDIST_TREE_CLOSE = 900f;

	// Token: 0x040012C9 RID: 4809
	[NonSerialized]
	public const string String_0 = "R&H_IN";

	// Token: 0x040012CA RID: 4810
	[NonSerialized]
	public const string String_1 = "R&H_OUT";

	// Token: 0x040012CB RID: 4811
	[NonSerialized]
	public const float Float_7 = 1.5f;

	// Token: 0x040012CC RID: 4812
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x040012CD RID: 4813
	[NonSerialized]
	public float Float_8;

	// Token: 0x040012CE RID: 4814
	[NonSerialized]
	public float Float_9 = 20f;

	// Token: 0x040012CF RID: 4815
	[NonSerialized]
	public string String_2 = "R&H_OUT";

	// Token: 0x040012D0 RID: 4816
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040012D1 RID: 4817
	[NonSerialized]
	public float Float_10;

	// Token: 0x040012D2 RID: 4818
	[NonSerialized]
	public float Float_11;
}
