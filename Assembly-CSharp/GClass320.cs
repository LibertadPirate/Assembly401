using System;
using EFT;

// Token: 0x0200037B RID: 891
public class GClass320 : BaseBrain
{
	// Token: 0x06001D06 RID: 7430 RVA: 0x002E8DB8 File Offset: 0x002E6FB8
	public GClass320(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 180);
		base.method_0(2, layer, true);
		GClass164 layer2 = new GClass164(owner, 100);
		base.method_0(1, layer2, true);
		GClass165 layer3 = new GClass165(owner, 80);
		base.method_0(3, layer3, true);
	}

	// Token: 0x06001D07 RID: 7431 RVA: 0x0018A2F0 File Offset: 0x001884F0
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 45, 76, -1, -1);
	}

	// Token: 0x06001D08 RID: 7432 RVA: 0x0018A300 File Offset: 0x00188500
	public override string ShortName()
	{
		return "BossTest";
	}

	// Token: 0x04001433 RID: 5171
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001434 RID: 5172
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001435 RID: 5173
	[NonSerialized]
	public const int Int_2 = 3;
}
