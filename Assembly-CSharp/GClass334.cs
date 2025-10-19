using System;
using EFT;

// Token: 0x0200038E RID: 910
public class GClass334 : BaseBrain
{
	// Token: 0x06001D70 RID: 7536 RVA: 0x002EAC3C File Offset: 0x002E8E3C
	public GClass334(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass84 layer3 = new GClass84(owner, 70);
		base.method_0(6, layer3, true);
		GClass161 layer4 = new GClass161(owner, 65);
		base.method_0(7, layer4, true);
		GClass160 layer5 = new GClass160(owner, 60);
		base.method_0(1, layer5, true);
		GClass162 layer6 = new GClass162(owner, 50);
		base.method_0(2, layer6, true);
		GClass139 layer7 = new GClass139(owner, 30);
		base.method_0(8, layer7, true);
		GClass46 layer8 = new GClass46(owner, 9);
		base.method_0(4, layer8, true);
		GClass133 layer9 = new GClass133(owner, 0);
		base.method_0(3, layer9, true);
	}

	// Token: 0x06001D71 RID: 7537 RVA: 0x0018A79E File Offset: 0x0018899E
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 67, 45, 74, -1, -1);
	}

	// Token: 0x06001D72 RID: 7538 RVA: 0x0018A7AE File Offset: 0x001889AE
	public override string ShortName()
	{
		return "TagillaFollower";
	}

	// Token: 0x040014E0 RID: 5344
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040014E1 RID: 5345
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040014E2 RID: 5346
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040014E3 RID: 5347
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x040014E4 RID: 5348
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x040014E5 RID: 5349
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x040014E6 RID: 5350
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x040014E7 RID: 5351
	[NonSerialized]
	public const int Int_7 = 8;

	// Token: 0x040014E8 RID: 5352
	[NonSerialized]
	public const int Int_8 = 12;
}
