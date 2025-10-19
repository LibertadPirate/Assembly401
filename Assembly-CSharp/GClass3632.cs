using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

// Token: 0x02001C45 RID: 7237
public abstract class GClass3632 : GClass3630
{
	// Token: 0x170025F1 RID: 9713
	// (get) Token: 0x0600DB6F RID: 56175 RVA: 0x0020929F File Offset: 0x0020749F
	// (set) Token: 0x0600DB70 RID: 56176 RVA: 0x002092A7 File Offset: 0x002074A7
	[JsonProperty("questId")]
	public string QuestId { get; set; }

	// Token: 0x170025F2 RID: 9714
	// (get) Token: 0x0600DB71 RID: 56177 RVA: 0x002092B0 File Offset: 0x002074B0
	public override bool Queued
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600DB72 RID: 56178 RVA: 0x002092B3 File Offset: 0x002074B3
	public GClass3632()
	{
	}

	// Token: 0x0400A788 RID: 42888
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
