using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Quests;
using Newtonsoft.Json;

// Token: 0x02001C21 RID: 7201
public class GClass3605
{
	// Token: 0x0600DA5F RID: 55903 RVA: 0x002088AA File Offset: 0x00206AAA
	[JsonConstructor]
	public GClass3605([JsonProperty("id")] MongoID id, [JsonProperty("operator")] ELogicalCompareMethod compareMethod, [JsonProperty("conditions")] IReadOnlyList<GClass3606> conditions)
	{
		this.Id = id;
		this.CompareMethod = compareMethod;
		this.Conditions = conditions;
	}

	// Token: 0x1700258F RID: 9615
	// (get) Token: 0x0600DA60 RID: 55904 RVA: 0x002088C7 File Offset: 0x00206AC7
	// (set) Token: 0x0600DA61 RID: 55905 RVA: 0x002088CF File Offset: 0x00206ACF
	[JsonProperty("id")]
	public MongoID Id { get; set; }

	// Token: 0x17002590 RID: 9616
	// (get) Token: 0x0600DA62 RID: 55906 RVA: 0x002088D8 File Offset: 0x00206AD8
	// (set) Token: 0x0600DA63 RID: 55907 RVA: 0x002088E0 File Offset: 0x00206AE0
	[JsonProperty("operator")]
	public ELogicalCompareMethod CompareMethod { get; set; }

	// Token: 0x17002591 RID: 9617
	// (get) Token: 0x0600DA64 RID: 55908 RVA: 0x002088E9 File Offset: 0x00206AE9
	// (set) Token: 0x0600DA65 RID: 55909 RVA: 0x002088F1 File Offset: 0x00206AF1
	[JsonProperty("conditions")]
	public IReadOnlyList<GClass3606> Conditions { get; set; }

	// Token: 0x0400A722 RID: 42786
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x0400A723 RID: 42787
	[CompilerGenerated]
	[NonSerialized]
	public ELogicalCompareMethod ElogicalCompareMethod_0;

	// Token: 0x0400A724 RID: 42788
	[CompilerGenerated]
	[NonSerialized]
	public IReadOnlyList<GClass3606> IreadOnlyList_0;
}
