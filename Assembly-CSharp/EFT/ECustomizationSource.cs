using System;

namespace EFT
{
	// Token: 0x02000FCD RID: 4045
	public enum ECustomizationSource
	{
		// Token: 0x04006A98 RID: 27288
		None,
		// Token: 0x04006A99 RID: 27289
		[GAttribute24("quest")]
		Quest,
		// Token: 0x04006A9A RID: 27290
		[GAttribute24("prestige")]
		Prestige,
		// Token: 0x04006A9B RID: 27291
		[GAttribute24("achievement")]
		Achievement,
		// Token: 0x04006A9C RID: 27292
		[GAttribute24("unlockedInGame")]
		UnlockedInGame,
		// Token: 0x04006A9D RID: 27293
		[GAttribute24("paid")]
		Paid,
		// Token: 0x04006A9E RID: 27294
		[GAttribute24("drop")]
		Drops,
		// Token: 0x04006A9F RID: 27295
		[GAttribute24("default")]
		Default,
		// Token: 0x04006AA0 RID: 27296
		[GAttribute24("arenaBattlePass")]
		ArenaBattlePass
	}
}
