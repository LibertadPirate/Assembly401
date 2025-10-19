using System;
using EFT;

// Token: 0x0200038A RID: 906
public class GClass340 : GClass337
{
	// Token: 0x06001D54 RID: 7508 RVA: 0x002EA5B0 File Offset: 0x002E87B0
	public GClass340(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass166 layer3 = new GClass166(owner, 75);
		base.method_0(11, layer3, true);
		GClass84 layer4 = new GClass84(owner, 70);
		base.method_0(10, layer4, true);
		GClass144 layer5 = new GClass144(owner, 60);
		base.method_0(1, layer5, true);
		GClass39 layer6 = new GClass39(owner, 50);
		base.method_0(7, layer6, true);
		GClass91 layer7 = new GClass91(owner, 46);
		base.method_0(3, layer7, true);
		GClass139 layer8 = new GClass139(owner, 30);
		base.method_0(9, layer8, true);
		GClass46 layer9 = new GClass46(owner, 9);
		base.method_0(43, layer9, true);
		GClass86 layer10 = new GClass86(owner, 2);
		base.method_0(22, layer10, true);
		GClass133 layer11 = new GClass133(owner, 0);
		base.method_0(2, layer11, true);
		this.method_6();
	}

	// Token: 0x06001D55 RID: 7509 RVA: 0x0018A60D File Offset: 0x0018880D
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 55, 76, -1, -1);
	}

	// Token: 0x06001D56 RID: 7510 RVA: 0x0018A61D File Offset: 0x0018881D
	public override string ShortName()
	{
		return "FollowerGluharProtect";
	}

	// Token: 0x06001D57 RID: 7511 RVA: 0x0018A624 File Offset: 0x00188824
	public override void SetBoss(GClass435 gluhar)
	{
		base.SetBoss(gluhar);
	}

	// Token: 0x06001D58 RID: 7512 RVA: 0x002EA6B0 File Offset: 0x002E88B0
	public void method_6()
	{
		if (this.Gclass435_0 == null)
		{
			if (this.Owner.BotFollower.BossToFollow != null)
			{
				this.SubFindBoss(this.Owner.BotFollower.BossToFollow);
				return;
			}
			this.Owner.BotFollower.OnBossFinded += this.method_7;
		}
	}

	// Token: 0x06001D59 RID: 7513 RVA: 0x0018A62D File Offset: 0x0018882D
	public void method_7(IBossToFollow bossToFollow)
	{
		this.SubFindBoss(bossToFollow);
		this.Owner.BotFollower.OnBossFinded -= this.method_7;
	}

	// Token: 0x040014AF RID: 5295
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040014B0 RID: 5296
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040014B1 RID: 5297
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040014B2 RID: 5298
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x040014B3 RID: 5299
	[NonSerialized]
	public const int Int_4 = 7;

	// Token: 0x040014B4 RID: 5300
	[NonSerialized]
	public const int Int_5 = 9;

	// Token: 0x040014B5 RID: 5301
	[NonSerialized]
	public const int Int_6 = 10;

	// Token: 0x040014B6 RID: 5302
	[NonSerialized]
	public const int Int_7 = 11;

	// Token: 0x040014B7 RID: 5303
	[NonSerialized]
	public const int Int_8 = 12;

	// Token: 0x040014B8 RID: 5304
	[NonSerialized]
	public const int Int_9 = 22;

	// Token: 0x040014B9 RID: 5305
	[NonSerialized]
	public const int Int_10 = 43;
}
