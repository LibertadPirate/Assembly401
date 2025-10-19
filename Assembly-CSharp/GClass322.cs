using System;
using EFT;

// Token: 0x0200037D RID: 893
public class GClass322 : BaseBrain
{
	// Token: 0x06001D0C RID: 7436 RVA: 0x002E8EA8 File Offset: 0x002E70A8
	public GClass322(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(6, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass166 layer3 = new GClass166(owner, 75);
		base.method_0(11, layer3, true);
		GClass87 layer4 = new GClass87(owner, 65, -1f, -1f);
		base.method_0(9, layer4, true);
		GClass88 layer5 = new GClass88(owner, 50);
		base.method_0(1, layer5, true);
		owner.PriorityAxeTarget.AllPursuit = true;
		Class105 layer6 = new Class105(owner, 45);
		base.method_0(13, layer6, true);
		GClass139 layer7 = new GClass139(owner, 30);
		base.method_0(5, layer7, true);
		Class103 layer8 = new Class103(owner, 4);
		base.method_0(8, layer8, true);
		GClass174 layer9 = new GClass174(owner, 3);
		base.method_0(7, layer9, true);
		GClass132 layer10 = new GClass132(owner, 2);
		base.method_0(10, layer10, true);
		GClass133 layer11 = new GClass133(owner, 1);
		base.method_0(2, layer11, true);
	}

	// Token: 0x06001D0D RID: 7437 RVA: 0x0018A31B File Offset: 0x0018851B
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, -1, -1, 76, -1, -1);
	}

	// Token: 0x06001D0E RID: 7438 RVA: 0x0018A329 File Offset: 0x00188529
	public override string ShortName()
	{
		return "CursAssault";
	}

	// Token: 0x0400143D RID: 5181
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x0400143E RID: 5182
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x0400143F RID: 5183
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001440 RID: 5184
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x04001441 RID: 5185
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x04001442 RID: 5186
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x04001443 RID: 5187
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x04001444 RID: 5188
	[NonSerialized]
	public const int Int_7 = 8;

	// Token: 0x04001445 RID: 5189
	[NonSerialized]
	public const int Int_8 = 9;

	// Token: 0x04001446 RID: 5190
	[NonSerialized]
	public const int Int_9 = 10;

	// Token: 0x04001447 RID: 5191
	[NonSerialized]
	public const int Int_10 = 11;

	// Token: 0x04001448 RID: 5192
	[NonSerialized]
	public const int Int_11 = 12;

	// Token: 0x04001449 RID: 5193
	[NonSerialized]
	public const int Int_12 = 13;
}
