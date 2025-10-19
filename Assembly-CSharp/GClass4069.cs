using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

// Token: 0x020021BA RID: 8634
[JsonObject(MemberSerialization.OptIn)]
public abstract class GClass4069
{
	// Token: 0x17002C86 RID: 11398
	// (get) Token: 0x06010C10 RID: 68624 RVA: 0x0022E371 File Offset: 0x0022C571
	// (set) Token: 0x06010C11 RID: 68625 RVA: 0x0022E379 File Offset: 0x0022C579
	[JsonProperty("start")]
	public float Start { get; set; }

	// Token: 0x17002C87 RID: 11399
	// (get) Token: 0x06010C12 RID: 68626 RVA: 0x0022E382 File Offset: 0x0022C582
	// (set) Token: 0x06010C13 RID: 68627 RVA: 0x0022E38A File Offset: 0x0022C58A
	[JsonProperty("end")]
	public float End { get; set; }

	// Token: 0x06010C14 RID: 68628 RVA: 0x0022E393 File Offset: 0x0022C593
	public GClass4069()
	{
	}

	// Token: 0x0400CD6E RID: 52590
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400CD6F RID: 52591
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;
}
