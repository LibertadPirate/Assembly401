using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x0200030C RID: 780
public class GClass134 : GClass133
{
	// Token: 0x060017F6 RID: 6134 RVA: 0x00185FD0 File Offset: 0x001841D0
	public GClass134(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060017F7 RID: 6135 RVA: 0x002CD2E0 File Offset: 0x002CB4E0
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26> result;
		if (base.method_13(out result))
		{
			return result;
		}
		if (this.BotOwner_0.Memory.IsInCover && !this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			this.HoldFor(GClass856.Random(20f, 35f));
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hld", null);
		}
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPointTactical, "gld", null);
	}

	// Token: 0x060017F8 RID: 6136 RVA: 0x002CD370 File Offset: 0x002CB570
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 != null && !this.CustomNavigationPoint_0.IsSpotted)
		{
			return this.CustomNavigationPoint_0;
		}
		if (this.AicorePoint_0 == null)
		{
			AICorePointHolder aicorePointsHolder = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AICorePointsHolder;
			CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(this.BotOwner_0.Position, new Func<GroupPoint, bool>(GClass134.Class216.class216_0.method_0), false, 1000);
			if (closestPoint != null)
			{
				this.AicorePoint_0 = aicorePointsHolder.GetCorePoint(closestPoint.GroupPoint.CorePointId);
			}
		}
		if (this.AicorePoint_0 != null)
		{
			if (this.AicorePoint_0.ConnectionsAtNet.Count > 0)
			{
				AICorePoint aicorePoint = this.AicorePoint_0.ConnectionsAtNet.RandomElement<AICorePoint>();
				if (aicorePoint != null)
				{
					this.AicorePoint_0 = aicorePoint;
				}
			}
			float a = 10f;
			float b = 20f;
			float x = GClass856.Random(10f, b) * (float)GClass856.RandomSing();
			float z = GClass856.Random(a, b) * (float)GClass856.RandomSing();
			Vector3 b2 = new Vector3(x, 0f, z);
			CustomNavigationPoint closestPoint2 = this.BotOwner_0.Covers.GetClosestPoint(this.AicorePoint_0.Position + b2, new Func<GroupPoint, bool>(GClass134.Class216.class216_0.method_1), false, 1000);
			if (closestPoint2 != null)
			{
				if (this.CustomNavigationPoint_0 == null || this.CustomNavigationPoint_0.Id != closestPoint2.Id)
				{
					this.Float_7 = Time.time;
				}
				this.CustomNavigationPoint_0 = closestPoint2;
				return this.CustomNavigationPoint_0;
			}
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x060017F9 RID: 6137 RVA: 0x00186006 File Offset: 0x00184206
	public override AICoreActionEndStruct EndSimplePatrol()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017FA RID: 6138 RVA: 0x0018600E File Offset: 0x0018420E
	public override AICoreActionEndStruct EndAlternativePatrol()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017FB RID: 6139 RVA: 0x00186016 File Offset: 0x00184216
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x060017FC RID: 6140 RVA: 0x00186019 File Offset: 0x00184219
	public override string Name()
	{
		return "Full map patrol";
	}

	// Token: 0x060017FD RID: 6141 RVA: 0x00186020 File Offset: 0x00184220
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return base.EndGoToCoverPoint();
	}

	// Token: 0x060017FE RID: 6142 RVA: 0x002CD534 File Offset: 0x002CB734
	public override AICoreActionEndStruct EndGoToCoverPointTactical()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		string reason;
		if (base.method_16(out reason))
		{
			return new AICoreActionEndStruct(reason, true);
		}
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

	// Token: 0x060017FF RID: 6143 RVA: 0x00186028 File Offset: 0x00184228
	public override AICoreActionEndStruct EndRunToCover()
	{
		return base.EndRunToCover();
	}

	// Token: 0x06001800 RID: 6144 RVA: 0x002CD5A8 File Offset: 0x002CB7A8
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (base.method_7())
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			return new AICoreActionEndStruct("EndHol", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (Time.time - this.BotOwner_0.Memory.ComeToCoverTime > this.Float_6)
		{
			this.Float_6 = GClass856.Random(this.Float_5, this.Float_4);
			if (this.CustomNavigationPoint_0 != null && Time.time - this.Float_7 > 120f)
			{
				this.CustomNavigationPoint_0.Spotted(1f);
				this.CustomNavigationPoint_0 = null;
			}
			this.BotOwner_0.Memory.Spotted(false, null, null);
			return new AICoreActionEndStruct("longCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x04001145 RID: 4421
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04001146 RID: 4422
	[NonSerialized]
	public AICorePoint AicorePoint_0;

	// Token: 0x04001147 RID: 4423
	[NonSerialized]
	public float Float_4 = 25f;

	// Token: 0x04001148 RID: 4424
	[NonSerialized]
	public float Float_5 = 7f;

	// Token: 0x04001149 RID: 4425
	[NonSerialized]
	public float Float_6 = 15f;

	// Token: 0x0400114A RID: 4426
	[NonSerialized]
	public float Float_7 = 120f;

	// Token: 0x02002295 RID: 8853
	[CompilerGenerated]
	[Serializable]
	public class Class216
	{
		// Token: 0x06010E9B RID: 69275 RVA: 0x00230045 File Offset: 0x0022E245
		public bool method_0(GroupPoint point)
		{
			return !point.IsSpotted && point.CoverType == CoverType.Wall;
		}

		// Token: 0x06010E9C RID: 69276 RVA: 0x0023005A File Offset: 0x0022E25A
		public bool method_1(GroupPoint point)
		{
			return !point.IsSpotted && point.CoverType == CoverType.Wall;
		}

		// Token: 0x0400D11E RID: 53534
		public static readonly GClass134.Class216 class216_0 = new GClass134.Class216();

		// Token: 0x0400D11F RID: 53535
		public static Func<GroupPoint, bool> func_0;

		// Token: 0x0400D120 RID: 53536
		public static Func<GroupPoint, bool> func_1;
	}
}
