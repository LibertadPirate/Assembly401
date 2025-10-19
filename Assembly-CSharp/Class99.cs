using System;
using EFT;
using UnityEngine;

// Token: 0x020002DC RID: 732
public class Class99 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001586 RID: 5510 RVA: 0x001842B8 File Offset: 0x001824B8
	public Class99(BotOwner bot, int priority, bool withSearch) : base(bot, priority)
	{
		this.Bool_4 = withSearch;
	}

	// Token: 0x06001587 RID: 5511 RVA: 0x001842C9 File Offset: 0x001824C9
	public override string Name()
	{
		return "AdvAssaultTarget";
	}

	// Token: 0x06001588 RID: 5512 RVA: 0x002BFC40 File Offset: 0x002BDE40
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do && !this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			if (this.method_13())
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
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "goforheal", null);
		}
	}

	// Token: 0x06001589 RID: 5513 RVA: 0x001842D0 File Offset: 0x001824D0
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.GoalTarget.HaveMainTarget();
	}

	// Token: 0x0600158A RID: 5514 RVA: 0x001842E7 File Offset: 0x001824E7
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x001842F2 File Offset: 0x001824F2
	public override AICoreActionEndStruct EndHeal()
	{
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionEndStruct("EndHeal", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600158C RID: 5516 RVA: 0x0018431D File Offset: 0x0018251D
	public override AICoreActionEndStruct EndSearch()
	{
		if (this.method_13())
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("!Searc", true);
	}

	// Token: 0x0600158D RID: 5517 RVA: 0x00184339 File Offset: 0x00182539
	public override AICoreActionEndStruct EndAxeTarget()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600158E RID: 5518 RVA: 0x00184341 File Offset: 0x00182541
	public override AICoreActionEndStruct EndShootToSmoke()
	{
		if (!this.BotOwner_0.SmokeGrenade.ShallShoot())
		{
			return new AICoreActionEndStruct("EndShootSmo", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600158F RID: 5519 RVA: 0x00184367 File Offset: 0x00182567
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x002BFCD4 File Offset: 0x002BDED4
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do || this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			return new AICoreActionEndStruct("FirstAid", true);
		}
		if (this.method_13())
		{
			return new AICoreActionEndStruct("Search", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("!Cover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001591 RID: 5521 RVA: 0x002BFD54 File Offset: 0x002BDF54
	public bool method_13()
	{
		return this.Bool_4 && (this.BotOwner_0.Memory.AttackImmediately || this.BotOwner_0.Memory.LastEnemy == null || (Time.time - this.BotOwner_0.Memory.LastEnemy.TimeLastSeen >= this.BotOwner_0.Settings.FileSettings.Cover.TIME_TO_MOVE_TO_COVER && !this.BotOwner_0.BotsGroup.IsLastPositionOld));
	}

	// Token: 0x04001030 RID: 4144
	[NonSerialized]
	public bool Bool_4;
}
