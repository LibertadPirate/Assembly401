using System;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x020013E3 RID: 5091
	public class QteResult
	{
		// Token: 0x17001851 RID: 6225
		// (get) Token: 0x0600A3B8 RID: 41912 RVA: 0x001E4B57 File Offset: 0x001E2D57
		// (set) Token: 0x0600A3B9 RID: 41913 RVA: 0x001E4B5F File Offset: 0x001E2D5F
		[JsonProperty("Energy")]
		public float Energy { get; set; }

		// Token: 0x17001852 RID: 6226
		// (get) Token: 0x0600A3BA RID: 41914 RVA: 0x001E4B68 File Offset: 0x001E2D68
		// (set) Token: 0x0600A3BB RID: 41915 RVA: 0x001E4B70 File Offset: 0x001E2D70
		[JsonProperty("Hydration")]
		public float Hydration { get; set; }

		// Token: 0x17001853 RID: 6227
		// (get) Token: 0x0600A3BC RID: 41916 RVA: 0x001E4B79 File Offset: 0x001E2D79
		// (set) Token: 0x0600A3BD RID: 41917 RVA: 0x001E4B81 File Offset: 0x001E2D81
		[JsonProperty("RewardsRange")]
		public QteEffect[] Effects { get; set; }
	}
}
