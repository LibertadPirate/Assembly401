using System;
using System.Runtime.CompilerServices;
using EFT.Quests;

// Token: 0x02002136 RID: 8502
public struct GStruct458
{
	// Token: 0x17002BFB RID: 11259
	// (get) Token: 0x06010987 RID: 67975 RVA: 0x0022CA84 File Offset: 0x0022AC84
	// (set) Token: 0x06010988 RID: 67976 RVA: 0x0022CA8C File Offset: 0x0022AC8C
	public int identity { readonly get; set; }

	// Token: 0x17002BFC RID: 11260
	// (get) Token: 0x06010989 RID: 67977 RVA: 0x0022CA95 File Offset: 0x0022AC95
	// (set) Token: 0x0601098A RID: 67978 RVA: 0x0022CA9D File Offset: 0x0022AC9D
	public object testValue { readonly get; set; }

	// Token: 0x0601098B RID: 67979 RVA: 0x0022CAA6 File Offset: 0x0022ACA6
	public GStruct458(params object[] fields)
	{
		this = default(GStruct458);
		this.identity = Condition.CalculateIdentity(fields);
		this.testValue = 0;
	}

	// Token: 0x0601098C RID: 67980 RVA: 0x0022CAC7 File Offset: 0x0022ACC7
	public GStruct458 Test(object value)
	{
		this.testValue = value;
		return this;
	}

	// Token: 0x0400CBFD RID: 52221
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400CBFE RID: 52222
	[CompilerGenerated]
	[NonSerialized]
	public object Object_0;
}
