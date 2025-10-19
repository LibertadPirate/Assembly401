using System;
using EFT.Vaulting;
using UnityEngine;

// Token: 0x02001655 RID: 5717
public class GClass2713 : GInterface301
{
	// Token: 0x0600B589 RID: 46473 RVA: 0x0051F1E8 File Offset: 0x0051D3E8
	public GClass2713(GInterface304 model, Transform gridRoot, IVaultingSettings settings)
	{
		this.Ginterface304_0 = model;
		this.Transform_0 = gridRoot;
		this.ImovesSettings_0 = settings.MovesSettings;
		this.Gclass2674_0 = new GClass2674(this.Ginterface304_0, this.Transform_0, this.ImovesSettings_0.VaultSettings);
		this.Gclass2673_0 = new GClass2673(this.Ginterface304_0, this.Transform_0, this.ImovesSettings_0.ClimbSettings);
		this.Float_0 = Mathf.Min(Mathf.Min(this.Gclass2674_0.Settings.MoveRestrictions.MinHeight, this.Gclass2674_0.Settings.AutoMoveRestrictions.MinHeight), Mathf.Min(this.Gclass2673_0.Settings.MoveRestrictions.MinHeight, this.Gclass2673_0.Settings.AutoMoveRestrictions.MinHeight));
		this.Float_1 = Mathf.Max(Mathf.Max(this.Gclass2674_0.Settings.MoveRestrictions.MaxHeight, this.Gclass2674_0.Settings.AutoMoveRestrictions.MaxHeight), Mathf.Max(this.Gclass2673_0.Settings.MoveRestrictions.MaxHeight, this.Gclass2673_0.Settings.AutoMoveRestrictions.MaxHeight));
		this.Float_2 = Mathf.Min(Mathf.Min(this.Gclass2674_0.Settings.MoveRestrictions.MinLength, this.Gclass2674_0.Settings.AutoMoveRestrictions.MinLength), Mathf.Min(this.Gclass2673_0.Settings.MoveRestrictions.MinLength, this.Gclass2673_0.Settings.AutoMoveRestrictions.MinLength));
		this.Float_3 = Mathf.Max(Mathf.Max(this.Gclass2674_0.Settings.MoveRestrictions.MaxLength, this.Gclass2674_0.Settings.AutoMoveRestrictions.MaxLength), Mathf.Max(this.Gclass2673_0.Settings.MoveRestrictions.MaxLength, this.Gclass2673_0.Settings.AutoMoveRestrictions.MaxLength));
	}

	// Token: 0x17001CB3 RID: 7347
	// (get) Token: 0x0600B58A RID: 46474 RVA: 0x001EFB76 File Offset: 0x001EDD76
	public float MinVaultingHeight
	{
		get
		{
			return this.Float_0;
		}
	}

	// Token: 0x17001CB4 RID: 7348
	// (get) Token: 0x0600B58B RID: 46475 RVA: 0x001EFB7E File Offset: 0x001EDD7E
	public float MaxVaultingHeight
	{
		get
		{
			return this.Float_1;
		}
	}

	// Token: 0x17001CB5 RID: 7349
	// (get) Token: 0x0600B58C RID: 46476 RVA: 0x001EFB86 File Offset: 0x001EDD86
	public float MinVaultingLength
	{
		get
		{
			return this.Float_2;
		}
	}

	// Token: 0x17001CB6 RID: 7350
	// (get) Token: 0x0600B58D RID: 46477 RVA: 0x001EFB8E File Offset: 0x001EDD8E
	public float MaxVaultingLength
	{
		get
		{
			return this.Float_3;
		}
	}

	// Token: 0x17001CB7 RID: 7351
	// (get) Token: 0x0600B58E RID: 46478 RVA: 0x001EFB96 File Offset: 0x001EDD96
	public GInterface282 VaultState
	{
		get
		{
			return this.Gclass2674_0;
		}
	}

	// Token: 0x17001CB8 RID: 7352
	// (get) Token: 0x0600B58F RID: 46479 RVA: 0x001EFB9E File Offset: 0x001EDD9E
	public GInterface282 ClimbState
	{
		get
		{
			return this.Gclass2673_0;
		}
	}

	// Token: 0x0400914B RID: 37195
	[NonSerialized]
	public GInterface304 Ginterface304_0;

	// Token: 0x0400914C RID: 37196
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x0400914D RID: 37197
	[NonSerialized]
	public IMovesSettings ImovesSettings_0;

	// Token: 0x0400914E RID: 37198
	[NonSerialized]
	public GClass2674 Gclass2674_0;

	// Token: 0x0400914F RID: 37199
	[NonSerialized]
	public GClass2673 Gclass2673_0;

	// Token: 0x04009150 RID: 37200
	[NonSerialized]
	public float Float_0;

	// Token: 0x04009151 RID: 37201
	[NonSerialized]
	public float Float_1;

	// Token: 0x04009152 RID: 37202
	[NonSerialized]
	public float Float_2;

	// Token: 0x04009153 RID: 37203
	[NonSerialized]
	public float Float_3;
}
