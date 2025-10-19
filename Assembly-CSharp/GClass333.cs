using System;
using EFT;

// Token: 0x0200038D RID: 909
public class GClass333 : BaseBrain
{
	// Token: 0x170004DE RID: 1246
	// (get) Token: 0x06001D6A RID: 7530 RVA: 0x0018A753 File Offset: 0x00188953
	public int Id
	{
		get
		{
			return this.Owner.Id;
		}
	}

	// Token: 0x06001D6B RID: 7531 RVA: 0x002EAB34 File Offset: 0x002E8D34
	public GClass333(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass166 layer3 = new GClass166(owner, 75);
		base.method_0(13, layer3, true);
		GClass84 layer4 = new GClass84(owner, 70);
		base.method_0(11, layer4, true);
		this.Gclass148_0 = new GClass148(owner, 62);
		base.method_0(6, this.Gclass148_0, true);
		GClass39 layer5 = new GClass39(owner, 50);
		base.method_0(1, layer5, true);
		GClass139 layer6 = new GClass139(owner, 30);
		base.method_0(9, layer6, true);
		this.Gclass149_0 = new GClass149(owner, 22);
		base.method_0(7, this.Gclass149_0, true);
		GClass46 layer7 = new GClass46(owner, 9);
		base.method_0(3, layer7, true);
		GClass86 layer8 = new GClass86(owner, 2);
		base.method_0(10, layer8, true);
		GClass133 layer9 = new GClass133(owner, 0);
		base.method_0(2, layer9, true);
	}

	// Token: 0x06001D6C RID: 7532 RVA: 0x0018A760 File Offset: 0x00188960
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 55, 76, -1, -1);
	}

	// Token: 0x06001D6D RID: 7533 RVA: 0x0018A770 File Offset: 0x00188970
	public void ForceRecalcShootPos()
	{
		this.Gclass148_0.ForceRecalcShootPos();
	}

	// Token: 0x06001D6E RID: 7534 RVA: 0x0018A77D File Offset: 0x0018897D
	public void SetBossSanitar(GInterface7 bossSanitar)
	{
		this.Gclass148_0.SetBossData(bossSanitar);
		this.Gclass149_0.SetBossData(bossSanitar);
	}

	// Token: 0x06001D6F RID: 7535 RVA: 0x0018A797 File Offset: 0x00188997
	public override string ShortName()
	{
		return "FollowerSanitar";
	}

	// Token: 0x040014D3 RID: 5331
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040014D4 RID: 5332
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040014D5 RID: 5333
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040014D6 RID: 5334
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x040014D7 RID: 5335
	[NonSerialized]
	public const int Int_4 = 6;

	// Token: 0x040014D8 RID: 5336
	[NonSerialized]
	public const int Int_5 = 7;

	// Token: 0x040014D9 RID: 5337
	[NonSerialized]
	public const int Int_6 = 9;

	// Token: 0x040014DA RID: 5338
	[NonSerialized]
	public const int Int_7 = 10;

	// Token: 0x040014DB RID: 5339
	[NonSerialized]
	public const int Int_8 = 11;

	// Token: 0x040014DC RID: 5340
	[NonSerialized]
	public const int Int_9 = 12;

	// Token: 0x040014DD RID: 5341
	[NonSerialized]
	public const int Int_10 = 13;

	// Token: 0x040014DE RID: 5342
	[NonSerialized]
	public GClass148 Gclass148_0;

	// Token: 0x040014DF RID: 5343
	[NonSerialized]
	public GClass149 Gclass149_0;
}
