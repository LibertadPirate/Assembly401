using System;
using EFT;
using JetBrains.Annotations;

// Token: 0x02000444 RID: 1092
public class GClass522 : BotSubTactic
{
	// Token: 0x06002381 RID: 9089 RVA: 0x0018E899 File Offset: 0x0018CA99
	public GClass522([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06002382 RID: 9090 RVA: 0x0018E8A2 File Offset: 0x0018CAA2
	public override CoverSearchType SearchRunToCover(CoverShootType shootType)
	{
		if (shootType == CoverShootType.hide)
		{
			return CoverSearchType.distToBot;
		}
		return CoverSearchType.distToToCenter;
	}
}
