using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Quests;
using Newtonsoft.Json;

// Token: 0x02001C1F RID: 7199
public class GClass3603
{
	// Token: 0x0600DA54 RID: 55892 RVA: 0x00208831 File Offset: 0x00206A31
	[JsonConstructor]
	public GClass3603([JsonProperty("id")] MongoID id, [JsonProperty("operator")] ELogicalCompareMethod compareMethod, [JsonProperty("conditions")] IReadOnlyList<GClass3605> subGroups)
	{
		this.Id = id;
		this.CompareMethod = compareMethod;
		this.SubGroups = subGroups;
	}

	// Token: 0x1700258B RID: 9611
	// (get) Token: 0x0600DA55 RID: 55893 RVA: 0x0020884E File Offset: 0x00206A4E
	// (set) Token: 0x0600DA56 RID: 55894 RVA: 0x00208856 File Offset: 0x00206A56
	[JsonProperty("id")]
	public MongoID Id { get; set; }

	// Token: 0x1700258C RID: 9612
	// (get) Token: 0x0600DA57 RID: 55895 RVA: 0x0020885F File Offset: 0x00206A5F
	// (set) Token: 0x0600DA58 RID: 55896 RVA: 0x00208867 File Offset: 0x00206A67
	[JsonProperty("operator")]
	public ELogicalCompareMethod CompareMethod { get; set; }

	// Token: 0x1700258D RID: 9613
	// (get) Token: 0x0600DA59 RID: 55897 RVA: 0x00208870 File Offset: 0x00206A70
	// (set) Token: 0x0600DA5A RID: 55898 RVA: 0x00208878 File Offset: 0x00206A78
	[JsonProperty("conditions")]
	public IReadOnlyList<GClass3605> SubGroups { get; set; }

	// Token: 0x0600DA5B RID: 55899 RVA: 0x00208881 File Offset: 0x00206A81
	public IEnumerable<T> GetConditions<T>() where T : GClass3606
	{
		GClass3603.Class2610<T> @class = new GClass3603.Class2610<T>(-2);
		@class.gclass3603_0 = this;
		return @class;
	}

	// Token: 0x0400A71E RID: 42782
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x0400A71F RID: 42783
	[CompilerGenerated]
	[NonSerialized]
	public ELogicalCompareMethod ElogicalCompareMethod_0;

	// Token: 0x0400A720 RID: 42784
	[CompilerGenerated]
	[NonSerialized]
	public IReadOnlyList<GClass3605> IreadOnlyList_0;
}
