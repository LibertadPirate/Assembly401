using System;
using EFT;

// Token: 0x0200037A RID: 890
public class GClass319 : BaseBrain
{
	// Token: 0x06001D03 RID: 7427 RVA: 0x002E8D04 File Offset: 0x002E6F04
	public GClass319(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass84 layer3 = new GClass84(owner, 70);
		base.method_0(7, layer3, true);
		GClass160 layer4 = new GClass160(owner, 60);
		base.method_0(1, layer4, true);
		GClass162 layer5 = new GClass162(owner, 50);
		base.method_0(2, layer5, true);
		GClass139 layer6 = new GClass139(owner, 40);
		base.method_0(6, layer6, true);
		GClass46 layer7 = new GClass46(owner, 9);
		base.method_0(4, layer7, true);
		GClass133 layer8 = new GClass133(owner, 0);
		base.method_0(3, layer8, true);
	}

	// Token: 0x06001D04 RID: 7428 RVA: 0x0018A2DA File Offset: 0x001884DA
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, -1, 45, 76, -1, -1);
	}

	// Token: 0x06001D05 RID: 7429 RVA: 0x0018A2E9 File Offset: 0x001884E9
	public override string ShortName()
	{
		return "Tagilla";
	}

	// Token: 0x0400142B RID: 5163
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x0400142C RID: 5164
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x0400142D RID: 5165
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x0400142E RID: 5166
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x0400142F RID: 5167
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x04001430 RID: 5168
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x04001431 RID: 5169
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x04001432 RID: 5170
	[NonSerialized]
	public const int Int_7 = 12;
}
