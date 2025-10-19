using System;
using EFT;

// Token: 0x0200036F RID: 879
public class GClass311 : BaseBrain
{
	// Token: 0x06001CD7 RID: 7383 RVA: 0x002E824C File Offset: 0x002E644C
	public GClass311(BotOwner owner, bool withPursuit) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass87 layer3 = new GClass87(owner, 75, -1f, -1f);
		base.method_0(10, layer3, true);
		GClass166 layer4 = new GClass166(owner, 73);
		base.method_0(11, layer4, true);
		GClass84 layer5 = new GClass84(owner, 70);
		base.method_0(9, layer5, true);
		GClass45 layer6 = new GClass45(owner, 61);
		base.method_0(14, layer6, true);
		GClass142 layer7 = new GClass142(owner, 60);
		base.method_0(1, layer7, true);
		GClass39 layer8 = new GClass39(owner, 50);
		base.method_0(6, layer8, true);
		GClass139 layer9 = new GClass139(owner, 30);
		base.method_0(4, layer9, true);
		if (withPursuit)
		{
			Class105 layer10 = new Class105(owner, 25);
			base.method_0(13, layer10, true);
		}
		Class99 layer11 = new Class99(owner, 9, false);
		base.method_0(3, layer11, true);
		GClass132 layer12 = new GClass132(owner, 3);
		base.method_0(8, layer12, true);
		GClass86 layer13 = new GClass86(owner, 2);
		base.method_0(7, layer13, true);
		GClass133 layer14 = new GClass133(owner, 0);
		base.method_0(2, layer14, true);
	}

	// Token: 0x06001CD8 RID: 7384 RVA: 0x0018A122 File Offset: 0x00188322
	public override GClass671 EventsPriority()
	{
		return new GClass671(77, 75, 55, 76, 47, 76);
	}

	// Token: 0x06001CD9 RID: 7385 RVA: 0x0018A135 File Offset: 0x00188335
	public override string ShortName()
	{
		return "PMC";
	}

	// Token: 0x040013C2 RID: 5058
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040013C3 RID: 5059
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040013C4 RID: 5060
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040013C5 RID: 5061
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x040013C6 RID: 5062
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x040013C7 RID: 5063
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x040013C8 RID: 5064
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x040013C9 RID: 5065
	[NonSerialized]
	public const int Int_7 = 8;

	// Token: 0x040013CA RID: 5066
	[NonSerialized]
	public const int Int_8 = 9;

	// Token: 0x040013CB RID: 5067
	[NonSerialized]
	public const int Int_9 = 10;

	// Token: 0x040013CC RID: 5068
	[NonSerialized]
	public const int Int_10 = 11;

	// Token: 0x040013CD RID: 5069
	[NonSerialized]
	public const int Int_11 = 12;

	// Token: 0x040013CE RID: 5070
	[NonSerialized]
	public const int Int_12 = 13;

	// Token: 0x040013CF RID: 5071
	[NonSerialized]
	public const int Int_13 = 14;
}
