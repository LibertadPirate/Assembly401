using System;
using Newtonsoft.Json;

namespace EFT.Bots
{
	// Token: 0x02001C14 RID: 7188
	[Serializable]
	public struct BotControllerSettings
	{
		// Token: 0x17002583 RID: 9603
		// (get) Token: 0x0600DA36 RID: 55862 RVA: 0x0020874A File Offset: 0x0020694A
		[JsonIgnore]
		public bool IsEnabled
		{
			get
			{
				return this.BotAmount != EBotAmount.NoBots;
			}
		}

		// Token: 0x0600DA37 RID: 55863 RVA: 0x00208758 File Offset: 0x00206958
		public BotControllerSettings(bool isScavWars, EBotAmount botAmount = EBotAmount.AsOnline, EBossType bossType = EBossType.AsOnline, string[] excludedBosses = null)
		{
			this.IsScavWars = isScavWars;
			this.BotAmount = botAmount;
			this.BossType = bossType;
			this.ExcludedBosses = excludedBosses;
		}

		// Token: 0x0400A6F8 RID: 42744
		[JsonProperty("isScavWars")]
		public bool IsScavWars;

		// Token: 0x0400A6F9 RID: 42745
		[JsonProperty("botAmount")]
		public EBotAmount BotAmount;

		// Token: 0x0400A6FA RID: 42746
		[JsonIgnore]
		public EBossType BossType;

		// Token: 0x0400A6FB RID: 42747
		[JsonIgnore]
		public string[] ExcludedBosses;
	}
}
