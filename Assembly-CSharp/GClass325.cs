using System;
using EFT;

// Token: 0x02000382 RID: 898
public class GClass325 : BaseBrain
{
	// Token: 0x06001D20 RID: 7456 RVA: 0x002E9428 File Offset: 0x002E7628
	public GClass325(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		Class100 layer2 = new Class100(owner, 72);
		base.method_0(14, layer2, true);
		GClass74 layer3 = new GClass74(owner, 10);
		base.method_0(3, layer3, true);
	}

	// Token: 0x06001D21 RID: 7457 RVA: 0x0018A3CE File Offset: 0x001885CE
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 55, 76, -1, -1);
	}

	// Token: 0x06001D22 RID: 7458 RVA: 0x0018A3DE File Offset: 0x001885DE
	public override string ShortName()
	{
		return "Obdolbs";
	}

	// Token: 0x04001455 RID: 5205
	[NonSerialized]
	public const int Int_0 = 3;

	// Token: 0x04001456 RID: 5206
	[NonSerialized]
	public const int Int_1 = 4;

	// Token: 0x04001457 RID: 5207
	[NonSerialized]
	public const int Int_2 = 5;

	// Token: 0x04001458 RID: 5208
	[NonSerialized]
	public const int Int_3 = 14;
}
