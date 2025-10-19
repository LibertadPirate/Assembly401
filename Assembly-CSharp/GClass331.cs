using System;
using EFT;

// Token: 0x02000387 RID: 903
public class GClass331 : BaseBrain
{
	// Token: 0x06001D48 RID: 7496 RVA: 0x002EA244 File Offset: 0x002E8444
	public GClass331(BotOwner owner, bool closePatrol) : base(owner)
	{
		GClass49 layer = new GClass49(owner, 120);
		base.method_0(3, layer, true);
		GClass83 layer2 = new GClass83(owner, 80);
		base.method_0(8, layer2, true);
		GClass118 layer3 = new GClass118(owner, 78);
		base.method_0(6, layer3, true);
		GClass166 layer4 = new GClass166(owner, 75);
		base.method_0(11, layer4, true);
		GClass84 layer5 = new GClass84(owner, 74);
		base.method_0(7, layer5, true);
		GClass82 layer6 = new GClass82(owner, 70);
		base.method_0(5, layer6, true);
		GClass58 layer7 = new GClass58(owner, 50);
		base.method_0(1, layer7, true);
		GClass51 layer8;
		if (closePatrol)
		{
			this.String_0 = "FlBoarCl";
			layer8 = new GClass52(owner, 20);
		}
		else
		{
			this.String_0 = "FlBoarSt";
			layer8 = new GClass53(owner, 20);
		}
		base.method_0(2, layer8, true);
		GClass135 layer9 = new GClass135(owner, 5, false, CoverLevel.Lay, false);
		base.method_0(9, layer9, true);
	}

	// Token: 0x06001D49 RID: 7497 RVA: 0x0018A575 File Offset: 0x00188775
	public override string ShortName()
	{
		return this.String_0;
	}

	// Token: 0x06001D4A RID: 7498 RVA: 0x0018A57D File Offset: 0x0018877D
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 45, 76, -1, -1);
	}

	// Token: 0x0400148C RID: 5260
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x0400148D RID: 5261
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x0400148E RID: 5262
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x0400148F RID: 5263
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x04001490 RID: 5264
	[NonSerialized]
	public const int Int_4 = 6;

	// Token: 0x04001491 RID: 5265
	[NonSerialized]
	public const int Int_5 = 7;

	// Token: 0x04001492 RID: 5266
	[NonSerialized]
	public const int Int_6 = 8;

	// Token: 0x04001493 RID: 5267
	[NonSerialized]
	public const int Int_7 = 9;

	// Token: 0x04001494 RID: 5268
	[NonSerialized]
	public const int Int_8 = 11;

	// Token: 0x04001495 RID: 5269
	[NonSerialized]
	public string String_0;
}
