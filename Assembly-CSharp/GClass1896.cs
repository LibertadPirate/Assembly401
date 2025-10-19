using System;
using EFT.Bots;
using UnityEngine;

// Token: 0x0200100B RID: 4107
public abstract class GClass1896
{
	// Token: 0x06007F53 RID: 32595 RVA: 0x00473A40 File Offset: 0x00471C40
	public static BotDifficulty smethod_0()
	{
		Array values = Enum.GetValues(typeof(BotDifficulty));
		return (BotDifficulty)values.GetValue(UnityEngine.Random.Range(0, values.Length));
	}

	// Token: 0x06007F54 RID: 32596 RVA: 0x001CCD14 File Offset: 0x001CAF14
	public static BotDifficulty ToBotDifficulty(this EBotDifficulty botDifficulty)
	{
		switch (botDifficulty)
		{
		default:
			return BotDifficulty.normal;
		case EBotDifficulty.Easy:
			return BotDifficulty.easy;
		case EBotDifficulty.Medium:
			return BotDifficulty.normal;
		case EBotDifficulty.Hard:
			return BotDifficulty.hard;
		case EBotDifficulty.Impossible:
			return BotDifficulty.impossible;
		case EBotDifficulty.Random:
			return GClass1896.smethod_0();
		}
	}
}
