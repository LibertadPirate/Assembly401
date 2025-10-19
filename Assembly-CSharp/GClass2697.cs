using System;
using EFT.Vaulting.Controllers;
using EFT.Vaulting.Debug.View;
using EFT.Vaulting.Models;

// Token: 0x0200162B RID: 5675
public class GClass2697
{
	// Token: 0x0600B3EB RID: 46059 RVA: 0x001EF0C2 File Offset: 0x001ED2C2
	public GClass2697(VaultingDebugToolView view, IVaultingModelDebug vaultingModel, VaultingController vaultingController)
	{
		this.VaultingDebugToolView_0 = view;
		this.IvaultingModelDebug_0 = vaultingModel;
		this.VaultingController_0 = vaultingController;
		this.method_0();
		this.method_1();
	}

	// Token: 0x0600B3EC RID: 46060 RVA: 0x0051DA0C File Offset: 0x0051BC0C
	public ~GClass2697()
	{
		this.method_2();
	}

	// Token: 0x0600B3ED RID: 46061 RVA: 0x001EF0EB File Offset: 0x001ED2EB
	public void method_0()
	{
		this.Gclass2696_0 = new GClass2696(this.VaultingDebugToolView_0.PageViewer, this.IvaultingModelDebug_0, this.VaultingController_0);
	}

	// Token: 0x0600B3EE RID: 46062 RVA: 0x001EF10F File Offset: 0x001ED30F
	public void method_1()
	{
	}

	// Token: 0x0600B3EF RID: 46063 RVA: 0x001EF111 File Offset: 0x001ED311
	public void method_2()
	{
	}

	// Token: 0x040090C0 RID: 37056
	[NonSerialized]
	public VaultingDebugToolView VaultingDebugToolView_0;

	// Token: 0x040090C1 RID: 37057
	[NonSerialized]
	public IVaultingModelDebug IvaultingModelDebug_0;

	// Token: 0x040090C2 RID: 37058
	[NonSerialized]
	public VaultingController VaultingController_0;

	// Token: 0x040090C3 RID: 37059
	[NonSerialized]
	public GClass2696 Gclass2696_0;
}
