using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Dialogs;
using Newtonsoft.Json;

// Token: 0x02001C5E RID: 7262
public class GClass3660 : GClass3651
{
	// Token: 0x0600DBFE RID: 56318 RVA: 0x002098B4 File Offset: 0x00207AB4
	public GClass3660()
	{
	}

	// Token: 0x0600DBFF RID: 56319 RVA: 0x002098BC File Offset: 0x00207ABC
	public GClass3660(MongoID traderId)
	{
		this.TraderId = traderId;
	}

	// Token: 0x17002628 RID: 9768
	// (get) Token: 0x0600DC00 RID: 56320 RVA: 0x002098CB File Offset: 0x00207ACB
	// (set) Token: 0x0600DC01 RID: 56321 RVA: 0x002098D3 File Offset: 0x00207AD3
	[JsonProperty("traderId")]
	public MongoID TraderId { get; set; }

	// Token: 0x17002629 RID: 9769
	// (get) Token: 0x0600DC02 RID: 56322 RVA: 0x002098DC File Offset: 0x00207ADC
	public override EDialogConditionType Type
	{
		get
		{
			return EDialogConditionType.CurrentTrader;
		}
	}

	// Token: 0x0600DC03 RID: 56323 RVA: 0x002098E0 File Offset: 0x00207AE0
	public override bool Test(GInterface460 context)
	{
		return context.Trader.Id == this.TraderId;
	}

	// Token: 0x0400A7B2 RID: 42930
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;
}
