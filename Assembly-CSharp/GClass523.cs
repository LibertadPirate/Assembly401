using System;
using EFT;

// Token: 0x02000445 RID: 1093
public class GClass523 : BotSubTactic
{
	// Token: 0x06002383 RID: 9091 RVA: 0x0018E8AB File Offset: 0x0018CAAB
	public GClass523(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06002384 RID: 9092 RVA: 0x0018E8B4 File Offset: 0x0018CAB4
	public override float SetTactic(BotsGroup.BotCurrentTactic tactic, bool shallAutoReturnToAttack = false, float delta = -1f)
	{
		return base.SetTactic(BotsGroup.BotCurrentTactic.Attack, shallAutoReturnToAttack, delta);
	}

	// Token: 0x06002385 RID: 9093 RVA: 0x0018E8C4 File Offset: 0x0018CAC4
	public override CoverSearchType SearchTypeAttackMoving(CoverShootType shootType)
	{
		if (shootType == CoverShootType.hide)
		{
			return CoverSearchType.distToBot;
		}
		return CoverSearchType.distToToCenter;
	}

	// Token: 0x06002386 RID: 9094 RVA: 0x0018E8CD File Offset: 0x0018CACD
	public override CoverSearchType SearchRunToCover(CoverShootType shootType)
	{
		if (this.BotOwner_0.Memory.GoalEnemy.ShallKnowEnemyLate())
		{
			return CoverSearchType.distToToCenter;
		}
		return CoverSearchType.distToBot;
	}
}
