using System;
using EFT;

// Token: 0x02000373 RID: 883
public class GClass338 : GClass337
{
	// Token: 0x06001CE3 RID: 7395 RVA: 0x002E850C File Offset: 0x002E670C
	public GClass338(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 90);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 88);
		base.method_0(12, layer2, true);
		GClass66 layer3 = new GClass66(owner, 65);
		base.method_0(1, layer3, true);
		GClass39 layer4 = new GClass39(owner, 50);
		base.method_0(7, layer4, true);
		GClass144 layer5 = new GClass144(owner, 60);
		base.method_0(8, layer5, true);
		GClass133 layer6 = new GClass133(owner, 0);
		base.method_0(2, layer6, true);
		Class99 layer7 = new Class99(owner, 9, false);
		base.method_0(3, layer7, true);
	}

	// Token: 0x06001CE4 RID: 7396 RVA: 0x0018A17F File Offset: 0x0018837F
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 45, 76, -1, -1);
	}

	// Token: 0x06001CE5 RID: 7397 RVA: 0x0018A18F File Offset: 0x0018838F
	public override string ShortName()
	{
		return "BossGluhar";
	}

	// Token: 0x040013E1 RID: 5089
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040013E2 RID: 5090
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040013E3 RID: 5091
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040013E4 RID: 5092
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x040013E5 RID: 5093
	[NonSerialized]
	public const int Int_4 = 7;

	// Token: 0x040013E6 RID: 5094
	[NonSerialized]
	public const int Int_5 = 8;

	// Token: 0x040013E7 RID: 5095
	[NonSerialized]
	public const int Int_6 = 12;

	// Token: 0x040013E8 RID: 5096
	[NonSerialized]
	public const int Int_7 = 13;
}
