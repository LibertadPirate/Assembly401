using System;
using EFT.Vaulting.Debug.View;
using EFT.Vaulting.Models;

// Token: 0x02001630 RID: 5680
public class GClass2702
{
	// Token: 0x0600B423 RID: 46115 RVA: 0x001EF356 File Offset: 0x001ED556
	public GClass2702(ISurfaceApproximatorModelDebug model, EditorApproximationView view)
	{
		this.IsurfaceApproximatorModelDebug_0 = model;
		this.EditorApproximationView_0 = view;
		this.method_0();
	}

	// Token: 0x0600B424 RID: 46116 RVA: 0x0051E2F4 File Offset: 0x0051C4F4
	public ~GClass2702()
	{
		this.method_1();
	}

	// Token: 0x0600B425 RID: 46117 RVA: 0x001EF372 File Offset: 0x001ED572
	public void method_0()
	{
		this.EditorApproximationView_0.OnNeedUpdatePointsEvent += this.method_2;
	}

	// Token: 0x0600B426 RID: 46118 RVA: 0x001EF38B File Offset: 0x001ED58B
	public void method_1()
	{
		this.EditorApproximationView_0.OnNeedUpdatePointsEvent -= this.method_2;
	}

	// Token: 0x0600B427 RID: 46119 RVA: 0x001EF3A4 File Offset: 0x001ED5A4
	public void method_2()
	{
		this.EditorApproximationView_0.ShowApproximatedLine(this.IsurfaceApproximatorModelDebug_0.ResultPoints);
	}

	// Token: 0x040090D5 RID: 37077
	[NonSerialized]
	public ISurfaceApproximatorModelDebug IsurfaceApproximatorModelDebug_0;

	// Token: 0x040090D6 RID: 37078
	[NonSerialized]
	public EditorApproximationView EditorApproximationView_0;
}
