using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020002FC RID: 764
public class GClass74 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060016FD RID: 5885 RVA: 0x00185486 File Offset: 0x00183686
	public GClass74(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotOwner_0.Memory.OnInCoverChange += this.method_13;
	}

	// Token: 0x060016FE RID: 5886 RVA: 0x001854B3 File Offset: 0x001836B3
	public void method_13(bool obj, CustomNavigationPoint arg2)
	{
		if (obj)
		{
			this.Bool_4 = true;
		}
	}

	// Token: 0x060016FF RID: 5887 RVA: 0x002C6428 File Offset: 0x002C4628
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			this.HoldFor(GClass856.Random(10f, 15f));
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "t1hg", null);
		}
		if (this.BotOwner_0.CanSprintPlayer)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(GClass856.IsTrue100(50f) ? BotLogicDecision.runToCover : BotLogicDecision.runToCoverZigZag, "rtc4", null);
		}
		if (GClass856.IsTrue100(15f))
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "rtc3", null);
		}
		this.HoldFor(GClass856.Random(10f, 15f));
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "t2h", null);
	}

	// Token: 0x06001700 RID: 5888 RVA: 0x002C64D0 File Offset: 0x002C46D0
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (Time.time - this.BotOwner_0.Memory.BotCurrentCoverInfo.ComeToCoverTime > 15f)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			return new AICoreActionEndStruct("endByT2", true);
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHol", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001701 RID: 5889 RVA: 0x002C6568 File Offset: 0x002C4768
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_1 != null && !this.CustomNavigationPoint_1.IsSpotted)
		{
			return this.CustomNavigationPoint_1;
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
			CustomNavigationPoint closestPoint2 = this.BotOwner_0.Covers.GetClosestPoint(this.AicorePoint_0.Position + b2, new Func<GroupPoint, bool>(GClass74.Class214.class214_0.method_0), false, 1000);
			if (closestPoint2 != null)
			{
				this.CustomNavigationPoint_1 = closestPoint2;
				return this.CustomNavigationPoint_1;
			}
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001702 RID: 5890 RVA: 0x001854BF File Offset: 0x001836BF
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x06001703 RID: 5891 RVA: 0x001854C2 File Offset: 0x001836C2
	public override string Name()
	{
		return "Obd Ptrl";
	}

	// Token: 0x0400109F RID: 4255
	[NonSerialized]
	public bool Bool_4 = true;

	// Token: 0x040010A0 RID: 4256
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x040010A1 RID: 4257
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_1;

	// Token: 0x040010A2 RID: 4258
	[NonSerialized]
	public AICorePoint AicorePoint_0;

	// Token: 0x02002293 RID: 8851
	[CompilerGenerated]
	[Serializable]
	public class Class214
	{
		// Token: 0x06010E96 RID: 69270 RVA: 0x0023001E File Offset: 0x0022E21E
		public bool method_0(GroupPoint point)
		{
			return !point.IsSpotted;
		}

		// Token: 0x0400D11A RID: 53530
		public static readonly GClass74.Class214 class214_0 = new GClass74.Class214();

		// Token: 0x0400D11B RID: 53531
		public static Func<GroupPoint, bool> func_0;
	}
}
