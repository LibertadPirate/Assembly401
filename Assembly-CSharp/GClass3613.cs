using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C28 RID: 7208
public class GClass3613 : GClass3606
{
	// Token: 0x170025A5 RID: 9637
	// (get) Token: 0x0600DA92 RID: 55954 RVA: 0x00208A99 File Offset: 0x00206C99
	// (set) Token: 0x0600DA93 RID: 55955 RVA: 0x00208AA1 File Offset: 0x00206CA1
	[JsonProperty("traderId")]
	public MongoID TraderId { get; set; }

	// Token: 0x170025A6 RID: 9638
	// (get) Token: 0x0600DA94 RID: 55956 RVA: 0x00208AAA File Offset: 0x00206CAA
	// (set) Token: 0x0600DA95 RID: 55957 RVA: 0x00208AB2 File Offset: 0x00206CB2
	[JsonProperty("value")]
	public bool HasHewQuest { get; set; }

	// Token: 0x170025A7 RID: 9639
	// (get) Token: 0x0600DA96 RID: 55958 RVA: 0x00208ABB File Offset: 0x00206CBB
	public override GClass3606.EConditionType Type
	{
		get
		{
			return GClass3606.EConditionType.HasNewQuests;
		}
	}

	// Token: 0x0600DA97 RID: 55959 RVA: 0x00208ABE File Offset: 0x00206CBE
	public override GClass3651 ToDialogCondition()
	{
		return new GClass3656(this.TraderId, this.HasHewQuest);
	}

	// Token: 0x0400A732 RID: 42802
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_1;

	// Token: 0x0400A733 RID: 42803
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
