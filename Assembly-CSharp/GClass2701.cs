using System;
using EFT.Vaulting.Debug.View;
using EFT.Vaulting.Models;

// Token: 0x0200162F RID: 5679
public class GClass2701
{
	// Token: 0x0600B41E RID: 46110 RVA: 0x001EF301 File Offset: 0x001ED501
	public GClass2701(EditorGridView editorGridView, IGridPointsModelDebug gridPointsModel, IWeightCalculatorModelDebug weightCalculatorModel)
	{
		this.IgridPointsModelDebug_0 = gridPointsModel;
		this.EditorGridView_0 = editorGridView;
		this.IweightCalculatorModelDebug_0 = weightCalculatorModel;
		this.method_0();
	}

	// Token: 0x0600B41F RID: 46111 RVA: 0x0051E238 File Offset: 0x0051C438
	public ~GClass2701()
	{
		this.method_1();
	}

	// Token: 0x0600B420 RID: 46112 RVA: 0x001EF324 File Offset: 0x001ED524
	public void method_0()
	{
		this.EditorGridView_0.OnUpdateDrawGrid += this.method_2;
	}

	// Token: 0x0600B421 RID: 46113 RVA: 0x001EF33D File Offset: 0x001ED53D
	public void method_1()
	{
		this.EditorGridView_0.OnUpdateDrawGrid -= this.method_2;
	}

	// Token: 0x0600B422 RID: 46114 RVA: 0x0051E264 File Offset: 0x0051C464
	public void method_2()
	{
		GStruct316 dataModel = new GStruct316
		{
			RootGridPosition = this.IgridPointsModelDebug_0.GridRootPosition,
			FrontFromPositions = this.IgridPointsModelDebug_0.FrontFromPositions,
			TopFromPositions = this.IgridPointsModelDebug_0.TopFromPositions,
			HitPointsXY = this.IgridPointsModelDebug_0.ForwardWorldHitPoints,
			HitPointsYZ = this.IgridPointsModelDebug_0.VerticalWorldHitPoints,
			MaxWeightPoint = this.IweightCalculatorModelDebug_0.MaxWeightPoint
		};
		this.EditorGridView_0.UpdateDataModel(dataModel);
	}

	// Token: 0x040090D2 RID: 37074
	[NonSerialized]
	public IGridPointsModelDebug IgridPointsModelDebug_0;

	// Token: 0x040090D3 RID: 37075
	[NonSerialized]
	public IWeightCalculatorModelDebug IweightCalculatorModelDebug_0;

	// Token: 0x040090D4 RID: 37076
	[NonSerialized]
	public EditorGridView EditorGridView_0;
}
