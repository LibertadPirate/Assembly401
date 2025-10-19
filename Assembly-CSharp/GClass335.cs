using System;
using EFT;

// Token: 0x0200038F RID: 911
public class GClass335 : BaseBrain
{
	// Token: 0x06001D73 RID: 7539 RVA: 0x002EAD08 File Offset: 0x002E8F08
	public GClass335(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(4, layer, true);
		GClass166 layer2 = new GClass166(owner, 75);
		base.method_0(11, layer2, true);
		GClass169 layer3 = new GClass169(owner, 50);
		base.method_0(3, layer3, true);
		GClass171 layer4 = new GClass171(owner, 40);
		base.method_0(1, layer4, true);
		GClass173 layer5 = new GClass173(owner, 30);
		base.method_0(5, layer5, true);
		GClass139 layer6 = new GClass139(owner, 20);
		base.method_0(6, layer6, true);
		GClass172 layer7 = new GClass172(owner, 0);
		base.method_0(2, layer7, true);
	}

	// Token: 0x06001D74 RID: 7540 RVA: 0x0018A7B5 File Offset: 0x001889B5
	public override string ShortName()
	{
		return "Fl_Zraychiy";
	}

	// Token: 0x06001D75 RID: 7541 RVA: 0x0018A7BC File Offset: 0x001889BC
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, -1, -1, -1, -1, -1);
	}

	// Token: 0x040014E9 RID: 5353
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040014EA RID: 5354
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040014EB RID: 5355
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040014EC RID: 5356
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x040014ED RID: 5357
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x040014EE RID: 5358
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x040014EF RID: 5359
	[NonSerialized]
	public const int Int_6 = 11;
}
