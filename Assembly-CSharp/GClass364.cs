using System;
using EFT;

// Token: 0x020003A6 RID: 934
public class GClass364 : BaseBrain
{
	// Token: 0x06001DFD RID: 7677 RVA: 0x002ECE44 File Offset: 0x002EB044
	public GClass364(BotOwner owner) : base(owner)
	{
		this.Owner.BotsController.EventsController.BotsMinotaurLabirint.Init(owner, this.Owner.BotsController);
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass84 layer3 = new GClass84(owner, 70);
		base.method_0(7, layer3, true);
		GClass41 layer4 = new GClass41(owner, 50, 80f);
		base.method_0(2, layer4, true);
		GClass139 layer5 = new GClass139(owner, 40);
		base.method_0(6, layer5, true);
		GClass46 layer6 = new GClass46(owner, 9);
		base.method_0(4, layer6, true);
		GClass133 layer7 = new GClass133(owner, 0);
		base.method_0(3, layer7, true);
	}

	// Token: 0x06001DFE RID: 7678 RVA: 0x0018ADCF File Offset: 0x00188FCF
	public override GClass671 EventsPriority()
	{
		return new GClass671(77, -1, 45, 76, -1, -1);
	}

	// Token: 0x06001DFF RID: 7679 RVA: 0x0018ADDF File Offset: 0x00188FDF
	public override string ShortName()
	{
		return "HelperAgro";
	}

	// Token: 0x040015C6 RID: 5574
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040015C7 RID: 5575
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040015C8 RID: 5576
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040015C9 RID: 5577
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x040015CA RID: 5578
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x040015CB RID: 5579
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x040015CC RID: 5580
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x040015CD RID: 5581
	[NonSerialized]
	public const int Int_7 = 12;
}
