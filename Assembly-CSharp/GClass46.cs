using System;
using EFT;
using UnityEngine;

// Token: 0x020002E3 RID: 739
public class GClass46 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060015D2 RID: 5586 RVA: 0x002C181C File Offset: 0x002BFA1C
	public GClass46(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotOwner_0.Memory.GoalTarget.OnGoalTargetChange += this.method_14;
		this.BotOwner_0.Memory.GoalTarget.OnZeroGoalSetted += this.method_13;
	}

	// Token: 0x060015D3 RID: 5587 RVA: 0x002C1874 File Offset: 0x002BFA74
	public void method_13()
	{
		if (this.BotOwner_0.Memory.GoalTarget.HaveMainTarget() && !this.BotOwner_0.Memory.HaveEnemy)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.BotCurrentCoverInfo.Spotted();
		}
	}

	// Token: 0x060015D4 RID: 5588 RVA: 0x002C18E4 File Offset: 0x002BFAE4
	public void method_14(PlaceForCheck prev, PlaceForCheck next)
	{
		if (prev == null && next != null && this.BotOwner_0.Memory.GoalTarget.HaveMainTarget() && !this.BotOwner_0.Memory.HaveEnemy)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.BotCurrentCoverInfo.Spotted();
		}
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x0018468C File Offset: 0x0018288C
	public override string Name()
	{
		return "Simple Target";
	}

	// Token: 0x060015D6 RID: 5590 RVA: 0x002C1958 File Offset: 0x002BFB58
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do && !this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			if (base.method_12(20f))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "Hit", null);
			}
			if (this.method_15())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "Hit", null);
			}
			if (this.BotOwner_0.SmokeGrenade.ShallShoot())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootToSmoke, "shootSmoke", null);
			}
			if (this.method_16())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.search, "search1", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "HoldOrCover", null);
		}
		else
		{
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
	}

	// Token: 0x060015D7 RID: 5591 RVA: 0x002C1A70 File Offset: 0x002BFC70
	public bool method_15()
	{
		return this.BotOwner_0.Memory.GoalTarget.HaveZeroTarget() || (this.BotOwner_0.Memory.GoalTarget.HavePlaceTarget() && this.BotOwner_0.Memory.GoalTarget.Type == PlaceForCheckType.danger && (double)Time.time - this.BotOwner_0.Memory.GoalTarget.CreatedTime < 15.0);
	}

	// Token: 0x060015D8 RID: 5592 RVA: 0x00184693 File Offset: 0x00182893
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x060015D9 RID: 5593 RVA: 0x0018469E File Offset: 0x0018289E
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.GoalTarget.HaveMainTarget() || (this.BotOwner_0.EnemiesController.HavePursuitableEnemy && this.BotOwner_0.PriorityAxeTarget.IsInPossibleRadius());
	}

	// Token: 0x060015DA RID: 5594 RVA: 0x002C1AF0 File Offset: 0x002BFCF0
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

	// Token: 0x060015DB RID: 5595 RVA: 0x001846DD File Offset: 0x001828DD
	public override AICoreActionEndStruct EndSearch()
	{
		if (base.method_12(2f))
		{
			return new AICoreActionEndStruct("Hitted", true);
		}
		if (this.method_16())
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("!Searc", true);
	}

	// Token: 0x060015DC RID: 5596 RVA: 0x00184712 File Offset: 0x00182912
	public override AICoreActionEndStruct EndShootToSmoke()
	{
		if (!this.BotOwner_0.SmokeGrenade.ShallShoot())
		{
			return new AICoreActionEndStruct("EndShootSmo", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060015DD RID: 5597 RVA: 0x00184738 File Offset: 0x00182938
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return new AICoreActionEndStruct("noGo", true);
	}

	// Token: 0x060015DE RID: 5598 RVA: 0x002C1B54 File Offset: 0x002BFD54
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (base.method_12(10f) && !this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("hit&noCover", true);
		}
		if (this.method_15())
		{
			return new AICoreActionEndStruct("PlaceCreatRecently", false);
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("CauseTime", true);
		}
		if (this.BotOwner_0.EnemiesController.HavePursuitableEnemy && !this.Bool_2)
		{
			return new AICoreActionEndStruct("HavePursuit", true);
		}
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do || this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			return new AICoreActionEndStruct("FirstAid", true);
		}
		if (this.method_16())
		{
			return new AICoreActionEndStruct("Search", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060015DF RID: 5599 RVA: 0x002C1C30 File Offset: 0x002BFE30
	public bool method_16()
	{
		return (!this.BotOwner_0.Memory.GoalTarget.HaveZeroTarget() || this.BotOwner_0.Memory.GoalTarget.HavePlaceTarget()) && this.BotOwner_0.Settings.FileSettings.Mind.SEARCH_TARGET && (this.BotOwner_0.Memory.LastEnemy == null || Time.time - this.BotOwner_0.Memory.LastEnemy.TimeLastSeen >= this.BotOwner_0.Settings.FileSettings.Cover.TIME_TO_MOVE_TO_COVER) && !base.method_12(25f);
	}

	// Token: 0x060015E0 RID: 5600 RVA: 0x002C1CE8 File Offset: 0x002BFEE8
	public override void Dispose()
	{
		this.BotOwner_0.Memory.GoalTarget.OnZeroGoalSetted -= this.method_13;
		this.BotOwner_0.Memory.GoalTarget.OnGoalTargetChange -= this.method_14;
		base.Dispose();
	}

	// Token: 0x04001042 RID: 4162
	[NonSerialized]
	public const float Float_3 = 3f;
}
