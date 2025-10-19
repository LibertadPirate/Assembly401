using System;

namespace EFT.Game.Spawning
{
	// Token: 0x02001BC6 RID: 7110
	public enum ESpawnCategory
	{
		// Token: 0x0400A59F RID: 42399
		Player = 1,
		// Token: 0x0400A5A0 RID: 42400
		Bot,
		// Token: 0x0400A5A1 RID: 42401
		Boss = 4,
		// Token: 0x0400A5A2 RID: 42402
		Coop = 8,
		// Token: 0x0400A5A3 RID: 42403
		Group = 16,
		// Token: 0x0400A5A4 RID: 42404
		Opposite = 32,
		// Token: 0x0400A5A5 RID: 42405
		BotPmc = 64
	}
}
