using System;
using EFT;

// Token: 0x0200039B RID: 923
public class GClass351 : BaseBrain
{
	// Token: 0x06001DAB RID: 7595 RVA: 0x002EBF84 File Offset: 0x002EA184
	public GClass351(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass94 layer2 = new GClass94(owner, 15);
		base.method_0(1, layer2, true);
		GClass93 layer3 = new GClass93(owner, 1);
		base.method_0(2, layer3, true);
	}

	// Token: 0x06001DAC RID: 7596 RVA: 0x0018A975 File Offset: 0x00188B75
	public override string ShortName()
	{
		return "RavangeZryachiy";
	}

	// Token: 0x06001DAD RID: 7597 RVA: 0x0018A97C File Offset: 0x00188B7C
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, -1, -1, -1, -1, -1);
	}

	// Token: 0x0400155C RID: 5468
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x0400155D RID: 5469
	[NonSerialized]
	public const int Int_1 = 6;

	// Token: 0x0400155E RID: 5470
	[NonSerialized]
	public const int Int_2 = 5;

	// Token: 0x0400155F RID: 5471
	[NonSerialized]
	public const int Int_3 = 12;

	// Token: 0x04001560 RID: 5472
	[NonSerialized]
	public const int Int_4 = 2;

	// Token: 0x04001561 RID: 5473
	[NonSerialized]
	public const int Int_5 = 3;
}
