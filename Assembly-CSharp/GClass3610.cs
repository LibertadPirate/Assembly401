using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Quests;
using Newtonsoft.Json;

// Token: 0x02001C25 RID: 7205
public class GClass3610 : GClass3606
{
	// Token: 0x1700259D RID: 9629
	// (get) Token: 0x0600DA7F RID: 55935 RVA: 0x002089EF File Offset: 0x00206BEF
	// (set) Token: 0x0600DA80 RID: 55936 RVA: 0x002089F7 File Offset: 0x00206BF7
	[JsonProperty("traderId")]
	public MongoID TraderId { get; set; }

	// Token: 0x1700259E RID: 9630
	// (get) Token: 0x0600DA81 RID: 55937 RVA: 0x00208A00 File Offset: 0x00206C00
	// (set) Token: 0x0600DA82 RID: 55938 RVA: 0x00208A08 File Offset: 0x00206C08
	[JsonProperty("operator")]
	public ECompareMethod CompareMethod { get; set; }

	// Token: 0x1700259F RID: 9631
	// (get) Token: 0x0600DA83 RID: 55939 RVA: 0x00208A11 File Offset: 0x00206C11
	// (set) Token: 0x0600DA84 RID: 55940 RVA: 0x00208A19 File Offset: 0x00206C19
	[JsonProperty("reputationValue")]
	public float Value { get; set; }

	// Token: 0x170025A0 RID: 9632
	// (get) Token: 0x0600DA85 RID: 55941 RVA: 0x00208A22 File Offset: 0x00206C22
	public override GClass3606.EConditionType Type
	{
		get
		{
			return GClass3606.EConditionType.TraderReputation;
		}
	}

	// Token: 0x0600DA86 RID: 55942 RVA: 0x00208A25 File Offset: 0x00206C25
	public override GClass3651 ToDialogCondition()
	{
		return new GClass3661(this.TraderId, this.CompareMethod, (double)this.Value);
	}

	// Token: 0x0400A72D RID: 42797
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_1;

	// Token: 0x0400A72E RID: 42798
	[CompilerGenerated]
	[NonSerialized]
	public ECompareMethod EcompareMethod_0;

	// Token: 0x0400A72F RID: 42799
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;
}
