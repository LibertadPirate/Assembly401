using System;
using EFT;
using JetBrains.Annotations;

// Token: 0x020002D2 RID: 722
public abstract class GClass468 : GClass429
{
	// Token: 0x060014B5 RID: 5301 RVA: 0x00183B1B File Offset: 0x00181D1B
	public static BotLogicDecision HoldOrCover(BotOwner bot)
	{
		if (bot.Memory.IsInCover && !bot.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return BotLogicDecision.holdPosition;
		}
		return BotLogicDecision.goToCoverPoint;
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x00183B40 File Offset: 0x00181D40
	public GClass468([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x00183B49 File Offset: 0x00181D49
	public BotLogicDecision HoldOrCover()
	{
		return GClass468.HoldOrCover(this.BotOwner_0);
	}
}
