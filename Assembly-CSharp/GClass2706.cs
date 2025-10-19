using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting;
using EFT.Vaulting.Models;

// Token: 0x02001637 RID: 5687
public class GClass2706 : GInterface292, IGridSettingsModelDebug
{
	// Token: 0x0600B45E RID: 46174 RVA: 0x0051E3EC File Offset: 0x0051C5EC
	public GClass2706(IVaultingSettings settings)
	{
		if (settings == null)
		{
			return;
		}
		this.GridSizeX = settings.GridSettings.GridSizeX;
		this.GridSizeY = settings.GridSettings.GridSizeY;
		this.GridSizeZ = settings.GridSettings.GridSizeZ;
		this.SteppingLengthX = settings.GridSettings.SteppingLengthX;
		this.SteppingLengthY = settings.GridSettings.SteppingLengthY;
		this.SteppingLengthZ = settings.GridSettings.SteppingLengthZ;
		this.GridOffsetX = settings.GridSettings.GridOffsetX;
		this.GridOffsetY = settings.GridSettings.GridOffsetY;
		this.GridOffsetZ = settings.GridSettings.GridOffsetZ;
		this.OffsetFactor = settings.GridSettings.OffsetFactor;
	}

	// Token: 0x17001C0F RID: 7183
	// (get) Token: 0x0600B45F RID: 46175 RVA: 0x001EF48A File Offset: 0x001ED68A
	// (set) Token: 0x0600B460 RID: 46176 RVA: 0x001EF492 File Offset: 0x001ED692
	public float GridSizeX { get; set; }

	// Token: 0x17001C10 RID: 7184
	// (get) Token: 0x0600B461 RID: 46177 RVA: 0x001EF49B File Offset: 0x001ED69B
	// (set) Token: 0x0600B462 RID: 46178 RVA: 0x001EF4A3 File Offset: 0x001ED6A3
	public float GridSizeY { get; set; } = 1.8f;

	// Token: 0x17001C11 RID: 7185
	// (get) Token: 0x0600B463 RID: 46179 RVA: 0x001EF4AC File Offset: 0x001ED6AC
	// (set) Token: 0x0600B464 RID: 46180 RVA: 0x001EF4B4 File Offset: 0x001ED6B4
	public float GridSizeZ { get; set; } = 1.5f;

	// Token: 0x17001C12 RID: 7186
	// (get) Token: 0x0600B465 RID: 46181 RVA: 0x001EF4BD File Offset: 0x001ED6BD
	// (set) Token: 0x0600B466 RID: 46182 RVA: 0x001EF4C5 File Offset: 0x001ED6C5
	public float SteppingLengthX { get; set; } = 0.1f;

	// Token: 0x17001C13 RID: 7187
	// (get) Token: 0x0600B467 RID: 46183 RVA: 0x001EF4CE File Offset: 0x001ED6CE
	// (set) Token: 0x0600B468 RID: 46184 RVA: 0x001EF4D6 File Offset: 0x001ED6D6
	public float SteppingLengthY { get; set; } = 0.1f;

	// Token: 0x17001C14 RID: 7188
	// (get) Token: 0x0600B469 RID: 46185 RVA: 0x001EF4DF File Offset: 0x001ED6DF
	// (set) Token: 0x0600B46A RID: 46186 RVA: 0x001EF4E7 File Offset: 0x001ED6E7
	public float SteppingLengthZ { get; set; } = 0.1f;

	// Token: 0x17001C15 RID: 7189
	// (get) Token: 0x0600B46B RID: 46187 RVA: 0x001EF4F0 File Offset: 0x001ED6F0
	// (set) Token: 0x0600B46C RID: 46188 RVA: 0x001EF4F8 File Offset: 0x001ED6F8
	public float GridOffsetX { get; set; }

	// Token: 0x17001C16 RID: 7190
	// (get) Token: 0x0600B46D RID: 46189 RVA: 0x001EF501 File Offset: 0x001ED701
	// (set) Token: 0x0600B46E RID: 46190 RVA: 0x001EF509 File Offset: 0x001ED709
	public float GridOffsetY { get; set; }

	// Token: 0x17001C17 RID: 7191
	// (get) Token: 0x0600B46F RID: 46191 RVA: 0x001EF512 File Offset: 0x001ED712
	// (set) Token: 0x0600B470 RID: 46192 RVA: 0x001EF51A File Offset: 0x001ED71A
	public float GridOffsetZ { get; set; }

	// Token: 0x17001C18 RID: 7192
	// (get) Token: 0x0600B471 RID: 46193 RVA: 0x001EF523 File Offset: 0x001ED723
	// (set) Token: 0x0600B472 RID: 46194 RVA: 0x001EF52B File Offset: 0x001ED72B
	public float OffsetFactor { get; set; } = 0.1f;

	// Token: 0x040090E5 RID: 37093
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x040090E6 RID: 37094
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x040090E7 RID: 37095
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x040090E8 RID: 37096
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;

	// Token: 0x040090E9 RID: 37097
	[CompilerGenerated]
	[NonSerialized]
	public float Float_4;

	// Token: 0x040090EA RID: 37098
	[CompilerGenerated]
	[NonSerialized]
	public float Float_5;

	// Token: 0x040090EB RID: 37099
	[CompilerGenerated]
	[NonSerialized]
	public float Float_6;

	// Token: 0x040090EC RID: 37100
	[CompilerGenerated]
	[NonSerialized]
	public float Float_7;

	// Token: 0x040090ED RID: 37101
	[CompilerGenerated]
	[NonSerialized]
	public float Float_8;

	// Token: 0x040090EE RID: 37102
	[CompilerGenerated]
	[NonSerialized]
	public float Float_9;
}
