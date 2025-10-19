using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Models;

// Token: 0x02001645 RID: 5701
public struct GStruct324
{
	// Token: 0x17001C83 RID: 7299
	// (get) Token: 0x0600B51F RID: 46367 RVA: 0x001EF817 File Offset: 0x001EDA17
	// (set) Token: 0x0600B520 RID: 46368 RVA: 0x001EF81F File Offset: 0x001EDA1F
	public float SteppingLengthX { readonly get; set; }

	// Token: 0x17001C84 RID: 7300
	// (get) Token: 0x0600B521 RID: 46369 RVA: 0x001EF828 File Offset: 0x001EDA28
	// (set) Token: 0x0600B522 RID: 46370 RVA: 0x001EF830 File Offset: 0x001EDA30
	public float GridOffsetZ { readonly get; set; }

	// Token: 0x17001C85 RID: 7301
	// (get) Token: 0x0600B523 RID: 46371 RVA: 0x001EF839 File Offset: 0x001EDA39
	// (set) Token: 0x0600B524 RID: 46372 RVA: 0x001EF841 File Offset: 0x001EDA41
	public VaultingPoint MaxWeightPoint { readonly get; set; }

	// Token: 0x17001C86 RID: 7302
	// (get) Token: 0x0600B525 RID: 46373 RVA: 0x001EF84A File Offset: 0x001EDA4A
	// (set) Token: 0x0600B526 RID: 46374 RVA: 0x001EF852 File Offset: 0x001EDA52
	public List<VaultingPoint> ForwardHitPoints { readonly get; set; }

	// Token: 0x17001C87 RID: 7303
	// (get) Token: 0x0600B527 RID: 46375 RVA: 0x001EF85B File Offset: 0x001EDA5B
	// (set) Token: 0x0600B528 RID: 46376 RVA: 0x001EF863 File Offset: 0x001EDA63
	public List<VaultingPoint> VerticalHitPoints { readonly get; set; }

	// Token: 0x0400911B RID: 37147
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400911C RID: 37148
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400911D RID: 37149
	[CompilerGenerated]
	[NonSerialized]
	public VaultingPoint VaultingPoint_0;

	// Token: 0x0400911E RID: 37150
	[CompilerGenerated]
	[NonSerialized]
	public List<VaultingPoint> List_0;

	// Token: 0x0400911F RID: 37151
	[CompilerGenerated]
	[NonSerialized]
	public List<VaultingPoint> List_1;
}
