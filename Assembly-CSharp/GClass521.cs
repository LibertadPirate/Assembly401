using System;
using EFT;

// Token: 0x02000443 RID: 1091
public class GClass521 : BotSubTactic
{
	// Token: 0x0600237D RID: 9085 RVA: 0x0018E873 File Offset: 0x0018CA73
	public GClass521(BotOwner owner) : base(owner)
	{
		this.LastTactic = BotsGroup.BotCurrentTactic.Protect;
	}

	// Token: 0x0600237E RID: 9086 RVA: 0x0018E883 File Offset: 0x0018CA83
	public override CoverSearchType SearchTypeGoToCover(CoverShootType shootType)
	{
		return CoverSearchType.distToBot;
	}

	// Token: 0x0600237F RID: 9087 RVA: 0x0018E886 File Offset: 0x0018CA86
	public override CoverSearchType SearchRunToCover(CoverShootType shootType)
	{
		return CoverSearchType.distToBot;
	}

	// Token: 0x06002380 RID: 9088 RVA: 0x0018E889 File Offset: 0x0018CA89
	public override float SetTactic(BotsGroup.BotCurrentTactic tactic, bool shallAutoReturnToAttack = false, float delta = -1f)
	{
		return base.SetTactic(BotsGroup.BotCurrentTactic.Protect, shallAutoReturnToAttack, delta);
	}
}
