using System;
using EFT;

// Token: 0x02000396 RID: 918
public class GClass346 : BaseBrain
{
	// Token: 0x06001D95 RID: 7573 RVA: 0x002EB61C File Offset: 0x002E981C
	public GClass346(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(4, layer, true);
		GClass40 layer2 = new GClass40(owner, 30);
		base.method_0(1, layer2, true);
		GClass119 layer3 = new GClass119(owner, 20);
		base.method_0(3, layer3, true);
		GClass174 layer4 = new GClass174(owner, 3);
		base.method_0(5, layer4, true);
		GClass133 layer5 = new GClass133(owner, 1);
		base.method_0(2, layer5, true);
	}

	// Token: 0x06001D96 RID: 7574 RVA: 0x0018A8E7 File Offset: 0x00188AE7
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, -1, -1, 40, 26, -1);
	}

	// Token: 0x06001D97 RID: 7575 RVA: 0x0018A8F6 File Offset: 0x00188AF6
	public override string ShortName()
	{
		return "Marksman";
	}

	// Token: 0x0400152B RID: 5419
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x0400152C RID: 5420
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x0400152D RID: 5421
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x0400152E RID: 5422
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x0400152F RID: 5423
	[NonSerialized]
	public const int Int_4 = 5;
}
