using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Dialogs;
using EFT.Quests;
using Newtonsoft.Json;

// Token: 0x02001C5F RID: 7263
public class GClass3661 : GClass3651
{
	// Token: 0x0600DC04 RID: 56324 RVA: 0x002098FD File Offset: 0x00207AFD
	public GClass3661(MongoID traderId, ECompareMethod compareMethod, double reputationValue)
	{
		this.TraderId = traderId;
		this.CompareMethod = compareMethod;
		this.ReputationValue = reputationValue;
	}

	// Token: 0x0600DC05 RID: 56325 RVA: 0x0020991A File Offset: 0x00207B1A
	public GClass3661()
	{
	}

	// Token: 0x1700262A RID: 9770
	// (get) Token: 0x0600DC06 RID: 56326 RVA: 0x00209922 File Offset: 0x00207B22
	// (set) Token: 0x0600DC07 RID: 56327 RVA: 0x0020992A File Offset: 0x00207B2A
	[JsonProperty("TraderId")]
	public MongoID TraderId { get; set; }

	// Token: 0x1700262B RID: 9771
	// (get) Token: 0x0600DC08 RID: 56328 RVA: 0x00209933 File Offset: 0x00207B33
	// (set) Token: 0x0600DC09 RID: 56329 RVA: 0x0020993B File Offset: 0x00207B3B
	[JsonProperty("Operator")]
	public ECompareMethod CompareMethod { get; set; }

	// Token: 0x1700262C RID: 9772
	// (get) Token: 0x0600DC0A RID: 56330 RVA: 0x00209944 File Offset: 0x00207B44
	// (set) Token: 0x0600DC0B RID: 56331 RVA: 0x0020994C File Offset: 0x00207B4C
	[JsonProperty("ReputationValue")]
	public double ReputationValue { get; set; }

	// Token: 0x1700262D RID: 9773
	// (get) Token: 0x0600DC0C RID: 56332 RVA: 0x00209955 File Offset: 0x00207B55
	public override EDialogConditionType Type
	{
		get
		{
			return EDialogConditionType.TraderReputation;
		}
	}

	// Token: 0x0600DC0D RID: 56333 RVA: 0x0058351C File Offset: 0x0058171C
	public override bool Test(GInterface460 context)
	{
		Profile.TraderInfo traderInfo;
		return ((context != null) ? context.TradersInfo : null) != null && context.TradersInfo.TryGetValue(this.TraderId, out traderInfo) && this.CompareMethod.Compare(traderInfo.Standing, this.ReputationValue);
	}

	// Token: 0x0600DC0E RID: 56334 RVA: 0x00583568 File Offset: 0x00581768
	public override string ToString()
	{
		return string.Format("{0}: {1}, ", "TraderId", this.TraderId) + string.Format("{0}: {1}, ", "CompareMethod", this.CompareMethod) + string.Format("{0}: {1}", "ReputationValue", this.ReputationValue);
	}

	// Token: 0x0400A7B3 RID: 42931
	[CompilerGenerated]
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x0400A7B4 RID: 42932
	[CompilerGenerated]
	[NonSerialized]
	public ECompareMethod EcompareMethod_0;

	// Token: 0x0400A7B5 RID: 42933
	[CompilerGenerated]
	[NonSerialized]
	public double Double_0;
}
