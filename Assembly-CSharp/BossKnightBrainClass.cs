using System;
using EFT;

// Token: 0x02000375 RID: 885
public class BossKnightBrainClass : GClass326
{
	// Token: 0x06001CEB RID: 7403 RVA: 0x002E8784 File Offset: 0x002E6984
	public BossKnightBrainClass(BotOwner owner) : base(owner)
	{
		base.method_6();
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass166 layer3 = new GClass166(owner, 75);
		base.method_0(11, layer3, true);
		GClass42 layer4 = new GClass42(owner, 72);
		base.method_0(14, layer4, true);
		GClass43 layer5 = new GClass43(owner, 70);
		base.method_0(8, layer5, true);
		this.Gclass80_0 = new GClass80(owner, 62);
		base.method_0(1, this.Gclass80_0, true);
		GClass39 layer6 = new GClass39(owner, 50);
		base.method_0(2, layer6, true);
		GClass139 layer7 = new GClass139(owner, 30);
		base.method_0(6, layer7, true);
		GClass79 layer8 = new GClass79(owner, 0, ECoverPatrolControls.distances, 30f, 100f, (ECoverPointSpecial)0);
		base.method_0(3, layer8, true);
	}

	// Token: 0x06001CEC RID: 7404 RVA: 0x0018A1C0 File Offset: 0x001883C0
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 55, 76, -1, -1);
	}

	// Token: 0x06001CED RID: 7405 RVA: 0x0018A1D0 File Offset: 0x001883D0
	public void ForceRecalcShootPos()
	{
		this.Gclass80_0.ForceRecalcShootPos();
	}

	// Token: 0x06001CEE RID: 7406 RVA: 0x0018A1DD File Offset: 0x001883DD
	public override string ShortName()
	{
		return "Knight";
	}

	// Token: 0x040013F3 RID: 5107
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040013F4 RID: 5108
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040013F5 RID: 5109
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040013F6 RID: 5110
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x040013F7 RID: 5111
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x040013F8 RID: 5112
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x040013F9 RID: 5113
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x040013FA RID: 5114
	[NonSerialized]
	public const int Int_7 = 8;

	// Token: 0x040013FB RID: 5115
	[NonSerialized]
	public const int Int_8 = 11;

	// Token: 0x040013FC RID: 5116
	[NonSerialized]
	public const int Int_9 = 12;

	// Token: 0x040013FD RID: 5117
	[NonSerialized]
	public const int Int_10 = 14;

	// Token: 0x040013FE RID: 5118
	[NonSerialized]
	public GClass80 Gclass80_0;
}
