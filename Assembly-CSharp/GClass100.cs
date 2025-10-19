using System;
using EFT;

// Token: 0x02000323 RID: 803
public class GClass100 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060018BC RID: 6332 RVA: 0x00186798 File Offset: 0x00184998
	public GClass100(BotOwner bot, int priority, Func<bool> shallUse) : base(bot, priority)
	{
		this.Func_0 = shallUse;
	}

	// Token: 0x060018BD RID: 6333 RVA: 0x002D0420 File Offset: 0x002CE620
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do && this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "HorC", null);
	}

	// Token: 0x060018BE RID: 6334 RVA: 0x001867A9 File Offset: 0x001849A9
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveGoal && this.Func_0();
	}

	// Token: 0x060018BF RID: 6335 RVA: 0x001867CA File Offset: 0x001849CA
	public override string Name()
	{
		return "HoldOrCoverT";
	}

	// Token: 0x060018C0 RID: 6336 RVA: 0x001867D1 File Offset: 0x001849D1
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("NotInCover", true);
	}

	// Token: 0x060018C1 RID: 6337 RVA: 0x001867F7 File Offset: 0x001849F7
	public override AICoreActionEndStruct EndMoveStealthy()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060018C2 RID: 6338 RVA: 0x001867FF File Offset: 0x001849FF
	public override AICoreActionEndStruct EndGoToPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060018C3 RID: 6339 RVA: 0x00186807 File Offset: 0x00184A07
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("InCover", true);
	}

	// Token: 0x04001183 RID: 4483
	[NonSerialized]
	public Func<bool> Func_0;
}
