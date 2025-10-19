using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C1B RID: 7195
[JsonObject(MemberSerialization.OptIn)]
public class GClass3600
{
	// Token: 0x17002586 RID: 9606
	// (get) Token: 0x0600DA43 RID: 55875 RVA: 0x002087DD File Offset: 0x002069DD
	[JsonProperty("id")]
	public MongoID ID { get; }

	// Token: 0x17002587 RID: 9607
	// (get) Token: 0x0600DA44 RID: 55876 RVA: 0x002087E5 File Offset: 0x002069E5
	[JsonProperty("targetId")]
	public MongoID TargetID { get; }

	// Token: 0x0600DA45 RID: 55877 RVA: 0x002087ED File Offset: 0x002069ED
	[JsonConstructor]
	public GClass3600([JsonProperty("id")] MongoID id, [JsonProperty("targetId")] MongoID targetID)
	{
		this.ID = id;
		this.TargetID = targetID;
	}

	// Token: 0x0400A711 RID: 42769
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x0400A712 RID: 42770
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_1;
}
