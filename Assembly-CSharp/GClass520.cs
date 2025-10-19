using System;
using EFT;

// Token: 0x02000442 RID: 1090
public class GClass520 : BotSubTactic
{
	// Token: 0x06002379 RID: 9081 RVA: 0x0018E84D File Offset: 0x0018CA4D
	public GClass520(BotOwner owner) : base(owner)
	{
		this.LastTactic = BotsGroup.BotCurrentTactic.Ambush;
	}

	// Token: 0x0600237A RID: 9082 RVA: 0x0018E85D File Offset: 0x0018CA5D
	public override CoverSearchType SearchTypeGoToCover(CoverShootType shootType)
	{
		return CoverSearchType.distToBot;
	}

	// Token: 0x0600237B RID: 9083 RVA: 0x0018E860 File Offset: 0x0018CA60
	public override CoverSearchType SearchRunToCover(CoverShootType shootType)
	{
		return CoverSearchType.distToBot;
	}

	// Token: 0x0600237C RID: 9084 RVA: 0x0018E863 File Offset: 0x0018CA63
	public override float SetTactic(BotsGroup.BotCurrentTactic tactic, bool shallAutoReturnToAttack = false, float delta = -1f)
	{
		return base.SetTactic(BotsGroup.BotCurrentTactic.Ambush, shallAutoReturnToAttack, delta);
	}
}
