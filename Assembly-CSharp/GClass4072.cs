using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

// Token: 0x020021BD RID: 8637
public class GClass4072 : GClass4070
{
	// Token: 0x17002C8B RID: 11403
	// (get) Token: 0x06010C1D RID: 68637 RVA: 0x0022E3E9 File Offset: 0x0022C5E9
	// (set) Token: 0x06010C1E RID: 68638 RVA: 0x0022E3F1 File Offset: 0x0022C5F1
	[JsonProperty("lipSyncId")]
	public override string Key { get; set; }

	// Token: 0x17002C8C RID: 11404
	// (get) Token: 0x06010C1F RID: 68639 RVA: 0x0022E3FA File Offset: 0x0022C5FA
	// (set) Token: 0x06010C20 RID: 68640 RVA: 0x0022E402 File Offset: 0x0022C602
	[JsonProperty("volume")]
	public float Volume { get; set; } = 1f;

	// Token: 0x0400CD73 RID: 52595
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;

	// Token: 0x0400CD74 RID: 52596
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;
}
