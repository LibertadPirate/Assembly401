using System;
using EFT;

// Token: 0x02000386 RID: 902
public class GClass330 : BaseBrain
{
	// Token: 0x06001D44 RID: 7492 RVA: 0x002EA168 File Offset: 0x002E8368
	public GClass330(BotOwner owner) : base(owner)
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
		base.method_0(7, layer5, true);
		GClass78 layer6 = new GClass78(owner, 55);
		base.method_0(8, layer6, true);
		GClass77 layer7 = new GClass77(owner, 50, -1, -1);
		base.method_0(2, layer7, true);
		GClass139 layer8 = new GClass139(owner, 30);
		base.method_0(6, layer8, true);
		GClass79 layer9 = new GClass79(owner, 0, ECoverPatrolControls.byY, 30f, 100f, ECoverPointSpecial.noSnipePatrol);
		base.method_0(3, layer9, true);
	}

	// Token: 0x06001D45 RID: 7493 RVA: 0x0018A556 File Offset: 0x00188756
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 45, 76, -1, -1);
	}

	// Token: 0x06001D46 RID: 7494 RVA: 0x0018A566 File Offset: 0x00188766
	public override void ManualUpdate()
	{
		base.ManualUpdate();
	}

	// Token: 0x06001D47 RID: 7495 RVA: 0x0018A56E File Offset: 0x0018876E
	public override string ShortName()
	{
		return "BirdEye";
	}

	// Token: 0x04001483 RID: 5251
	[NonSerialized]
	public const int Int_0 = 2;

	// Token: 0x04001484 RID: 5252
	[NonSerialized]
	public const int Int_1 = 7;

	// Token: 0x04001485 RID: 5253
	[NonSerialized]
	public const int Int_2 = 5;

	// Token: 0x04001486 RID: 5254
	[NonSerialized]
	public const int Int_3 = 12;

	// Token: 0x04001487 RID: 5255
	[NonSerialized]
	public const int Int_4 = 3;

	// Token: 0x04001488 RID: 5256
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x04001489 RID: 5257
	[NonSerialized]
	public const int Int_6 = 8;

	// Token: 0x0400148A RID: 5258
	[NonSerialized]
	public const int Int_7 = 11;

	// Token: 0x0400148B RID: 5259
	[NonSerialized]
	public const int Int_8 = 13;
}
