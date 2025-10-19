using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Quests;
using Newtonsoft.Json;

// Token: 0x02001C57 RID: 7255
public abstract class GClass3652 : GClass3651
{
	// Token: 0x0600DBBC RID: 56252 RVA: 0x002095BF File Offset: 0x002077BF
	public GClass3652()
	{
	}

	// Token: 0x0600DBBD RID: 56253 RVA: 0x002095C7 File Offset: 0x002077C7
	public GClass3652(IReadOnlyList<GClass3651> conditions)
	{
		this.Conditions = conditions;
	}

	// Token: 0x17002612 RID: 9746
	// (get) Token: 0x0600DBBE RID: 56254
	public abstract ELogicalCompareMethod LogicalCompareMethod { get; }

	// Token: 0x17002613 RID: 9747
	// (get) Token: 0x0600DBBF RID: 56255 RVA: 0x002095D6 File Offset: 0x002077D6
	// (set) Token: 0x0600DBC0 RID: 56256 RVA: 0x002095DE File Offset: 0x002077DE
	[JsonProperty("Conditions")]
	public IReadOnlyList<GClass3651> Conditions { get; set; }

	// Token: 0x0600DBC1 RID: 56257 RVA: 0x002095E7 File Offset: 0x002077E7
	public override bool Test(GInterface460 context)
	{
		return this.Conditions.IsNullOrEmpty<GClass3651>() || this.LogicalCompareMethod.CompareConditions(this.Conditions, context);
	}

	// Token: 0x0600DBC2 RID: 56258 RVA: 0x0020960A File Offset: 0x0020780A
	public override string ToString()
	{
		return string.Format("{0}: {1},", "LogicalCompareMethod", this.LogicalCompareMethod) + "\nConditions: " + this.Conditions.EnumerableToString(", ");
	}

	// Token: 0x0400A7A2 RID: 42914
	[CompilerGenerated]
	[NonSerialized]
	public IReadOnlyList<GClass3651> IreadOnlyList_0;
}
