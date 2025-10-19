using System;
using Newtonsoft.Json;

namespace EFT.Quests
{
	// Token: 0x02002130 RID: 8496
	[JsonConverter(typeof(GClass1866<ECompareMethod>))]
	public enum ECompareMethod
	{
		// Token: 0x0400CBEC RID: 52204
		[GAttribute24(">=")]
		MoreOrEqual,
		// Token: 0x0400CBED RID: 52205
		[GAttribute24("==")]
		Equal,
		// Token: 0x0400CBEE RID: 52206
		[GAttribute24("!=")]
		NotEqual,
		// Token: 0x0400CBEF RID: 52207
		[GAttribute24(">")]
		More,
		// Token: 0x0400CBF0 RID: 52208
		[GAttribute24("<")]
		Less,
		// Token: 0x0400CBF1 RID: 52209
		[GAttribute24("<=")]
		LessOrEqual
	}
}
