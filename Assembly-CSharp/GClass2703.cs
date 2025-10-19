using System;
using EFT.Vaulting.Debug.View;
using EFT.Vaulting.Models;

// Token: 0x02001631 RID: 5681
public class GClass2703
{
	// Token: 0x0600B428 RID: 46120 RVA: 0x001EF3BC File Offset: 0x001ED5BC
	public GClass2703(EditorView editorView, IVaultingModelDebug model)
	{
		this.EditorView_0 = editorView;
		this.IvaultingModelDebug_0 = model;
		this.method_0();
	}

	// Token: 0x0600B429 RID: 46121 RVA: 0x0051E320 File Offset: 0x0051C520
	public void method_0()
	{
		this.Gclass2701_0 = new GClass2701(this.EditorView_0.EditorGridView, this.IvaultingModelDebug_0.GridPointsModelDebug, this.IvaultingModelDebug_0.WeightCalculatorModelDebug);
		this.Gclass2702_0 = new GClass2702(this.IvaultingModelDebug_0.SurfaceApproximatorModelDebug, this.EditorView_0.EditorApproximationView);
	}

	// Token: 0x040090D7 RID: 37079
	[NonSerialized]
	public EditorView EditorView_0;

	// Token: 0x040090D8 RID: 37080
	[NonSerialized]
	public IVaultingModelDebug IvaultingModelDebug_0;

	// Token: 0x040090D9 RID: 37081
	[NonSerialized]
	public GClass2701 Gclass2701_0;

	// Token: 0x040090DA RID: 37082
	[NonSerialized]
	public GClass2702 Gclass2702_0;
}
