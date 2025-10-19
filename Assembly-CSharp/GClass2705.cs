using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Models;

// Token: 0x02001634 RID: 5684
public class GClass2705 : GInterface291, IAutomaticVaultingModelDebug
{
	// Token: 0x17001BF1 RID: 7153
	// (get) Token: 0x0600B42B RID: 46123 RVA: 0x001EF3E0 File Offset: 0x001ED5E0
	// (set) Token: 0x0600B42C RID: 46124 RVA: 0x001EF3E8 File Offset: 0x001ED5E8
	public float MinVaultHeight { get; set; } = 0.19f;

	// Token: 0x17001BF2 RID: 7154
	// (get) Token: 0x0600B42D RID: 46125 RVA: 0x001EF3F1 File Offset: 0x001ED5F1
	// (set) Token: 0x0600B42E RID: 46126 RVA: 0x001EF3F9 File Offset: 0x001ED5F9
	public float MaxVaultHeight { get; set; } = 0.41f;

	// Token: 0x17001BF3 RID: 7155
	// (get) Token: 0x0600B42F RID: 46127 RVA: 0x001EF402 File Offset: 0x001ED602
	// (set) Token: 0x0600B430 RID: 46128 RVA: 0x001EF40A File Offset: 0x001ED60A
	public float MinVaultLength { get; set; }

	// Token: 0x17001BF4 RID: 7156
	// (get) Token: 0x0600B431 RID: 46129 RVA: 0x001EF413 File Offset: 0x001ED613
	// (set) Token: 0x0600B432 RID: 46130 RVA: 0x001EF41B File Offset: 0x001ED61B
	public float MaxVaultLength { get; set; } = 0.41f;

	// Token: 0x17001BF5 RID: 7157
	// (get) Token: 0x0600B433 RID: 46131 RVA: 0x001EF424 File Offset: 0x001ED624
	// (set) Token: 0x0600B434 RID: 46132 RVA: 0x001EF42C File Offset: 0x001ED62C
	public float MinClimbHeight { get; set; } = 0.19f;

	// Token: 0x17001BF6 RID: 7158
	// (get) Token: 0x0600B435 RID: 46133 RVA: 0x001EF435 File Offset: 0x001ED635
	// (set) Token: 0x0600B436 RID: 46134 RVA: 0x001EF43D File Offset: 0x001ED63D
	public float MaxClimbHeight { get; set; } = 0.41f;

	// Token: 0x17001BF7 RID: 7159
	// (get) Token: 0x0600B437 RID: 46135 RVA: 0x001EF446 File Offset: 0x001ED646
	// (set) Token: 0x0600B438 RID: 46136 RVA: 0x001EF44E File Offset: 0x001ED64E
	public float MinClimbLength { get; set; } = 0.41f;

	// Token: 0x17001BF8 RID: 7160
	// (get) Token: 0x0600B439 RID: 46137 RVA: 0x001EF457 File Offset: 0x001ED657
	// (set) Token: 0x0600B43A RID: 46138 RVA: 0x001EF45F File Offset: 0x001ED65F
	public float MaxClimbLength { get; set; } = 10f;

	// Token: 0x17001BF9 RID: 7161
	// (get) Token: 0x0600B43B RID: 46139 RVA: 0x001EF468 File Offset: 0x001ED668
	// (set) Token: 0x0600B43C RID: 46140 RVA: 0x001EF470 File Offset: 0x001ED670
	public bool IsEnableAutoVault { get; set; } = true;

	// Token: 0x17001BFA RID: 7162
	// (get) Token: 0x0600B43D RID: 46141 RVA: 0x001EF479 File Offset: 0x001ED679
	// (set) Token: 0x0600B43E RID: 46142 RVA: 0x001EF481 File Offset: 0x001ED681
	public bool IsEnableAutoClimb { get; set; } = true;

	// Token: 0x040090DB RID: 37083
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x040090DC RID: 37084
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x040090DD RID: 37085
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x040090DE RID: 37086
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;

	// Token: 0x040090DF RID: 37087
	[CompilerGenerated]
	[NonSerialized]
	public float Float_4;

	// Token: 0x040090E0 RID: 37088
	[CompilerGenerated]
	[NonSerialized]
	public float Float_5;

	// Token: 0x040090E1 RID: 37089
	[CompilerGenerated]
	[NonSerialized]
	public float Float_6;

	// Token: 0x040090E2 RID: 37090
	[CompilerGenerated]
	[NonSerialized]
	public float Float_7;

	// Token: 0x040090E3 RID: 37091
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040090E4 RID: 37092
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;
}
