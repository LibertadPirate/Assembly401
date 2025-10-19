using System;

namespace EFT
{
	// Token: 0x0200117D RID: 4477
	[Serializable]
	public class WildSpawnSupports
	{
		// Token: 0x06008D94 RID: 36244 RVA: 0x004A2CF0 File Offset: 0x004A0EF0
		public WildSpawnSupports Copy()
		{
			WildSpawnSupports wildSpawnSupports = new WildSpawnSupports();
			wildSpawnSupports.BossEscortType = this.BossEscortType;
			wildSpawnSupports.BossEscortAmount = this.BossEscortAmount;
			string[] array = new string[this.BossEscortDifficult.Length];
			for (int i = 0; i < this.BossEscortDifficult.Length; i++)
			{
				string text = this.BossEscortDifficult[i];
				array[i] = text;
			}
			wildSpawnSupports.BossEscortDifficult = array;
			return wildSpawnSupports;
		}

		// Token: 0x040074C8 RID: 29896
		public WildSpawnType BossEscortType;

		// Token: 0x040074C9 RID: 29897
		public int BossEscortAmount;

		// Token: 0x040074CA RID: 29898
		public string[] BossEscortDifficult;
	}
}
