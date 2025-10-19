using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C46 RID: 7238
public abstract class GClass3637 : GClass3632
{
	// Token: 0x170025F3 RID: 9715
	// (get) Token: 0x0600DB73 RID: 56179 RVA: 0x002092BB File Offset: 0x002074BB
	// (set) Token: 0x0600DB74 RID: 56180 RVA: 0x002092C3 File Offset: 0x002074C3
	[JsonProperty("conditionId")]
	public MongoID? ConditionId { get; set; }

	// Token: 0x0600DB75 RID: 56181 RVA: 0x002092CC File Offset: 0x002074CC
	public GClass3637()
	{
	}

	// Token: 0x0400A789 RID: 42889
	[CompilerGenerated]
	[NonSerialized]
	public MongoID? Nullable_0;
}
