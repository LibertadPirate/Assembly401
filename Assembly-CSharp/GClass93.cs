using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000317 RID: 791
public class GClass93 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001852 RID: 6226 RVA: 0x0018643A File Offset: 0x0018463A
	public GClass93(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001853 RID: 6227 RVA: 0x002CE86C File Offset: 0x002CCA6C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Memory.IsInCover && !this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			this.HoldFor(GClass856.Random(15f, 30f));
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hld", null);
		}
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
		if (GClass856.IsTrue100(50f))
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "rld", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "gld", null);
	}

	// Token: 0x06001854 RID: 6228 RVA: 0x002CE908 File Offset: 0x002CCB08
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 != null && !this.CustomNavigationPoint_0.IsSpotted)
		{
			return this.CustomNavigationPoint_0;
		}
		if (this.AicorePoint_0 == null)
		{
			AICorePointHolder aicorePointsHolder = this.BotOwner_0.BotsGroup.BotGame.BotsController.CoversData.AICorePointsHolder;
			CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(this.BotOwner_0.Position, null, false, 1000);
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
			CustomNavigationPoint closestPoint2 = this.BotOwner_0.Covers.GetClosestPoint(this.AicorePoint_0.Position + b2, new Func<GroupPoint, bool>(GClass93.Class217.class217_0.method_0), false, 1000);
			if (closestPoint2 != null)
			{
				this.CustomNavigationPoint_0 = closestPoint2;
				return this.CustomNavigationPoint_0;
			}
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001855 RID: 6229 RVA: 0x00186444 File Offset: 0x00184644
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x06001856 RID: 6230 RVA: 0x00186447 File Offset: 0x00184647
	public override string Name()
	{
		return "Peace Zrch Prtl";
	}

	// Token: 0x06001857 RID: 6231 RVA: 0x0018644E File Offset: 0x0018464E
	public override AICoreActionEndStruct EndRunToCover()
	{
		return base.EndRunToCover();
	}

	// Token: 0x06001858 RID: 6232 RVA: 0x002CEA88 File Offset: 0x002CCC88
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (this.method_13())
		{
			return this.AICoreActionEndStruct_1;
		}
		this.BotOwner_0.Memory.Spotted(false, null, null);
		this.CustomNavigationPoint_0 = null;
		return new AICoreActionEndStruct("EndHol", true);
	}

	// Token: 0x06001859 RID: 6233 RVA: 0x00186456 File Offset: 0x00184656
	public bool method_13()
	{
		if (!this.Bool_2)
		{
			return false;
		}
		if (this.Float_2 > Time.time)
		{
			return true;
		}
		this.Bool_2 = false;
		return false;
	}

	// Token: 0x0400115A RID: 4442
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x0400115B RID: 4443
	[NonSerialized]
	public AICorePoint AicorePoint_0;

	// Token: 0x0400115C RID: 4444
	[NonSerialized]
	public float Float_3;

	// Token: 0x02002296 RID: 8854
	[CompilerGenerated]
	[Serializable]
	public class Class217
	{
		// Token: 0x06010E9F RID: 69279 RVA: 0x00230083 File Offset: 0x0022E283
		public bool method_0(GroupPoint point)
		{
			return !point.IsSpotted;
		}

		// Token: 0x0400D121 RID: 53537
		public static readonly GClass93.Class217 class217_0 = new GClass93.Class217();

		// Token: 0x0400D122 RID: 53538
		public static Func<GroupPoint, bool> func_0;
	}
}
