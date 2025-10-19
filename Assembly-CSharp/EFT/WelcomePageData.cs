using System;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x020012E6 RID: 4838
	[Serializable]
	public struct WelcomePageData
	{
		// Token: 0x04007EAB RID: 32427
		[JsonProperty("titleLocaleKey")]
		public string titleLocaleKey;

		// Token: 0x04007EAC RID: 32428
		[JsonProperty("timeLocaleKey")]
		public string timeLocaleKey;

		// Token: 0x04007EAD RID: 32429
		[JsonProperty("descriptionLocaleKey")]
		public string descriptionLocaleKey;
	}
}
