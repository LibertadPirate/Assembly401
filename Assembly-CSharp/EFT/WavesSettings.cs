using System;
using EFT.Bots;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x0200101C RID: 4124
	[Serializable]
	public struct WavesSettings
	{
		// Token: 0x06007FD1 RID: 32721 RVA: 0x001CD0F5 File Offset: 0x001CB2F5
		public WavesSettings(EBotAmount botAmount, EBotDifficulty botDifficulty, bool isBosses, bool isTaggedAndCursed)
		{
			this.BotAmount = botAmount;
			this.BotDifficulty = botDifficulty;
			this.IsBosses = isBosses;
			this.IsTaggedAndCursed = isTaggedAndCursed;
		}

		// Token: 0x04006C03 RID: 27651
		[JsonProperty("botAmount")]
		public EBotAmount BotAmount;

		// Token: 0x04006C04 RID: 27652
		[JsonProperty("botDifficulty")]
		public EBotDifficulty BotDifficulty;

		// Token: 0x04006C05 RID: 27653
		[JsonProperty("isBosses")]
		public bool IsBosses;

		// Token: 0x04006C06 RID: 27654
		[JsonProperty("isTaggedAndCursed")]
		public bool IsTaggedAndCursed;
	}
}
