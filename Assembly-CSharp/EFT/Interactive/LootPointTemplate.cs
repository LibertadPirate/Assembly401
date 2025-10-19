using System;
using Newtonsoft.Json;

namespace EFT.Interactive
{
	// Token: 0x02001D09 RID: 7433
	[Serializable]
	public class LootPointTemplate
	{
		// Token: 0x0400AC10 RID: 44048
		[JsonProperty("id")]
		public string Id;

		// Token: 0x0400AC11 RID: 44049
		[JsonProperty("systemName")]
		public string Name;

		// Token: 0x0400AC12 RID: 44050
		[JsonProperty("filterInclusive")]
		public string[] FilterInclusive;

		// Token: 0x0400AC13 RID: 44051
		[JsonProperty("filterExclusive")]
		public string[] FilterExclusive;
	}
}
