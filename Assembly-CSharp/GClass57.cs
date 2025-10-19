using System;
using EFT;
using UnityEngine;

// Token: 0x020002EC RID: 748
public class GClass57 : GClass55
{
	// Token: 0x170004AD RID: 1197
	// (get) Token: 0x06001668 RID: 5736 RVA: 0x002C37BC File Offset: 0x002C19BC
	public bool Boolean_0
	{
		get
		{
			return this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.IsVisible;
		}
	}

	// Token: 0x06001669 RID: 5737 RVA: 0x00184D6E File Offset: 0x00182F6E
	public GClass57(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x0600166A RID: 5738 RVA: 0x002C380C File Offset: 0x002C1A0C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "StartD", null);
		}
		if (this.Boolean_0)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "inPlc", null);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			this.HoldFor(5f);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hld", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run", null);
	}

	// Token: 0x0600166B RID: 5739 RVA: 0x00184D78 File Offset: 0x00182F78
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x0600166C RID: 5740 RVA: 0x00184D8A File Offset: 0x00182F8A
	public override string Name()
	{
		return "BoarSnEn";
	}

	// Token: 0x0600166D RID: 5741 RVA: 0x00184D91 File Offset: 0x00182F91
	public override AICoreActionEndStruct EndDogFight()
	{
		return base.EndDogFight();
	}

	// Token: 0x0600166E RID: 5742 RVA: 0x002C3894 File Offset: 0x002C1A94
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		if (this.BotOwner_0.DogFight.ShallStartCauseHavePlace())
		{
			return new AICoreActionEndStruct("StartDF", true);
		}
		if (!this.Boolean_0)
		{
			return new AICoreActionEndStruct("noVision", true);
		}
		if (base.method_12(5f))
		{
			return new AICoreActionEndStruct("getHit", true);
		}
		if (this.Float_4 < Time.time)
		{
			this.Float_4 = Time.time + 3f;
			if (this.BotOwner_0.BotLay.CanShootPos(this.BotOwner_0.Memory.GoalEnemy, true, false))
			{
				return new AICoreActionEndStruct("canLay", true);
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600166F RID: 5743 RVA: 0x00184D99 File Offset: 0x00182F99
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (base.method_7())
		{
			return new AICoreActionEndStruct("time", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x06001670 RID: 5744 RVA: 0x002C3940 File Offset: 0x002C1B40
	public override AICoreActionEndStruct EndLayNode()
	{
		if (this.BotOwner_0.Memory.GoalEnemy.Distance < 5f)
		{
			return new AICoreActionEndStruct("tooClose", true);
		}
		if (this.BotOwner_0.DogFight.ShallStartCauseHavePlace())
		{
			return new AICoreActionEndStruct("StartDF", true);
		}
		if (base.method_12(5f) && !this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("getHitLay", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001671 RID: 5745 RVA: 0x002C39CC File Offset: 0x002C1BCC
	public override AICoreActionEndStruct EndHoldPosition()
	{
		string text;
		if (base.method_6(out text))
		{
			return new AICoreActionEndStruct("cst", true);
		}
		if (this.CustomNavigationPoint_0 != null && !this.CustomNavigationPoint_0.IsFreeById(this.BotOwner_0.Id))
		{
			this.CustomNavigationPoint_0 = null;
		}
		if (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0.CanIShootToEnemy && this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint.Id != this.CustomNavigationPoint_0.Id && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 3f)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
			return new AICoreActionEndStruct("betterCover", true);
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHol", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("notInCover", true);
		}
		if (this.Boolean_0)
		{
			return new AICoreActionEndStruct("CanShoot", true);
		}
		base.method_15();
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x04001065 RID: 4197
	[NonSerialized]
	public float Float_4;
}
