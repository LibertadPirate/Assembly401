using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

// Token: 0x02001C43 RID: 7235
public abstract class GClass3630 : GClass3629
{
	// Token: 0x170025EC RID: 9708
	// (get) Token: 0x0600DB63 RID: 56163 RVA: 0x0020923F File Offset: 0x0020743F
	// (set) Token: 0x0600DB64 RID: 56164 RVA: 0x00209247 File Offset: 0x00207447
	[JsonProperty("needNotification")]
	public bool Notify { get; set; }

	// Token: 0x0600DB65 RID: 56165 RVA: 0x00209250 File Offset: 0x00207450
	public GClass3630()
	{
	}

	// Token: 0x0400A785 RID: 42885
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;
}
