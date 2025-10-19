using System;
using EFT;

// Token: 0x0200037C RID: 892
public class GClass321 : BaseBrain
{
	// Token: 0x06001D09 RID: 7433 RVA: 0x002E8E08 File Offset: 0x002E7008
	public GClass321(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(4, layer, true);
		GClass166 layer2 = new GClass166(owner, 75);
		base.method_0(11, layer2, true);
		GClass169 layer3 = new GClass169(owner, 50);
		base.method_0(3, layer3, true);
		GClass170 layer4 = new GClass170(owner, 40);
		base.method_0(1, layer4, true);
		GClass173 layer5 = new GClass173(owner, 30);
		base.method_0(5, layer5, true);
		GClass139 layer6 = new GClass139(owner, 20);
		base.method_0(6, layer6, true);
		GClass172 layer7 = new GClass172(owner, 0);
		base.method_0(2, layer7, true);
	}

	// Token: 0x06001D0A RID: 7434 RVA: 0x0018A307 File Offset: 0x00188507
	public override string ShortName()
	{
		return "BossZryachiy";
	}

	// Token: 0x06001D0B RID: 7435 RVA: 0x0018A30E File Offset: 0x0018850E
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, -1, -1, -1, -1, -1);
	}

	// Token: 0x04001436 RID: 5174
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001437 RID: 5175
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001438 RID: 5176
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001439 RID: 5177
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x0400143A RID: 5178
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x0400143B RID: 5179
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x0400143C RID: 5180
	[NonSerialized]
	public const int Int_6 = 11;
}
