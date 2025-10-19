using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

// Token: 0x020021BC RID: 8636
public class GClass4071 : GClass4070
{
	// Token: 0x17002C89 RID: 11401
	// (get) Token: 0x06010C18 RID: 68632 RVA: 0x0022E3B4 File Offset: 0x0022C5B4
	// (set) Token: 0x06010C19 RID: 68633 RVA: 0x0022E3BC File Offset: 0x0022C5BC
	[JsonProperty("animationId")]
	public override string Key { get; set; }

	// Token: 0x17002C8A RID: 11402
	// (get) Token: 0x06010C1A RID: 68634 RVA: 0x0022E3C5 File Offset: 0x0022C5C5
	// (set) Token: 0x06010C1B RID: 68635 RVA: 0x0022E3CD File Offset: 0x0022C5CD
	[JsonProperty("speed")]
	public float AnimSpeed { get; set; } = -1f;

	// Token: 0x0400CD71 RID: 52593
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;

	// Token: 0x0400CD72 RID: 52594
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;
}
