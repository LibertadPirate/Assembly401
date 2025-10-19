using System;
using EFT;

// Token: 0x02000449 RID: 1097
public class GClass525 : BotSubTactic
{
	// Token: 0x060023A0 RID: 9120 RVA: 0x0018E9F3 File Offset: 0x0018CBF3
	public GClass525(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060023A1 RID: 9121 RVA: 0x0018E9FC File Offset: 0x0018CBFC
	public override CoverSearchType SearchRunToCover(CoverShootType shootType)
	{
		if (this.BotOwner_0.Memory.GoalEnemy.ShallKnowEnemyLate())
		{
			return CoverSearchType.distToToCenter;
		}
		return CoverSearchType.distToBot;
	}

	// Token: 0x060023A2 RID: 9122 RVA: 0x0018EA18 File Offset: 0x0018CC18
	public override CoverSearchType SearchTypeAttackMoving(CoverShootType shootType)
	{
		if (shootType == CoverShootType.hide)
		{
			return CoverSearchType.distToBot;
		}
		return CoverSearchType.distToToCenter;
	}
}
