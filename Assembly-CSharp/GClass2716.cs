using System;
using System.Runtime.CompilerServices;
using EFT.Vaulting;
using EFT.Vaulting.Models;
using UnityEngine;

// Token: 0x0200165D RID: 5725
public class GClass2716 : GInterface304, IVaultingModelDebug
{
	// Token: 0x0600B5B5 RID: 46517 RVA: 0x0051F818 File Offset: 0x0051DA18
	public GClass2716(IVaultingSettings vaultingGlobalSettings, GInterface283 vaultingContext)
	{
		this.Ginterface283_0 = vaultingContext;
		this.Transform_0 = this.Ginterface283_0.VaultingGridRoot;
		this.IvaultingSettings_0 = vaultingGlobalSettings;
		this.Gclass2709_0 = new GClass2709(this.Transform_0);
		this.Gclass2706_0 = new GClass2706(this.IvaultingSettings_0);
		this.Gclass2707_0 = new GClass2707();
		this.Gclass2714_0 = new GClass2714(this.Transform_0);
		this.Gclass2710_0 = new GClass2710(this.Transform_0);
		this.Gclass2711_0 = new GClass2711(this.Transform_0, new Func<bool>(this.method_0));
		this.Gclass2705_0 = new GClass2705();
		this.Gclass2708_0 = new GClass2708();
		this.Gclass2713_0 = new GClass2713(this, this.Transform_0, vaultingGlobalSettings);
		this.Gclass2715_0 = new GClass2715(this.Transform_0, this.Gclass2713_0);
		this.Gclass2712_0 = new GClass2712(this.Transform_0);
	}

	// Token: 0x17001CCC RID: 7372
	// (get) Token: 0x0600B5B6 RID: 46518 RVA: 0x001EFC6E File Offset: 0x001EDE6E
	public GInterface297 GridPointsModel
	{
		get
		{
			return this.Gclass2709_0;
		}
	}

	// Token: 0x17001CCD RID: 7373
	// (get) Token: 0x0600B5B7 RID: 46519 RVA: 0x001EFC76 File Offset: 0x001EDE76
	public GInterface292 GridSettingsModel
	{
		get
		{
			return this.Gclass2706_0;
		}
	}

	// Token: 0x17001CCE RID: 7374
	// (get) Token: 0x0600B5B8 RID: 46520 RVA: 0x001EFC7E File Offset: 0x001EDE7E
	public GInterface293 VaultingRestrictionsModel
	{
		get
		{
			return this.Gclass2707_0;
		}
	}

	// Token: 0x17001CCF RID: 7375
	// (get) Token: 0x0600B5B9 RID: 46521 RVA: 0x001EFC86 File Offset: 0x001EDE86
	public GInterface302 VaultingStateModel
	{
		get
		{
			return this.Gclass2714_0;
		}
	}

	// Token: 0x17001CD0 RID: 7376
	// (get) Token: 0x0600B5BA RID: 46522 RVA: 0x001EFC8E File Offset: 0x001EDE8E
	public GInterface298 GridRootMoverModel
	{
		get
		{
			return this.Gclass2710_0;
		}
	}

	// Token: 0x17001CD1 RID: 7377
	// (get) Token: 0x0600B5BB RID: 46523 RVA: 0x001EFC96 File Offset: 0x001EDE96
	public GInterface299 ObstacleCalculatorModel
	{
		get
		{
			return this.Gclass2711_0;
		}
	}

	// Token: 0x17001CD2 RID: 7378
	// (get) Token: 0x0600B5BC RID: 46524 RVA: 0x001EFC9E File Offset: 0x001EDE9E
	public GInterface291 AutomaticVaultingModel
	{
		get
		{
			return this.Gclass2705_0;
		}
	}

	// Token: 0x17001CD3 RID: 7379
	// (get) Token: 0x0600B5BD RID: 46525 RVA: 0x001EFCA6 File Offset: 0x001EDEA6
	public GInterface296 SurfaceApproximatorModel
	{
		get
		{
			return this.Gclass2708_0;
		}
	}

	// Token: 0x17001CD4 RID: 7380
	// (get) Token: 0x0600B5BE RID: 46526 RVA: 0x001EFCAE File Offset: 0x001EDEAE
	public GInterface301 VaultingStatesModel
	{
		get
		{
			return this.Gclass2713_0;
		}
	}

	// Token: 0x17001CD5 RID: 7381
	// (get) Token: 0x0600B5BF RID: 46527 RVA: 0x001EFCB6 File Offset: 0x001EDEB6
	public GInterface303 WeightCalculatorModel
	{
		get
		{
			return this.Gclass2715_0;
		}
	}

	// Token: 0x17001CD6 RID: 7382
	// (get) Token: 0x0600B5C0 RID: 46528 RVA: 0x001EFCBE File Offset: 0x001EDEBE
	public GInterface300 StairsCalculatorModel
	{
		get
		{
			return this.Gclass2712_0;
		}
	}

