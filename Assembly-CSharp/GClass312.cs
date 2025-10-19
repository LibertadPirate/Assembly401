using System;
using EFT;

// Token: 0x02000370 RID: 880
public class GClass312 : BaseBrain
{
	// Token: 0x06001CDA RID: 7386 RVA: 0x002E8390 File Offset: 0x002E6590
	public GClass312(BotOwner owner) : base(owner)
	{
		GClass49 layer = new GClass49(owner, 100);
		base.method_0(3, layer, true);
		GClass166 layer2 = new GClass166(owner, 75);
		base.method_0(11, layer2, true);
		GClass118 layer3 = new GClass118(owner, 60);
		base.method_0(4, layer3, true);
		GClass56 layer4 = new GClass56(owner, 50);
		base.method_0(1, layer4, true);
		GClass54 layer5 = new GClass54(owner, 0);
		base.method_0(2, layer5, true);
	}

	// Token: 0x06001CDB RID: 7387 RVA: 0x0018A13C File Offset: 0x0018833C
	public override string ShortName()
	{
		return "BossBoar";
	}

	// Token: 0x06001CDC RID: 7388 RVA: 0x0018A143 File Offset: 0x00188343
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 45, 76, -1, -1);
	}

	// Token: 0x040013D0 RID: 5072
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040013D1 RID: 5073
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040013D2 RID: 5074
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040013D3 RID: 5075
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x040013D4 RID: 5076
	[NonSerialized]
	public const int Int_4 = 11;
}
