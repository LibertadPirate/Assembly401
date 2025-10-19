using System;
using System.Collections.Generic;
using EFT.Quests;
using Newtonsoft.Json;

// Token: 0x02001C2A RID: 7210
public class GClass3614
{
	// Token: 0x0600DA9E RID: 55966 RVA: 0x00208AF2 File Offset: 0x00206CF2
	public GClass3614()
	{
		this.Operator = ELogicalCompareMethod.And;
		this.List = Array.Empty<GClass3606>();
	}

	// Token: 0x0600DA9F RID: 55967 RVA: 0x00208B0C File Offset: 0x00206D0C
	[JsonConstructor]
	public GClass3614([JsonProperty("operator")] ELogicalCompareMethod comparator, [JsonProperty("conditions")] IReadOnlyList<GClass3606> list)
	{
		this.Operator = comparator;
		this.List = list;
	}

	// Token: 0x0400A735 RID: 42805
	public readonly ELogicalCompareMethod Operator;

	// Token: 0x0400A736 RID: 42806
	public readonly IReadOnlyList<GClass3606> List;
}
