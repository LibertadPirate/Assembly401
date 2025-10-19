using System;
using EFT;
using UnityEngine;

// Token: 0x0200038C RID: 908
public class BossKojaniyBrainClass : GClass356
{
	// Token: 0x170004DD RID: 1245
	// (get) Token: 0x06001D64 RID: 7524 RVA: 0x0018A707 File Offset: 0x00188907
	public bool IAmReady
	{
		get
		{
			return this.Gclass105_0.IAmReady;
		}
	}

	// Token: 0x06001D65 RID: 7525 RVA: 0x002EAA78 File Offset: 0x002E8C78
	public BossKojaniyBrainClass(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass166 layer3 = new GClass166(owner, 75);
		base.method_0(11, layer3, true);
		this.Gclass105_0 = new GClass105(owner, 60);
		base.method_0(1, this.Gclass105_0, true);
		GClass39 layer4 = new GClass39(owner, 50);
		base.method_0(8, layer4, true);
		this.Gclass135_0 = new GClass135(owner, 11, true, CoverLevel.Sit, false);
		base.method_0(2, this.Gclass135_0, true);
		this.Gclass106_0 = new GClass106(owner, 40);
		base.method_0(3, this.Gclass106_0, true);
	}

	// Token: 0x06001D66 RID: 7526 RVA: 0x0018A714 File Offset: 0x00188914
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 55, 76, -1, -1);
	}

	// Token: 0x06001D67 RID: 7527 RVA: 0x0018A724 File Offset: 0x00188924
	public void SetBossKojaniy(GInterface6 bossKojaniy)
	{
		this.Gclass105_0.SetBossKojaniy(bossKojaniy);
	}

	// Token: 0x06001D68 RID: 7528 RVA: 0x0018A732 File Offset: 0x00188932
	public override void SetCorePosition(Vector3 pos)
	{
		this.Gclass105_0.SetCorePosition(pos);
		this.Gclass135_0.SetCorePosition(pos);
	}

	// Token: 0x06001D69 RID: 7529 RVA: 0x0018A74C File Offset: 0x0018894C
	public override string ShortName()
	{
		return "FollowerKojaniy";
	}

	// Token: 0x040014C9 RID: 5321
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040014CA RID: 5322
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040014CB RID: 5323
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x040014CC RID: 5324
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x040014CD RID: 5325
	[NonSerialized]
	public const int Int_4 = 8;

	// Token: 0x040014CE RID: 5326
	[NonSerialized]
	public const int Int_5 = 11;

	// Token: 0x040014CF RID: 5327
	[NonSerialized]
	public const int Int_6 = 12;

	// Token: 0x040014D0 RID: 5328
	[NonSerialized]
	public GClass105 Gclass105_0;

	// Token: 0x040014D1 RID: 5329
	[NonSerialized]
	public GClass106 Gclass106_0;

	// Token: 0x040014D2 RID: 5330
	[NonSerialized]
	public GClass135 Gclass135_0;
}
