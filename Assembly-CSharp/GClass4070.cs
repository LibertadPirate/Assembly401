using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

// Token: 0x020021BB RID: 8635
public abstract class GClass4070 : GClass4069
{
	// Token: 0x17002C88 RID: 11400
	// (get) Token: 0x06010C15 RID: 68629 RVA: 0x0022E39B File Offset: 0x0022C59B
	// (set) Token: 0x06010C16 RID: 68630 RVA: 0x0022E3A3 File Offset: 0x0022C5A3
	[JsonProperty("key")]
	public virtual string Key { get; set; }

	// Token: 0x06010C17 RID: 68631 RVA: 0x0022E3AC File Offset: 0x0022C5AC
	public GClass4070()
	{
	}

	// Token: 0x0400CD70 RID: 52592
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
