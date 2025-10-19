using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Models;
using UnityEngine;

// Token: 0x02001621 RID: 5665
public struct GStruct316
{
	// Token: 0x17001BE6 RID: 7142
	// (get) Token: 0x0600B399 RID: 45977 RVA: 0x001EEDC0 File Offset: 0x001ECFC0
	// (set) Token: 0x0600B39A RID: 45978 RVA: 0x001EEDC8 File Offset: 0x001ECFC8
	public Vector3 RootGridPosition { readonly get; set; }

	// Token: 0x17001BE7 RID: 7143
	// (get) Token: 0x0600B39B RID: 45979 RVA: 0x001EEDD1 File Offset: 0x001ECFD1
	// (set) Token: 0x0600B39C RID: 45980 RVA: 0x001EEDD9 File Offset: 0x001ECFD9
	public List<Vector3> FrontFromPositions { readonly get; set; }

	// Token: 0x17001BE8 RID: 7144
	// (get) Token: 0x0600B39D RID: 45981 RVA: 0x001EEDE2 File Offset: 0x001ECFE2
	// (set) Token: 0x0600B39E RID: 45982 RVA: 0x001EEDEA File Offset: 0x001ECFEA
	public List<Vector3> TopFromPositions { readonly get; set; }

	// Token: 0x17001BE9 RID: 7145
	// (get) Token: 0x0600B39F RID: 45983 RVA: 0x001EEDF3 File Offset: 0x001ECFF3
	// (set) Token: 0x0600B3A0 RID: 45984 RVA: 0x001EEDFB File Offset: 0x001ECFFB
	public List<VaultingPoint> HitPointsXY { readonly get; set; }

	// Token: 0x17001BEA RID: 7146
	// (get) Token: 0x0600B3A1 RID: 45985 RVA: 0x001EEE04 File Offset: 0x001ED004
	// (set) Token: 0x0600B3A2 RID: 45986 RVA: 0x001EEE0C File Offset: 0x001ED00C
	public List<VaultingPoint> HitPointsYZ { readonly get; set; }

	// Token: 0x17001BEB RID: 7147
	// (get) Token: 0x0600B3A3 RID: 45987 RVA: 0x001EEE15 File Offset: 0x001ED015
	// (set) Token: 0x0600B3A4 RID: 45988 RVA: 0x001EEE1D File Offset: 0x001ED01D
	public VaultingPoint MaxWeightPoint { readonly get; set; }

	// Token: 0x0400909C RID: 37020
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400909D RID: 37021
	[CompilerGenerated]
	[NonSerialized]
	public List<Vector3> List_0;

	// Token: 0x0400909E RID: 37022
	[CompilerGenerated]
	[NonSerialized]
	public List<Vector3> List_1;

	// Token: 0x0400909F RID: 37023
	[CompilerGenerated]
	[NonSerialized]
	public List<VaultingPoint> List_2;

	// Token: 0x040090A0 RID: 37024
	[CompilerGenerated]
	[NonSerialized]
	public List<VaultingPoint> List_3;

	// Token: 0x040090A1 RID: 37025
	[CompilerGenerated]
	[NonSerialized]
	public VaultingPoint VaultingPoint_0;
}
