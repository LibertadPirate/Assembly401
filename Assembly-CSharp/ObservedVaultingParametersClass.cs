using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting;
using UnityEngine;

// Token: 0x020015FB RID: 5627
public class ObservedVaultingParametersClass : IVaultingParameters
{
	// Token: 0x17001BA0 RID: 7072
	// (get) Token: 0x0600B215 RID: 45589 RVA: 0x001EE28A File Offset: 0x001EC48A
	// (set) Token: 0x0600B216 RID: 45590 RVA: 0x001EE292 File Offset: 0x001EC492
	public float VaultingSpeed { get; set; }

	// Token: 0x17001BA1 RID: 7073
	// (get) Token: 0x0600B217 RID: 45591 RVA: 0x001EE29B File Offset: 0x001EC49B
	// (set) Token: 0x0600B218 RID: 45592 RVA: 0x001EE2A3 File Offset: 0x001EC4A3
	public float VaultingLength { get; set; }

	// Token: 0x17001BA2 RID: 7074
	// (get) Token: 0x0600B219 RID: 45593 RVA: 0x001EE2AC File Offset: 0x001EC4AC
	// (set) Token: 0x0600B21A RID: 45594 RVA: 0x001EE2B4 File Offset: 0x001EC4B4
	public float VaultingHeight { get; set; }

	// Token: 0x17001BA3 RID: 7075
	// (get) Token: 0x0600B21B RID: 45595 RVA: 0x001EE2BD File Offset: 0x001EC4BD
	// (set) Token: 0x0600B21C RID: 45596 RVA: 0x001EE2C5 File Offset: 0x001EC4C5
	public float BehindObstacleRatio { get; set; }

	// Token: 0x17001BA4 RID: 7076
	// (get) Token: 0x0600B21D RID: 45597 RVA: 0x001EE2CE File Offset: 0x001EC4CE
	// (set) Token: 0x0600B21E RID: 45598 RVA: 0x001EE2D6 File Offset: 0x001EC4D6
	public float AbsoluteForwardVelocity { get; set; }

	// Token: 0x17001BA5 RID: 7077
	// (get) Token: 0x0600B21F RID: 45599 RVA: 0x001EE2DF File Offset: 0x001EC4DF
	// (set) Token: 0x0600B220 RID: 45600 RVA: 0x001EE2E7 File Offset: 0x001EC4E7
	public Vector3 MaxWeightPointPosition { get; set; }

	// Token: 0x0600B221 RID: 45601 RVA: 0x001EE2F0 File Offset: 0x001EC4F0
	public EVaultingStrategy GetVaultingStrategy()
	{
		return EVaultingStrategy.None;
	}

	// Token: 0x0600B222 RID: 45602 RVA: 0x001EE2F3 File Offset: 0x001EC4F3
	public EVaultingStrategy GetAutoVaultingStrategy()
	{
		return EVaultingStrategy.None;
	}

	// Token: 0x04008FD0 RID: 36816
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04008FD1 RID: 36817
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x04008FD2 RID: 36818
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x04008FD3 RID: 36819
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;

	// Token: 0x04008FD4 RID: 36820
	[CompilerGenerated]
	[NonSerialized]
	public float Float_4;

	// Token: 0x04008FD5 RID: 36821
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;
}