	// Token: 0x17001CD7 RID: 7383
	// (get) Token: 0x0600B5C1 RID: 46529 RVA: 0x001EFCC6 File Offset: 0x001EDEC6
	public IGridPointsModelDebug GridPointsModelDebug
	{
		get
		{
			return this.Gclass2709_0;
		}
	}

	// Token: 0x17001CD8 RID: 7384
	// (get) Token: 0x0600B5C2 RID: 46530 RVA: 0x001EFCCE File Offset: 0x001EDECE
	public IGridSettingsModelDebug GridSettingsModelDebug
	{
		get
		{
			return this.Gclass2706_0;
		}
	}

	// Token: 0x17001CD9 RID: 7385
	// (get) Token: 0x0600B5C3 RID: 46531 RVA: 0x001EFCD6 File Offset: 0x001EDED6
	public IVaultingRestrictionsModelDebug VaultingRestrictionsModelDebug
	{
		get
		{
			return this.Gclass2707_0;
		}
	}

	// Token: 0x17001CDA RID: 7386
	// (get) Token: 0x0600B5C4 RID: 46532 RVA: 0x001EFCDE File Offset: 0x001EDEDE
	public IVaultingStateModelDebug VaultingStateModelDebug
	{
		get
		{
			return this.Gclass2714_0;
		}
	}

	// Token: 0x17001CDB RID: 7387
	// (get) Token: 0x0600B5C5 RID: 46533 RVA: 0x001EFCE6 File Offset: 0x001EDEE6
	public IGridRootMoverModelDebug GridRootModelDebug
	{
		get
		{
			return this.Gclass2710_0;
		}
	}

	// Token: 0x17001CDC RID: 7388
	// (get) Token: 0x0600B5C6 RID: 46534 RVA: 0x001EFCEE File Offset: 0x001EDEEE
	public IObstacleCalculatorModelDebug ObstacleCalculatorModelDebug
	{
		get
		{
			return this.Gclass2711_0;
		}
	}

	// Token: 0x17001CDD RID: 7389
	// (get) Token: 0x0600B5C7 RID: 46535 RVA: 0x001EFCF6 File Offset: 0x001EDEF6
	public IAutomaticVaultingModelDebug AutomaticVaultingModelDebug
	{
		get
		{
			return this.Gclass2705_0;
		}
	}

	// Token: 0x17001CDE RID: 7390
	// (get) Token: 0x0600B5C8 RID: 46536 RVA: 0x001EFCFE File Offset: 0x001EDEFE
	public ISurfaceApproximatorModelDebug SurfaceApproximatorModelDebug
	{
		get
		{
			return this.Gclass2708_0;
		}
	}

	// Token: 0x17001CDF RID: 7391
	// (get) Token: 0x0600B5C9 RID: 46537 RVA: 0x001EFD06 File Offset: 0x001EDF06
	public IWeightCalculatorModelDebug WeightCalculatorModelDebug
	{
		get
		{
			return this.Gclass2715_0;
		}
	}

	// Token: 0x0600B5CA RID: 46538 RVA: 0x001EFD0E File Offset: 0x001EDF0E
	[CompilerGenerated]
	public bool method_0()
	{
		return this.Ginterface283_0.IsSprintEnabled;
	}

	// Token: 0x0400915D RID: 37213
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x0400915E RID: 37214
	[NonSerialized]
	public IVaultingSettings IvaultingSettings_0;

	// Token: 0x0400915F RID: 37215
	[NonSerialized]
	public GInterface283 Ginterface283_0;

	// Token: 0x04009160 RID: 37216
	[NonSerialized]
	public GClass2709 Gclass2709_0;

	// Token: 0x04009161 RID: 37217
	[NonSerialized]
	public GClass2706 Gclass2706_0;

	// Token: 0x04009162 RID: 37218
	[NonSerialized]
	public GClass2707 Gclass2707_0;

	// Token: 0x04009163 RID: 37219
	[NonSerialized]
	public GClass2714 Gclass2714_0;

	// Token: 0x04009164 RID: 37220
	[NonSerialized]
	public GClass2710 Gclass2710_0;

	// Token: 0x04009165 RID: 37221
	[NonSerialized]
	public GClass2711 Gclass2711_0;

	// Token: 0x04009166 RID: 37222
	[NonSerialized]
	public GClass2705 Gclass2705_0;

	// Token: 0x04009167 RID: 37223
	[NonSerialized]
	public GClass2708 Gclass2708_0;

	// Token: 0x04009168 RID: 37224
	[NonSerialized]
	public GClass2715 Gclass2715_0;

	// Token: 0x04009169 RID: 37225
	[NonSerialized]
	public GClass2712 Gclass2712_0;

	// Token: 0x0400916A RID: 37226
	[NonSerialized]
	public GClass2713 Gclass2713_0;
}
