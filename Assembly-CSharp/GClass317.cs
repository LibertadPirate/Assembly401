using System;
using EFT;

// Token: 0x02000378 RID: 888
public class GClass317 : BaseBrain
{
	// Token: 0x06001CFA RID: 7418 RVA: 0x0018A259 File Offset: 0x00188459
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 55, 76, -1, -1);
	}

	// Token: 0x06001CFB RID: 7419 RVA: 0x002E8B4C File Offset: 0x002E6D4C
	public GClass317(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass166 layer3 = new GClass166(owner, 75);
		base.method_0(11, layer3, true);
		this.Gclass147_0 = new GClass147(owner, 62);
		base.method_0(6, this.Gclass147_0, true);
		GClass39 layer4 = new GClass39(owner, 50);
		base.method_0(1, layer4, true);
		this.Gclass149_0 = new GClass149(owner, 22);
		base.method_0(7, this.Gclass149_0, true);
		GClass46 layer5 = new GClass46(owner, 9);
		base.method_0(3, layer5, true);
		GClass132 layer6 = new GClass132(owner, 2);
		base.method_0(8, layer6, true);
		GClass133 layer7 = new GClass133(owner, 0);
		base.method_0(2, layer7, true);
	}

	// Token: 0x06001CFC RID: 7420 RVA: 0x0018A269 File Offset: 0x00188469
	public void ForceRecalcShootPos()
	{
		this.Gclass147_0.ForceRecalcShootPos();
	}

	// Token: 0x06001CFD RID: 7421 RVA: 0x0018A276 File Offset: 0x00188476
	public override string ShortName()
	{
		return "BossSanitar";
	}

	// Token: 0x04001417 RID: 5143
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001418 RID: 5144
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001419 RID: 5145
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x0400141A RID: 5146
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x0400141B RID: 5147
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x0400141C RID: 5148
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x0400141D RID: 5149
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x0400141E RID: 5150
	[NonSerialized]
	public const int Int_7 = 8;

	// Token: 0x0400141F RID: 5151
	[NonSerialized]
	public const int Int_8 = 11;

	// Token: 0x04001420 RID: 5152
	[NonSerialized]
	public const int Int_9 = 12;

	// Token: 0x04001421 RID: 5153
	[NonSerialized]
	public GClass147 Gclass147_0;

	// Token: 0x04001422 RID: 5154
	[NonSerialized]
	public GClass149 Gclass149_0;
}
