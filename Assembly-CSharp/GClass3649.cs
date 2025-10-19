using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C4C RID: 7244
public class GClass3649
{
	// Token: 0x0600DB8A RID: 56202 RVA: 0x002093A1 File Offset: 0x002075A1
	public GClass3649(MongoID id, int value)
	{
		this.Id = id;
		this.Value = value;
	}

	// Token: 0x170025FD RID: 9725
	// (get) Token: 0x0600DB8B RID: 56203 RVA: 0x002093B7 File Offset: 0x002075B7
	// (set) Token: 0x0600DB8C RID: 56204 RVA: 0x002093BF File Offset: 0x002075BF
	[JsonProperty("id")]
	public MongoID Id { get; set; }

	// Token: 0x170025FE RID: 9726
	// (get) Token: 0x0600DB8D RID: 56205 RVA: 0x002093C8 File Offset: 0x002075C8
	// (set) Token: 0x0600DB8E RID: 56206 RVA: 0x002093D0 File Offset: 0x002075D0
	[JsonProperty("value")]
	public int Value { get; set; }

	// Token: 0x0400A78D RID: 42893
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x0400A78E RID: 42894
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;
}
