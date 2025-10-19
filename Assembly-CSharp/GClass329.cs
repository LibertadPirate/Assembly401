using System;
using EFT;

// Token: 0x02000385 RID: 901
public class GClass329 : BaseBrain
{
	// Token: 0x06001D41 RID: 7489 RVA: 0x002EA0A4 File Offset: 0x002E82A4
	public GClass329(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass166 layer3 = new GClass166(owner, 75);
		base.method_0(11, layer3, true);
		GClass42 layer4 = new GClass42(owner, 72);
		base.method_0(13, layer4, true);
		GClass43 layer5 = new GClass43(owner, 70);
		base.method_0(8, layer5, true);
		GClass63 layer6 = new GClass63(owner, 60);
		base.method_0(2, layer6, true);
		GClass139 layer7 = new GClass139(owner, 30);
		base.method_0(4, layer7, true);
		GClass79 layer8 = new GClass79(owner, 0, ECoverPatrolControls.distances, 30f, 100f, (ECoverPointSpecial)0);
		base.method_0(3, layer8, true);
	}

	// Token: 0x06001D42 RID: 7490 RVA: 0x0018A53F File Offset: 0x0018873F
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 45, 76, -1, -1);
	}

	// Token: 0x06001D43 RID: 7491 RVA: 0x0018A54F File Offset: 0x0018874F
	public override string ShortName()
	{
		return "BigPipe";
	}

	// Token: 0x0400147B RID: 5243
	[NonSerialized]
	public const int Int_0 = 2;

	// Token: 0x0400147C RID: 5244
	[NonSerialized]
	public const int Int_1 = 3;

	// Token: 0x0400147D RID: 5245
	[NonSerialized]
	public const int Int_2 = 4;

	// Token: 0x0400147E RID: 5246
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x0400147F RID: 5247
	[NonSerialized]
	public const int Int_4 = 8;

	// Token: 0x04001480 RID: 5248
	[NonSerialized]
	public const int Int_5 = 11;

	// Token: 0x04001481 RID: 5249
	[NonSerialized]
	public const int Int_6 = 12;

	// Token: 0x04001482 RID: 5250
	[NonSerialized]
	public const int Int_7 = 13;
}
