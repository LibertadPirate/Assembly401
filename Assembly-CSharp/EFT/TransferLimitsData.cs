using System;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x0200127F RID: 4735
	[Serializable]
	public class TransferLimitsData
	{
		// Token: 0x04007C23 RID: 31779
		[JsonProperty("nextResetTime")]
		public int nextResetTime;

		// Token: 0x04007C24 RID: 31780
		[JsonProperty("remainingLimit")]
		public int remainingLimit;

		// Token: 0x04007C25 RID: 31781
		[JsonProperty("totalLimit")]
		public int totalLimit;

		// Token: 0x04007C26 RID: 31782
		[JsonProperty("resetInterval")]
		public int resetInterval;
	}
}
