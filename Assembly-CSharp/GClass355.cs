using System;
using EFT;

// Token: 0x020003A4 RID: 932
public class GClass355 : BaseBrain
{
	// Token: 0x06001DF6 RID: 7670 RVA: 0x002ECCAC File Offset: 0x002EAEAC
	public GClass355(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(6, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass87 layer3 = new GClass87(owner, 70, -1f, -1f);
		base.method_0(9, layer3, true);
		GClass84 layer4 = new GClass84(owner, 65);
		base.method_0(11, layer4, true);
		GClass45 layer5 = new GClass45(owner, 59);
		base.method_0(21, layer5, true);
		bool activeOnStart = this.Owner.Profile.Info.Settings.BotDifficulty == BotDifficulty.hard;
		GClass41 layer6 = new GClass41(owner, 58, 20f);
		base.method_0(18, layer6, activeOnStart);
		GClass39 layer7 = new GClass39(owner, 55);
		base.method_0(1, layer7, true);
		GClass139 layer8 = new GClass139(owner, 30);
		base.method_0(5, layer8, true);
		Class105 layer9 = new Class105(owner, 25);
		base.method_0(16, layer9, true);
		GClass46 layer10 = new GClass46(owner, 20);
		base.method_0(3, layer10, true);
		Class103 layer11 = new Class103(owner, 10);
		base.method_0(8, layer11, true);
		GClass174 layer12 = new GClass174(owner, 8);
		base.method_0(7, layer12, true);
		GClass132 layer13 = new GClass132(owner, 6);
		base.method_0(10, layer13, true);
		GClass117 layer14 = new GClass117(owner, 4);
		base.method_0(19, layer14, true);
		GClass133 layer15 = new GClass133(owner, 2);
		base.method_0(2, layer15, true);
		this.Owner.BotsGroup.OnMemberRemove += this.method_6;
	}

	// Token: 0x06001DF7 RID: 7671 RVA: 0x0018AD56 File Offset: 0x00188F56
	public void method_6(BotOwner obj)
	{
		this.Owner.BotsGroup.OnMemberRemove -= this.method_6;
		if (GClass856.IsTrue100(20f))
		{
			base.method_1(18);
		}
	}

	// Token: 0x06001DF8 RID: 7672 RVA: 0x0018AD88 File Offset: 0x00188F88
	public override void Dispose()
	{
		this.Owner.BotsGroup.OnMemberRemove -= this.method_6;
		base.Dispose();
	}

	// Token: 0x06001DF9 RID: 7673 RVA: 0x0018ADAC File Offset: 0x00188FAC
	public override GClass671 EventsPriority()
	{
		return new GClass671(77, 55, 50, 76, 52, 76);
	}

	// Token: 0x06001DFA RID: 7674 RVA: 0x0018ADBF File Offset: 0x00188FBF
	public override string ShortName()
	{
		return "Assault";
	}

	// Token: 0x040015B2 RID: 5554
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040015B3 RID: 5555
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040015B4 RID: 5556
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040015B5 RID: 5557
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x040015B6 RID: 5558
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x040015B7 RID: 5559
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x040015B8 RID: 5560
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x040015B9 RID: 5561
	[NonSerialized]
	public const int Int_7 = 8;

	// Token: 0x040015BA RID: 5562
	[NonSerialized]
	public const int Int_8 = 9;

	// Token: 0x040015BB RID: 5563
	[NonSerialized]
	public const int Int_9 = 10;

	// Token: 0x040015BC RID: 5564
	[NonSerialized]
	public const int Int_10 = 11;

	// Token: 0x040015BD RID: 5565
	[NonSerialized]
	public const int Int_11 = 12;

	// Token: 0x040015BE RID: 5566
	[NonSerialized]
	public const int Int_12 = 14;

	// Token: 0x040015BF RID: 5567
	[NonSerialized]
	public const int Int_13 = 15;

	// Token: 0x040015C0 RID: 5568
	[NonSerialized]
	public const int Int_14 = 16;

	// Token: 0x040015C1 RID: 5569
	[NonSerialized]
	public const int Int_15 = 17;

	// Token: 0x040015C2 RID: 5570
	[NonSerialized]
	public const int Int_16 = 18;

	// Token: 0x040015C3 RID: 5571
	[NonSerialized]
	public const int Int_17 = 19;

	// Token: 0x040015C4 RID: 5572
	[NonSerialized]
	public const float Float_0 = 20f;

	// Token: 0x040015C5 RID: 5573
	[NonSerialized]
	public const int Int_18 = 21;
}
