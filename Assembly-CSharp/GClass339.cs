using System;
using EFT;

// Token: 0x02000389 RID: 905
public class GClass339 : GClass337
{
	// Token: 0x06001D4E RID: 7502 RVA: 0x002EA418 File Offset: 0x002E8618
	public GClass339(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass166 layer3 = new GClass166(owner, 75);
		base.method_0(11, layer3, true);
		GClass84 layer4 = new GClass84(owner, 70);
		base.method_0(10, layer4, true);
		this.Gclass67_0 = new GClass67(owner, 65);
		base.method_0(1, this.Gclass67_0, true);
		this.Gclass64_0 = new GClass64(owner, 55);
		base.method_0(8, this.Gclass64_0, true);
		GClass39 layer5 = new GClass39(owner, 50);
		base.method_0(7, layer5, true);
		GClass101 layer6 = new GClass101(owner, 47, new Func<bool>(this.Gclass67_0.ShallGoNearBoss));
		base.method_0(15, layer6, true);
		GClass139 layer7 = new GClass139(owner, 30);
		base.method_0(9, layer7, true);
		this.Gclass90_0 = new GClass90(owner, 14);
		base.method_0(3, this.Gclass90_0, true);
		GClass46 layer8 = new GClass46(owner, 9);
		base.method_0(43, layer8, true);
		GClass133 layer9 = new GClass133(owner, 0);
		base.method_0(2, layer9, true);
		this.method_6();
	}

	// Token: 0x06001D4F RID: 7503 RVA: 0x0018A5A4 File Offset: 0x001887A4
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 53, 76, -1, -1);
	}

	// Token: 0x06001D50 RID: 7504 RVA: 0x0018A5B4 File Offset: 0x001887B4
	public override string ShortName()
	{
		return "FollowerGluharAssault";
	}

	// Token: 0x06001D51 RID: 7505 RVA: 0x0018A5BB File Offset: 0x001887BB
	public override void SetBoss(GClass435 gluhar)
	{
		base.SetBoss(gluhar);
		this.Gclass67_0.SetBoss(gluhar);
		this.Gclass90_0.SetBoss(gluhar);
		this.Gclass64_0.SetBoss(gluhar);
	}

	// Token: 0x06001D52 RID: 7506 RVA: 0x002EA554 File Offset: 0x002E8754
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

	// Token: 0x06001D53 RID: 7507 RVA: 0x0018A5E8 File Offset: 0x001887E8
	public void method_7(IBossToFollow bossToFollow)
	{
		this.SubFindBoss(bossToFollow);
		this.Owner.BotFollower.OnBossFinded -= this.method_7;
	}

	// Token: 0x040014A0 RID: 5280
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040014A1 RID: 5281
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040014A2 RID: 5282
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040014A3 RID: 5283
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x040014A4 RID: 5284
	[NonSerialized]
	public const int Int_4 = 7;

	// Token: 0x040014A5 RID: 5285
	[NonSerialized]
	public const int Int_5 = 8;

	// Token: 0x040014A6 RID: 5286
	[NonSerialized]
	public const int Int_6 = 9;

	// Token: 0x040014A7 RID: 5287
	[NonSerialized]
	public const int Int_7 = 10;

	// Token: 0x040014A8 RID: 5288
	[NonSerialized]
	public const int Int_8 = 11;

	// Token: 0x040014A9 RID: 5289
	[NonSerialized]
	public const int Int_9 = 12;

	// Token: 0x040014AA RID: 5290
	[NonSerialized]
	public const int Int_10 = 15;

	// Token: 0x040014AB RID: 5291
	[NonSerialized]
	public const int Int_11 = 43;

	// Token: 0x040014AC RID: 5292
	[NonSerialized]
	public GClass67 Gclass67_0;

	// Token: 0x040014AD RID: 5293
	[NonSerialized]
	public GClass90 Gclass90_0;

	// Token: 0x040014AE RID: 5294
	[NonSerialized]
	public GClass64 Gclass64_0;
}
