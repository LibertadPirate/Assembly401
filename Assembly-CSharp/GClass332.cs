using System;
using EFT;

// Token: 0x02000388 RID: 904
public class GClass332 : BaseBrain
{
	// Token: 0x06001D4B RID: 7499 RVA: 0x002EA338 File Offset: 0x002E8538
	public GClass332(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(6, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass166 layer3 = new GClass166(owner, 75);
		base.method_0(11, layer3, true);
		GClass84 layer4 = new GClass84(owner, 70);
		base.method_0(5, layer4, true);
		GClass143 layer5 = new GClass143(owner, 60);
		base.method_0(1, layer5, true);
		GClass39 layer6 = new GClass39(owner, 50);
		base.method_0(7, layer6, true);
		GClass139 layer7 = new GClass139(owner, 30);
		base.method_0(4, layer7, true);
		Class99 layer8 = new Class99(owner, 9, false);
		base.method_0(3, layer8, true);
		GClass86 layer9 = new GClass86(owner, 2);
		base.method_0(8, layer9, true);
		GClass133 layer10 = new GClass133(owner, 0);
		base.method_0(2, layer10, true);
	}

	// Token: 0x06001D4C RID: 7500 RVA: 0x0018A58D File Offset: 0x0018878D
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 55, 76, -1, -1);
	}

	// Token: 0x06001D4D RID: 7501 RVA: 0x0018A59D File Offset: 0x0018879D
	public override string ShortName()
	{
		return "FollowerBully";
	}

	// Token: 0x04001496 RID: 5270
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001497 RID: 5271
	[NonSerialized]
	public const int Int_1 = 7;

	// Token: 0x04001498 RID: 5272
	[NonSerialized]
	public const int Int_2 = 2;

	// Token: 0x04001499 RID: 5273
	[NonSerialized]
	public const int Int_3 = 3;

	// Token: 0x0400149A RID: 5274
	[NonSerialized]
	public const int Int_4 = 4;

	// Token: 0x0400149B RID: 5275
	[NonSerialized]
	public const int Int_5 = 5;

	// Token: 0x0400149C RID: 5276
	[NonSerialized]
	public const int Int_6 = 6;

	// Token: 0x0400149D RID: 5277
	[NonSerialized]
	public const int Int_7 = 8;

	// Token: 0x0400149E RID: 5278
	[NonSerialized]
	public const int Int_8 = 11;

	// Token: 0x0400149F RID: 5279
	[NonSerialized]
	public const int Int_9 = 12;
}
