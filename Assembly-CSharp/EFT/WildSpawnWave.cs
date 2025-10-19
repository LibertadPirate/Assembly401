using System;

namespace EFT
{
	// Token: 0x0200117E RID: 4478
	[Serializable]
	public class WildSpawnWave
	{
		// Token: 0x17001583 RID: 5507
		// (get) Token: 0x06008D96 RID: 36246 RVA: 0x001D6F27 File Offset: 0x001D5127
		// (set) Token: 0x06008D97 RID: 36247 RVA: 0x001D6F2F File Offset: 0x001D512F
		public BotDifficulty BotDifficulty
		{
			get
			{
				return this._botDifficulty;
			}
			set
			{
				this._botDifficulty = value;
				this.BotPreset = this._botDifficulty.ToString();
			}
		}

		// Token: 0x06008D98 RID: 36248 RVA: 0x004A2D54 File Offset: 0x004A0F54
		public WildSpawnWave Copy()
		{
			return new WildSpawnWave
			{
				BotSide = this.BotSide,
				time_min = this.time_min,
				time_max = this.time_max,
				slots_min = this.slots_min,
				slots_max = this.slots_max,
				SpawnPoints = this.SpawnPoints,
				WildSpawnType = this.WildSpawnType,
				isPlayers = this.isPlayers,
				ChanceGroup = this.ChanceGroup,
				KeepZoneOnSpawn = this.KeepZoneOnSpawn
			};
		}

		// Token: 0x06008D99 RID: 36249 RVA: 0x001D6F4F File Offset: 0x001D514F
		public BotDifficulty GetDifficulty()
		{
			return (BotDifficulty)Enum.Parse(typeof(BotDifficulty), this.BotPreset);
		}

		// Token: 0x040074CB RID: 29899
		public int time_min;

		// Token: 0x040074CC RID: 29900
		public int time_max;

		// Token: 0x040074CD RID: 29901
		public int slots_min;

		// Token: 0x040074CE RID: 29902
		public int slots_max;

		// Token: 0x040074CF RID: 29903
		public string SpawnPoints;

		// Token: 0x040074D0 RID: 29904
		public EPlayerSide BotSide = EPlayerSide.Savage;

		// Token: 0x040074D1 RID: 29905
		public WildSpawnType WildSpawnType;

		// Token: 0x040074D2 RID: 29906
		public BotDifficulty _botDifficulty;

		// Token: 0x040074D3 RID: 29907
		public bool isPlayers;

		// Token: 0x040074D4 RID: 29908
		public string BotPreset = BotDifficulty.normal.ToString();

		// Token: 0x040074D5 RID: 29909
		public float ChanceGroup;

		// Token: 0x040074D6 RID: 29910
		public bool KeepZoneOnSpawn;
	}
}
