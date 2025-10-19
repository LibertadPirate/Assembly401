using System;
using EFT;
using UnityEngine;

// Token: 0x0200031E RID: 798
public class GClass99 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001895 RID: 6293 RVA: 0x00186687 File Offset: 0x00184887
	public GClass99(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001896 RID: 6294 RVA: 0x002CF86C File Offset: 0x002CDA6C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		BotLogicDecision botLogicDecision = BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0);
		if (this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "spot", null);
		}
		if (botLogicDecision == BotLogicDecision.holdPosition)
		{
			this.BotOwner_0.GameEventsData.HalloweenGameEvent.TryRecalcPatrolParams();
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(botLogicDecision, "ptrs", null);
	}

	// Token: 0x06001897 RID: 6295 RVA: 0x002CF8E4 File Offset: 0x002CDAE4
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 != null && !this.CustomNavigationPoint_0.IsSpotted)
		{
			return this.CustomNavigationPoint_0;
		}
		this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetFreeClosePoint(this.BotOwner_0.GameEventsData.HalloweenGameEvent.FindPointCenterPosition, this.BotOwner_0.Covers, -1f);
		return this.CustomNavigationPoint_0;
	}

	// Token: 0x06001898 RID: 6296 RVA: 0x002CF954 File Offset: 0x002CDB54
	public override void ManualUpdate()
	{
		base.ManualUpdate();
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + GClass856.Random(1f, 3f);
			this.BotOwner_0.BotTalk.DropNextSayPeriod();
			this.BotOwner_0.BotTalk.Say(EPhraseTrigger.OnMutter, true, null);
		}
	}

	// Token: 0x06001899 RID: 6297 RVA: 0x00186691 File Offset: 0x00184891
	public override AICoreActionEndStruct EndAttackMoving()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600189A RID: 6298 RVA: 0x002CF9BC File Offset: 0x002CDBBC
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.Memory.IsInCover && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > this.BotOwner_0.GameEventsData.HalloweenGameEvent.HoldPeriod)
		{
			if (this.BotOwner_0.Memory.CurCustomCoverPoint != null)
			{
				this.BotOwner_0.Memory.Spotted(false, null, null);
				this.CustomNavigationPoint_0 = null;
			}
			return new AICoreActionEndStruct("cvrStp", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionEndStruct("nht53", true);
		}
		if (!this.BotOwner_0.Mover.HasPathAndNoComplete && Time.time - this.BotOwner_0.Mover.LastEndPathTime > this.BotOwner_0.GameEventsData.HalloweenGameEvent.HoldPeriod)
		{
			return new AICoreActionEndStruct("dfk54", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600189B RID: 6299 RVA: 0x00186699 File Offset: 0x00184899
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x0600189C RID: 6300 RVA: 0x0018669C File Offset: 0x0018489C
	public override string Name()
	{
		return "InfectedPatrol";
	}

	// Token: 0x04001177 RID: 4471
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04001178 RID: 4472
	[NonSerialized]
	public float Float_3;
}
