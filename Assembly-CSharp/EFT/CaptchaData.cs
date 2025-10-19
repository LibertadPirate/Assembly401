using System;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x0200127C RID: 4732
	[Serializable]
	public class CaptchaData
	{
		// Token: 0x04007C19 RID: 31769
		[JsonProperty("code")]
		public string Code;

		// Token: 0x04007C1A RID: 31770
		[JsonProperty("items")]
		public string[] Items;

		// Token: 0x04007C1B RID: 31771
		[JsonProperty("title")]
		public string Title;

		// Token: 0x04007C1C RID: 31772
		[JsonProperty("description")]
		public string Description;

		// Token: 0x04007C1D RID: 31773
		[JsonProperty("type")]
		public string Type;
	}
}
