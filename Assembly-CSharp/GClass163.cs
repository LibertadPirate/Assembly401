using System;
using EFT;

// Token: 0x02000363 RID: 867
public class GClass163 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001C66 RID: 7270 RVA: 0x002E66DC File Offset: 0x002E48DC
	public GClass163(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotOwner_0.Memory.GoalTarget.OnGoalTargetChange += this.method_14;
		this.BotOwner_0.Memory.GoalTarget.OnZeroGoalSetted += this.method_13;
	}

	// Token: 0x06001C67 RID: 7271 RVA: 0x002E6734 File Offset: 0x002E4934
	public void method_13()
	{
		if (this.BotOwner_0.Memory.GoalTarget.HaveMainTarget() && !this.BotOwner_0.Memory.HaveEnemy)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.BotCurrentCoverInfo.Spotted();
		}
	}

	// Token: 0x06001C68 RID: 7272 RVA: 0x002E67A4 File Offset: 0x002E49A4
	public void method_14(PlaceForCheck prev, PlaceForCheck next)
	{
		if (prev == null && next != null && this.BotOwner_0.Memory.GoalTarget.HaveMainTarget() && !this.BotOwner_0.Memory.HaveEnemy)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.BotCurrentCoverInfo.Spotted();
		}
	}

	// Token: 0x06001C69 RID: 7273 RVA: 0x00189B5F File Offset: 0x00187D5F
	public override string Name()
	{
		return "ATag search";
	}

	// Token: 0x06001C6A RID: 7274 RVA: 0x002E6818 File Offset: 0x002E4A18
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do && !this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.search, "search1", null);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "first aid", null);
		}
		if (base.method_12(20f))
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "goforheal", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal now", null);
	}

	// Token: 0x06001C6B RID: 7275 RVA: 0x00189B66 File Offset: 0x00187D66
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.GoalTarget.HaveMainTarget() || (this.BotOwner_0.EnemiesController.HavePursuitableEnemy && this.BotOwner_0.PriorityAxeTarget.IsInPossibleRadius());
	}

	// Token: 0x06001C6C RID: 7276 RVA: 0x002E68A8 File Offset: 0x002E4AA8
	public override AICoreActionEndStruct EndHeal()
	{
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionEndStruct("EndHeal", true);
		}
		if (BaseLogicLayerSimpleAbstractClass.CheckMedsToStop(this.BotOwner_0))
		{
			this.BotOwner_0.Medecine.FirstAid.CancelCurrent();
			return new AICoreActionEndStruct("CancelHeal", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001C6D RID: 7277 RVA: 0x00189BA5 File Offset: 0x00187DA5
	public override AICoreActionEndStruct EndSearch()
	{
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001C6E RID: 7278 RVA: 0x00189BAD File Offset: 0x00187DAD
	public override AICoreActionEndStruct EndShootToSmoke()
	{
		if (!this.BotOwner_0.SmokeGrenade.ShallShoot())
		{
			return new AICoreActionEndStruct("EndShootSmo", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001C6F RID: 7279 RVA: 0x00189BD3 File Offset: 0x00187DD3
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return new AICoreActionEndStruct("noGo", true);
	}

	// Token: 0x06001C70 RID: 7280 RVA: 0x002E690C File Offset: 0x002E4B0C
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (base.method_12(10f) && !this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("hit&noCover", true);
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("CauseTime", true);
		}
		if (this.BotOwner_0.EnemiesController.HavePursuitableEnemy && !this.Bool_2)
		{
			return new AICoreActionEndStruct("HavePursuit", true);
		}
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do && !this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			return new AICoreActionEndStruct("Search", true);
		}
		return new AICoreActionEndStruct("FirstAid", true);
	}

	// Token: 0x06001C71 RID: 7281 RVA: 0x002E69C4 File Offset: 0x002E4BC4
	public override void Dispose()
	{
		this.BotOwner_0.Memory.GoalTarget.OnZeroGoalSetted -= this.method_13;
		this.BotOwner_0.Memory.GoalTarget.OnGoalTargetChange -= this.method_14;
		base.Dispose();
	}

	// Token: 0x04001391 RID: 5009
	[NonSerialized]
	public const float Float_3 = 3f;
}
