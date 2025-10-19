using System;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001C27 RID: 7207
public class GClass3612 : GClass3606
{
	// Token: 0x170025A3 RID: 9635
	// (get) Token: 0x0600DA8D RID: 55949 RVA: 0x00208A70 File Offset: 0x00206C70
	// (set) Token: 0x0600DA8E RID: 55950 RVA: 0x00208A78 File Offset: 0x00206C78
	[JsonProperty("traderId")]
	public MongoID TraderId { get; set; }

	// Token: 0x170025A4 RID: 9636
	// (get) Token: 0x0600DA8F RID: 55951 RVA: 0x00208A81 File Offset: 0x00206C81
	public override GClass3606.EConditionType Type
	{
		get
		{
			return GClass3606.EConditionType.CurrentTrader;
		}
	}

	// Token: 0x0600DA90 RID: 55952 RVA: 0x00208A84 File Offset: 0x00206C84
	public override GClass3651 ToDialogCondition()
	{
		return new GClass3660(this.TraderId);
	}

	// Token: 0x0400A731 RID: 42801
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_1;
}
