using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Models;
using UnityEngine;

// Token: 0x0200163B RID: 5691
public class GClass2707 : GInterface293, IVaultingRestrictionsModelDebug
{
	// Token: 0x17001C2D RID: 7213
	// (get) Token: 0x0600B491 RID: 46225 RVA: 0x001EF534 File Offset: 0x001ED734
	// (set) Token: 0x0600B492 RID: 46226 RVA: 0x001EF53C File Offset: 0x001ED73C
	public float MinDistantToVault { get; set; } = 0.8f;

	// Token: 0x17001C2E RID: 7214
	// (get) Token: 0x0600B493 RID: 46227 RVA: 0x001EF545 File Offset: 0x001ED745
	// (set) Token: 0x0600B494 RID: 46228 RVA: 0x001EF54D File Offset: 0x001ED74D
	public float MinVaultHeight { get; set; } = 0.19f;

	// Token: 0x17001C2F RID: 7215
	// (get) Token: 0x0600B495 RID: 46229 RVA: 0x001EF556 File Offset: 0x001ED756
	// (set) Token: 0x0600B496 RID: 46230 RVA: 0x001EF55E File Offset: 0x001ED75E
	public float MaxVaultHeight { get; set; } = 1.1f;

	// Token: 0x17001C30 RID: 7216
	// (get) Token: 0x0600B497 RID: 46231 RVA: 0x001EF567 File Offset: 0x001ED767
	// (set) Token: 0x0600B498 RID: 46232 RVA: 0x001EF56F File Offset: 0x001ED76F
	public float MinVaultLength { get; set; }

	// Token: 0x17001C31 RID: 7217
	// (get) Token: 0x0600B499 RID: 46233 RVA: 0x001EF578 File Offset: 0x001ED778
	// (set) Token: 0x0600B49A RID: 46234 RVA: 0x001EF580 File Offset: 0x001ED780
	public float MaxVaultLength { get; set; } = 0.41f;

	// Token: 0x17001C32 RID: 7218
	// (get) Token: 0x0600B49B RID: 46235 RVA: 0x001EF589 File Offset: 0x001ED789
	// (set) Token: 0x0600B49C RID: 46236 RVA: 0x001EF591 File Offset: 0x001ED791
	public float MinClimbHeight { get; set; } = 0.2f;

	// Token: 0x17001C33 RID: 7219
	// (get) Token: 0x0600B49D RID: 46237 RVA: 0x001EF59A File Offset: 0x001ED79A
	// (set) Token: 0x0600B49E RID: 46238 RVA: 0x001EF5A2 File Offset: 0x001ED7A2
	public float MaxClimbHeight { get; set; } = 1.35f;

	// Token: 0x17001C34 RID: 7220
	// (get) Token: 0x0600B49F RID: 46239 RVA: 0x001EF5AB File Offset: 0x001ED7AB
	// (set) Token: 0x0600B4A0 RID: 46240 RVA: 0x001EF5B3 File Offset: 0x001ED7B3
	public float MinClimbLength { get; set; } = 0.41f;

	// Token: 0x17001C35 RID: 7221
	// (get) Token: 0x0600B4A1 RID: 46241 RVA: 0x001EF5BC File Offset: 0x001ED7BC
	// (set) Token: 0x0600B4A2 RID: 46242 RVA: 0x001EF5C4 File Offset: 0x001ED7C4
	public float MaxClimbLength { get; set; } = 10f;

	// Token: 0x17001C36 RID: 7222
	// (get) Token: 0x0600B4A3 RID: 46243 RVA: 0x001EF5CD File Offset: 0x001ED7CD
	public float MaxVaultingHeight
	{
		get
		{
			return Mathf.Max(this.MaxClimbHeight, this.MaxVaultHeight);
		}
	}

	// Token: 0x17001C37 RID: 7223
	// (get) Token: 0x0600B4A4 RID: 46244 RVA: 0x001EF5E0 File Offset: 0x001ED7E0
	public float MaxVaultingLength
	{
		get
		{
			return Mathf.Max(this.MaxClimbLength, this.MaxVaultLength);
		}
	}

	// Token: 0x17001C38 RID: 7224
	// (get) Token: 0x0600B4A5 RID: 46245 RVA: 0x001EF5F3 File Offset: 0x001ED7F3
	public float MinVaultingHeight
	{
		get
		{
			return Mathf.Min(this.MinClimbHeight, this.MinVaultHeight);
		}
	}

	// Token: 0x17001C39 RID: 7225
	// (get) Token: 0x0600B4A6 RID: 46246 RVA: 0x001EF606 File Offset: 0x001ED806
	public float MinVaultingLength
	{
		get
		{
			return Mathf.Min(this.MinClimbLength, this.MinVaultLength);
		}
	}

	// Token: 0x040090F4 RID: 37108
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x040090F5 RID: 37109
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x040090F6 RID: 37110
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x040090F7 RID: 37111
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;

	// Token: 0x040090F8 RID: 37112
	[CompilerGenerated]
	[NonSerialized]
	public float Float_4;

	// Token: 0x040090F9 RID: 37113
	[CompilerGenerated]
	[NonSerialized]
	public float Float_5;

	// Token: 0x040090FA RID: 37114
	[CompilerGenerated]
	[NonSerialized]
	public float Float_6;

	// Token: 0x040090FB RID: 37115
	[CompilerGenerated]
	[NonSerialized]
	public float Float_7;

	// Token: 0x040090FC RID: 37116
	[CompilerGenerated]
	[NonSerialized]
	public float Float_8;
}
