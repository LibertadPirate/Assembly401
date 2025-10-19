using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Dialogs;
using Newtonsoft.Json;

// Token: 0x02001C59 RID: 7257
public class GClass3656 : GClass3651
{
	// Token: 0x0600DBCD RID: 56269 RVA: 0x0020969B File Offset: 0x0020789B
	public GClass3656(MongoID traderId, bool value)
	{
		this.TraderId = traderId;
		this.Value = value;
	}

	// Token: 0x0600DBCE RID: 56270 RVA: 0x002096B1 File Offset: 0x002078B1
	public GClass3656()
	{
	}

	// Token: 0x17002618 RID: 9752
	// (get) Token: 0x0600DBCF RID: 56271 RVA: 0x002096B9 File Offset: 0x002078B9
	// (set) Token: 0x0600DBD0 RID: 56272 RVA: 0x002096C1 File Offset: 0x002078C1
	[JsonProperty("Value")]
	public bool Value { get; set; }

	// Token: 0x17002619 RID: 9753
	// (get) Token: 0x0600DBD1 RID: 56273 RVA: 0x002096CA File Offset: 0x002078CA
	// (set) Token: 0x0600DBD2 RID: 56274 RVA: 0x002096D2 File Offset: 0x002078D2
	[JsonProperty("TraderId")]
	public MongoID TraderId { get; set; }

	// Token: 0x1700261A RID: 9754
	// (get) Token: 0x0600DBD3 RID: 56275 RVA: 0x002096DB File Offset: 0x002078DB
	public override EDialogConditionType Type
	{
		get
		{
			return EDialogConditionType.HasNewQuests;
		}
	}

	// Token: 0x0600DBD4 RID: 56276 RVA: 0x00583278 File Offset: 0x00581478
	public override bool Test(GInterface460 context)
	{
		bool flag = context.QuestController.NewQuests(context.Trader.Id).Any<QuestClass>();
		return this.Value == flag;
	}

	// Token: 0x0600DBD5 RID: 56277 RVA: 0x002096DE File Offset: 0x002078DE
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}", new object[]
		{
			"TraderId",
			this.TraderId,
			"Value",
			this.Value
		});
	}

	// Token: 0x0400A7A6 RID: 42918
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A7A7 RID: 42919
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;
}
