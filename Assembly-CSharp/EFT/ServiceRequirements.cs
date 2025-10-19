using System;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x02000F80 RID: 3968
	[Serializable]
	public class ServiceRequirements
	{
		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x06007C4B RID: 31819 RVA: 0x001CAFFF File Offset: 0x001C91FF
		// (set) Token: 0x06007C4C RID: 31820 RVA: 0x001CB007 File Offset: 0x001C9207
		[JsonProperty("CompletedQuests")]
		public QuestDictionaryClass<string> CompletedQuests { get; set; }

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x06007C4D RID: 31821 RVA: 0x001CB010 File Offset: 0x001C9210
		// (set) Token: 0x06007C4E RID: 31822 RVA: 0x001CB018 File Offset: 0x001C9218
		[JsonProperty("Standings")]
		public GClass2638<float> Standings { get; set; }

		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x06007C4F RID: 31823 RVA: 0x001CB021 File Offset: 0x001C9221
		// (set) Token: 0x06007C50 RID: 31824 RVA: 0x001CB029 File Offset: 0x001C9229
		[JsonProperty("Side")]
		public ESideType SideType { get; set; }
	}
}
