using System;

namespace EFT.Game.Spawning
{
	// Token: 0x02001BC7 RID: 7111
	[Flags]
	public enum ESpawnCategoryMask
	{
		// Token: 0x0400A5A7 RID: 42407
		None = 0,
		// Token: 0x0400A5A8 RID: 42408
		Player = 1,
		// Token: 0x0400A5A9 RID: 42409
		Bot = 2,
		// Token: 0x0400A5AA RID: 42410
		Boss = 4,
		// Token: 0x0400A5AB RID: 42411
		Coop = 8,
		// Token: 0x0400A5AC RID: 42412
		Group = 16,
		// Token: 0x0400A5AD RID: 42413
		Opposite = 32,
		// Token: 0x0400A5AE RID: 42414
		BotPmc = 64,
		// Token: 0x0400A5AF RID: 42415
		All = 71
	}
}
