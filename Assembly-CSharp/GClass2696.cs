using System;
using EFT.Vaulting.Controllers;
using EFT.Vaulting.Debug.View;
using EFT.Vaulting.Models;

// Token: 0x0200162A RID: 5674
public class GClass2696
{
	// Token: 0x0600B3E6 RID: 46054 RVA: 0x001EF08E File Offset: 0x001ED28E
	public GClass2696(PageViewer pageView, IVaultingModelDebug model, VaultingController controller)
	{
		this.PageViewer_0 = pageView;
		this.IvaultingModelDebug_0 = model;
		this.VaultingController_0 = controller;
		this.method_0();
		this.method_1();
		this.Gclass2699_0.SetAsCurrent();
	}

	// Token: 0x0600B3E7 RID: 46055 RVA: 0x0051D63C File Offset: 0x0051B83C
	public ~GClass2696()
	{
		this.method_2();
	}

	// Token: 0x0600B3E8 RID: 46056 RVA: 0x0051D668 File Offset: 0x0051B868
	public void method_0()
	{
		this.Gclass2699_0 = new GClass2699(this.PageViewer_0.StartPageView);
		this.Gclass2695_0 = new GClass2695(this.PageViewer_0.GridOptionsPageView, this.IvaultingModelDebug_0.GridSettingsModelDebug, this.VaultingController_0.GridPointsController);
		this.Gclass2700_0 = new GClass2700(this.IvaultingModelDebug_0.VaultingRestrictionsModelDebug, this.PageViewer_0.HeightRestrictionsPageView);
		this.Gclass2698_0 = new GClass2698(this.PageViewer_0.MainInfoPageView, this.IvaultingModelDebug_0);
		this.Gclass2694_0 = new GClass2694(this.IvaultingModelDebug_0.ObstacleCalculatorModelDebug, this.PageViewer_0.DiscreteSurfacePageView);
		this.Gclass2693_0 = new GClass2693(this.IvaultingModelDebug_0.AutomaticVaultingModelDebug, this.PageViewer_0.AutomaticVaultingPageView);
		this.Gclass2692_0 = new GClass2692(this.PageViewer_0.ApproximationVaultingPageView, this.IvaultingModelDebug_0.SurfaceApproximatorModelDebug);
	}

	// Token: 0x0600B3E9 RID: 46057 RVA: 0x0051D758 File Offset: 0x0051B958
	public void method_1()
	{
		this.Gclass2699_0.OnClickGridOptionsButton += this.Gclass2695_0.SetAsCurrent;
		this.Gclass2699_0.OnClickVaultingOptionsButton += this.Gclass2700_0.SetAsCurrent;
		this.Gclass2699_0.OnClickMainInfoButton += this.Gclass2698_0.SetAsCurrent;
		this.Gclass2699_0.OnClickDiscreteSurfaceButton += this.Gclass2694_0.SetAsCurrent;
		this.Gclass2699_0.OnClickAutoVaultingButton += this.Gclass2693_0.SetAsCurrent;
		this.Gclass2699_0.OnClickApproximationVaultingButton += this.Gclass2692_0.SetAsCurrent;
		this.Gclass2695_0.OnClickBackButton += this.Gclass2699_0.SetAsCurrent;
		this.Gclass2700_0.OnClickBackButton += this.Gclass2699_0.SetAsCurrent;
		this.Gclass2698_0.OnClickBackButton += this.Gclass2699_0.SetAsCurrent;
		this.Gclass2694_0.OnClickBackButton += this.Gclass2699_0.SetAsCurrent;
		this.Gclass2693_0.OnClickBackButton += this.Gclass2699_0.SetAsCurrent;
		this.Gclass2692_0.OnClickBackButtonEvent += this.Gclass2699_0.SetAsCurrent;
	}

	// Token: 0x0600B3EA RID: 46058 RVA: 0x0051D8C0 File Offset: 0x0051BAC0
	public void method_2()
	{
		this.Gclass2699_0.OnClickGridOptionsButton -= this.Gclass2695_0.SetAsCurrent;
		this.Gclass2699_0.OnClickVaultingOptionsButton -= this.Gclass2700_0.SetAsCurrent;
		this.Gclass2699_0.OnClickMainInfoButton -= this.Gclass2698_0.SetAsCurrent;
		this.Gclass2699_0.OnClickAutoVaultingButton -= this.Gclass2693_0.SetAsCurrent;
		this.Gclass2699_0.OnClickApproximationVaultingButton += this.Gclass2692_0.SetAsCurrent;
		this.Gclass2695_0.OnClickBackButton -= this.Gclass2699_0.SetAsCurrent;
		this.Gclass2700_0.OnClickBackButton -= this.Gclass2699_0.SetAsCurrent;
		this.Gclass2698_0.OnClickBackButton -= this.Gclass2699_0.SetAsCurrent;
		this.Gclass2694_0.OnClickBackButton -= this.Gclass2699_0.SetAsCurrent;
		this.Gclass2693_0.OnClickBackButton -= this.Gclass2699_0.SetAsCurrent;
		this.Gclass2692_0.OnClickBackButtonEvent -= this.Gclass2699_0.SetAsCurrent;
	}

	// Token: 0x040090B6 RID: 37046
	[NonSerialized]
	public PageViewer PageViewer_0;

	// Token: 0x040090B7 RID: 37047
	[NonSerialized]
	public IVaultingModelDebug IvaultingModelDebug_0;

	// Token: 0x040090B8 RID: 37048
	[NonSerialized]
	public VaultingController VaultingController_0;

	// Token: 0x040090B9 RID: 37049
	[NonSerialized]
	public GClass2699 Gclass2699_0;

	// Token: 0x040090BA RID: 37050
	[NonSerialized]
	public GClass2695 Gclass2695_0;

	// Token: 0x040090BB RID: 37051
	[NonSerialized]
	public GClass2700 Gclass2700_0;

	// Token: 0x040090BC RID: 37052
	[NonSerialized]
	public GClass2698 Gclass2698_0;

	// Token: 0x040090BD RID: 37053
	[NonSerialized]
	public GClass2694 Gclass2694_0;

	// Token: 0x040090BE RID: 37054
	[NonSerialized]
	public GClass2693 Gclass2693_0;

	// Token: 0x040090BF RID: 37055
	[NonSerialized]
	public GClass2692 Gclass2692_0;
}
