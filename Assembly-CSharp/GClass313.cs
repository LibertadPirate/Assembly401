using System;
using EFT;

// Token: 0x02000371 RID: 881
public class GClass313 : BaseBrain
{
	// Token: 0x06001CDD RID: 7389 RVA: 0x002E8408 File Offset: 0x002E6608
	public GClass313(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(4, layer, true);
		GClass57 layer2 = new GClass57(owner, 30);
		base.method_0(1, layer2, true);
		GClass59 layer3 = new GClass59(owner, 20);
		base.method_0(3, layer3, true);
		GClass133 layer4 = new GClass133(owner, 1);
		base.method_0(2, layer4, true);
	}

	// Token: 0x06001CDE RID: 7390 RVA: 0x0018A153 File Offset: 0x00188353
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, -1, -1, 40, -1, -1);
	}

	// Token: 0x06001CDF RID: 7391 RVA: 0x0018A161 File Offset: 0x00188361
	public override string ShortName()
	{
		return "BoarSniper";
	}

	// Token: 0x040013D5 RID: 5077
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040013D6 RID: 5078
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040013D7 RID: 5079
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040013D8 RID: 5080
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x040013D9 RID: 5081
	[NonSerialized]
	public const int Int_4 = 5;
}
