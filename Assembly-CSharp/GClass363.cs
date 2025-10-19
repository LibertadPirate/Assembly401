using System;
using EFT;
using UnityEngine;

// Token: 0x020003A1 RID: 929
public class GClass363 : GClass356
{
	// Token: 0x06001DCF RID: 7631 RVA: 0x002EC4D0 File Offset: 0x002EA6D0
	public GClass363(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass77 layer3 = new GClass77(owner, 60, 35, 20);
		base.method_0(1, layer3, true);
		Class99 layer4 = new Class99(owner, 47, false);
		base.method_0(3, layer4, true);
		this.Gclass135_0 = new GClass135(owner, 11, true, CoverLevel.Lay, false);
		base.method_0(2, this.Gclass135_0, true);
	}

	// Token: 0x06001DD0 RID: 7632 RVA: 0x0018AB60 File Offset: 0x00188D60
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, -1, -1, -1, -1, -1);
	}

	// Token: 0x06001DD1 RID: 7633 RVA: 0x0018AB6D File Offset: 0x00188D6D
	public override void SetCorePosition(Vector3 pos)
	{
		this.Gclass135_0.SetCorePosition(pos);
	}

	// Token: 0x06001DD2 RID: 7634 RVA: 0x0018AB7B File Offset: 0x00188D7B
	public override string ShortName()
	{
		return "PrizrakSt";
	}

	// Token: 0x06001DD3 RID: 7635 RVA: 0x0018AB82 File Offset: 0x00188D82
	public void SetBoss(GClass447 bossSectantPriestCrossSanitar)
	{
	}

	// Token: 0x0400158D RID: 5517
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x0400158E RID: 5518
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x0400158F RID: 5519
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001590 RID: 5520
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x04001591 RID: 5521
	[NonSerialized]
	public const int Int_4 = 8;

	// Token: 0x04001592 RID: 5522
	[NonSerialized]
	public const int Int_5 = 12;

	// Token: 0x04001593 RID: 5523
	[NonSerialized]
	public GClass106 Gclass106_0;

	// Token: 0x04001594 RID: 5524
	[NonSerialized]
	public GClass135 Gclass135_0;
}
