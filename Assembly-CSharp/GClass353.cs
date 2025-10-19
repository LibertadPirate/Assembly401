using System;
using EFT;

// Token: 0x0200039E RID: 926
public class GClass353 : BaseBrain
{
	// Token: 0x06001DB9 RID: 7609 RVA: 0x002EC0B8 File Offset: 0x002EA2B8
	public GClass353(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass88 layer3 = new GClass88(owner, 60);
		base.method_0(1, layer3, true);
		GClass46 layer4 = new GClass46(owner, 9);
		base.method_0(3, layer4, true);
		GClass135 layer5 = new GClass135(owner, 0, false, CoverLevel.Lay, false);
		base.method_0(2, layer5, true);
	}

	// Token: 0x06001DBA RID: 7610 RVA: 0x0018A9E6 File Offset: 0x00188BE6
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, -1, -1, -1, -1, -1);
	}

	// Token: 0x06001DBB RID: 7611 RVA: 0x0018A9F3 File Offset: 0x00188BF3
	public override string ShortName()
	{
		return "Oni";
	}

	// Token: 0x04001569 RID: 5481
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x0400156A RID: 5482
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x0400156B RID: 5483
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x0400156C RID: 5484
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x0400156D RID: 5485
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x0400156E RID: 5486
	[NonSerialized]
	public const int Int_5 = 12;
}
