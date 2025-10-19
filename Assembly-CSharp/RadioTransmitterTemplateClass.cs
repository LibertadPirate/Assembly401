using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

// Token: 0x020019EF RID: 6639
public class RadioTransmitterTemplateClass : SpecItemTemplateClass, GInterface410
{
	// Token: 0x170021EB RID: 8683
	// (get) Token: 0x0600CB43 RID: 52035 RVA: 0x001FE26D File Offset: 0x001FC46D
	// (set) Token: 0x0600CB44 RID: 52036 RVA: 0x001FE275 File Offset: 0x001FC475
	[JsonProperty("IsEncoded")]
	public bool IsEncoded { get; set; }

	// Token: 0x04009EB4 RID: 40628
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
