using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Dialogs;
using EFT.Quests;
using Newtonsoft.Json;

// Token: 0x02001C55 RID: 7253
public class GClass3653 : GClass3652
{
	// Token: 0x0600DBB1 RID: 56241 RVA: 0x00209558 File Offset: 0x00207758
	public GClass3653()
	{
	}

	// Token: 0x0600DBB2 RID: 56242 RVA: 0x00209560 File Offset: 0x00207760
	public GClass3653(IReadOnlyList<GClass3654> conditions, GClass3664 random = null) : base(conditions)
	{
		this.Random = random;
	}

	// Token: 0x1700260D RID: 9741
	// (get) Token: 0x0600DBB3 RID: 56243 RVA: 0x00209570 File Offset: 0x00207770
	// (set) Token: 0x0600DBB4 RID: 56244 RVA: 0x00209578 File Offset: 0x00207778
	[JsonProperty("Random", DefaultValueHandling = DefaultValueHandling.Ignore)]
	public GClass3664 Random { get; set; }

	// Token: 0x1700260E RID: 9742
	// (get) Token: 0x0600DBB5 RID: 56245 RVA: 0x00209581 File Offset: 0x00207781
	public override ELogicalCompareMethod LogicalCompareMethod
	{
		get
		{
			return ELogicalCompareMethod.Or;
		}
	}

	// Token: 0x1700260F RID: 9743
	// (get) Token: 0x0600DBB6 RID: 56246 RVA: 0x00209584 File Offset: 0x00207784
	public override EDialogConditionType Type
	{
		get
		{
			return EDialogConditionType.MainLogicalGroup;
		}
	}

	// Token: 0x0600DBB7 RID: 56247 RVA: 0x00209587 File Offset: 0x00207787
	public override bool Test(GInterface460 context)
	{
		return (this.Random == null || this.Random.Test(context)) && base.Test(context);
	}

	// Token: 0x0400A7A1 RID: 42913
	[CompilerGenerated]
	[NonSerialized]
	public GClass3664 Gclass3664_0;
}
