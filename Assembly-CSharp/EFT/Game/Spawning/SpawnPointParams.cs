using System;

namespace EFT.Game.Spawning
{
	// Token: 0x02001BD7 RID: 7127
	public struct SpawnPointParams
	{
		// Token: 0x0400A5CF RID: 42447
		public string Id;

		// Token: 0x0400A5D0 RID: 42448
		public ClassVector3 Position;

		// Token: 0x0400A5D1 RID: 42449
		public float Rotation;

		// Token: 0x0400A5D2 RID: 42450
		public EPlayerSideMask Sides;

		// Token: 0x0400A5D3 RID: 42451
		public ESpawnCategoryMask Categories;

		// Token: 0x0400A5D4 RID: 42452
		public string Infiltration;

		// Token: 0x0400A5D5 RID: 42453
		public string BotZoneName;

		// Token: 0x0400A5D6 RID: 42454
		public float DelayToCanSpawnSec;

		// Token: 0x0400A5D7 RID: 42455
		public ISpawnColliderParams ColliderParams;

		// Token: 0x0400A5D8 RID: 42456
		public int CorePointId;
	}
}
