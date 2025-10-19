using System;
using EFT.Dialogs;
using Newtonsoft.Json;

// Token: 0x02001C53 RID: 7251
[JsonObject(MemberSerialization.OptIn)]
[JsonConverter(typeof(GClass3663))]
public abstract class GClass3651 : GInterface515<GInterface460>
{
	// Token: 0x1700260B RID: 9739
	// (get) Token: 0x0600DBAA RID: 56234
	[JsonProperty("type")]
	public abstract EDialogConditionType Type { get; }

	// Token: 0x0600DBAB RID: 56235
	public abstract bool Test(GInterface460 context);

	// Token: 0x0600DBAC RID: 56236 RVA: 0x0020953B File Offset: 0x0020773B
	public GClass3651()
	{
	}
}
