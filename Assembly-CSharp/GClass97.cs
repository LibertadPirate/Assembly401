using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x0200031B RID: 795
public class GClass97 : GClass95
{
	// Token: 0x06001875 RID: 6261 RVA: 0x0018655B File Offset: 0x0018475B
	public GClass97(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001876 RID: 6262 RVA: 0x002CF0B0 File Offset: 0x002CD2B0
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

	// Token: 0x06001877 RID: 6263 RVA: 0x002CF14C File Offset: 0x002CD34C
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (base.GClass444_0 != null && this.Nullable_1 == null)
		{
			float a = 10f;
			float b = 20f;
			float x = GClass856.Random(10f, b) * (float)GClass856.RandomSing();
			float z = GClass856.Random(a, b) * (float)GClass856.RandomSing();
			Vector3 b2 = new Vector3(x, 0f, z);
			this.Nullable_1 = new Vector3?(base.GClass444_0.GetSummonCenter() + b2);
		}
		if (this.Nullable_1 != null)
		{
			CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(this.Nullable_1.Value, new Func<GroupPoint, bool>(GClass97.Class219.class219_0.method_0), false, 1000);
			if (closestPoint != null)
			{
				this.CustomNavigationPoint_0 = closestPoint;
				return this.CustomNavigationPoint_0;
			}
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001878 RID: 6264 RVA: 0x00186565 File Offset: 0x00184765
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x06001879 RID: 6265 RVA: 0x00186568 File Offset: 0x00184768
	public override string Name()
	{
		return "PriestPatrol";
	}

	// Token: 0x0600187A RID: 6266 RVA: 0x0018656F File Offset: 0x0018476F
	public override AICoreActionEndStruct EndRunToCover()
	{
		return base.EndRunToCover();
	}

	// Token: 0x0600187B RID: 6267 RVA: 0x002CF230 File Offset: 0x002CD430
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
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x04001169 RID: 4457
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x0400116A RID: 4458
	[NonSerialized]
	public Vector3? Nullable_1;

	// Token: 0x02002298 RID: 8856
	[CompilerGenerated]
	[Serializable]
	public class Class219
	{
		// Token: 0x06010EA5 RID: 69285 RVA: 0x002300AA File Offset: 0x0022E2AA
		public bool method_0(GroupPoint point)
		{
			return !point.IsSpotted;
		}

		// Token: 0x0400D124 RID: 53540
		public static readonly GClass97.Class219 class219_0 = new GClass97.Class219();

		// Token: 0x0400D125 RID: 53541
		public static Func<GroupPoint, bool> func_0;
	}
}
