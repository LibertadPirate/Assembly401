using System;
using EFT;

// Token: 0x02000372 RID: 882
public class GClass314 : BaseBrain
{
	// Token: 0x06001CE0 RID: 7392 RVA: 0x002E8468 File Offset: 0x002E6668
	public GClass314(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass166 layer3 = new GClass166(owner, 75);
		base.method_0(11, layer3, true);
		GClass60 layer4 = new GClass60(owner, 60);
		base.method_0(6, layer4, true);
		GClass39 layer5 = new GClass39(owner, 50);
		base.method_0(1, layer5, true);
		Class99 layer6 = new Class99(owner, 9, false);
		base.method_0(3, layer6, true);
		GClass133 layer7 = new GClass133(owner, 0);
		base.method_0(2, layer7, true);
	}

	// Token: 0x06001CE1 RID: 7393 RVA: 0x0018A168 File Offset: 0x00188368
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 45, 76, -1, -1);
	}

	// Token: 0x06001CE2 RID: 7394 RVA: 0x0018A178 File Offset: 0x00188378
	public override string ShortName()
	{
		return "BossBully";
	}

	// Token: 0x040013DA RID: 5082
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040013DB RID: 5083
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040013DC RID: 5084
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040013DD RID: 5085
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x040013DE RID: 5086
	[NonSerialized]
	public const int Int_4 = 6;

	// Token: 0x040013DF RID: 5087
	[NonSerialized]
	public const int Int_5 = 11;

	// Token: 0x040013E0 RID: 5088
	[NonSerialized]
	public const int Int_6 = 12;
}
