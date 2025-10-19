using System;
using EFT;

// Token: 0x02000392 RID: 914
public class GClass342 : BaseBrain
{
	// Token: 0x06001D7F RID: 7551 RVA: 0x002EB00C File Offset: 0x002E920C
	public GClass342(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass62 layer3 = new GClass62(owner, 60);
		base.method_0(1, layer3, true);
		GClass46 layer4 = new GClass46(owner, 9);
		base.method_0(3, layer4, true);
		GClass133 layer5 = new GClass133(owner, 0);
		base.method_0(2, layer5, true);
	}

	// Token: 0x06001D80 RID: 7552 RVA: 0x0018A844 File Offset: 0x00188A44
	public override GClass671 EventsPriority()
	{
		return new GClass671(77, -1, 55, 76, -1, 76);
	}

	// Token: 0x06001D81 RID: 7553 RVA: 0x0018A855 File Offset: 0x00188A55
	public override string ShortName()
	{
		return "Killa";
	}

	// Token: 0x040014FD RID: 5373
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040014FE RID: 5374
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040014FF RID: 5375
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001500 RID: 5376
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x04001501 RID: 5377
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x04001502 RID: 5378
	[NonSerialized]
	public const int Int_5 = 12;
}
