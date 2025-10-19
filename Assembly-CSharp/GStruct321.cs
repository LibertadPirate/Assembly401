using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Models;

// Token: 0x02001642 RID: 5698
public struct GStruct321
{
	// Token: 0x17001C76 RID: 7286
	// (get) Token: 0x0600B505 RID: 46341 RVA: 0x001EF73A File Offset: 0x001ED93A
	// (set) Token: 0x0600B506 RID: 46342 RVA: 0x001EF742 File Offset: 0x001ED942
	public float GridSteppingZ { readonly get; set; }

	// Token: 0x17001C77 RID: 7287
	// (get) Token: 0x0600B507 RID: 46343 RVA: 0x001EF74B File Offset: 0x001ED94B
	// (set) Token: 0x0600B508 RID: 46344 RVA: 0x001EF753 File Offset: 0x001ED953
	public VaultingPoint MaxWeightPoint { readonly get; set; }

	// Token: 0x17001C78 RID: 7288
	// (get) Token: 0x0600B509 RID: 46345 RVA: 0x001EF75C File Offset: 0x001ED95C
	// (set) Token: 0x0600B50A RID: 46346 RVA: 0x001EF764 File Offset: 0x001ED964
	public List<VaultingPoint> VerticalHitPoints { readonly get; set; }

	// Token: 0x0400910E RID: 37134
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400910F RID: 37135
	[CompilerGenerated]
	[NonSerialized]
	public VaultingPoint VaultingPoint_0;

	// Token: 0x04009110 RID: 37136
	[CompilerGenerated]
	[NonSerialized]
	public List<VaultingPoint> List_0;
}
