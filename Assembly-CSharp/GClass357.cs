using System;
using EFT;
using UnityEngine;

// Token: 0x02000376 RID: 886
public class GClass357 : GClass356
{
	// Token: 0x06001CEF RID: 7407 RVA: 0x002E886C File Offset: 0x002E6A6C
	public GClass357(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass166 layer3 = new GClass166(owner, 75);
		base.method_0(11, layer3, true);
		this.Gclass104_0 = new GClass104(owner, 60);
		base.method_0(1, this.Gclass104_0, true);
		this.Gclass135_0 = new GClass135(owner, 11, true, CoverLevel.Sit, false);
		base.method_0(2, this.Gclass135_0, true);
		this.Gclass106_0 = new GClass106(owner, 40);
		base.method_0(3, this.Gclass106_0, true);
	}

	// Token: 0x06001CF0 RID: 7408 RVA: 0x0018A1E4 File Offset: 0x001883E4
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 45, 76, -1, -1);
	}

	// Token: 0x06001CF1 RID: 7409 RVA: 0x0018A1F4 File Offset: 0x001883F4
	public override void SetCorePosition(Vector3 pos)
	{
		this.Gclass104_0.SetCorePosition(pos);
		this.Gclass135_0.SetCorePosition(pos);
	}

	// Token: 0x06001CF2 RID: 7410 RVA: 0x0018A20E File Offset: 0x0018840E
	public override string ShortName()
	{
		return "BossKojaniy";
	}

	// Token: 0x040013FF RID: 5119
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001400 RID: 5120
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001401 RID: 5121
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001402 RID: 5122
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x04001403 RID: 5123
	[NonSerialized]
	public const int Int_4 = 11;

	// Token: 0x04001404 RID: 5124
	[NonSerialized]
	public const int Int_5 = 12;

	// Token: 0x04001405 RID: 5125
	[NonSerialized]
	public GClass104 Gclass104_0;

	// Token: 0x04001406 RID: 5126
	[NonSerialized]
	public GClass106 Gclass106_0;

	// Token: 0x04001407 RID: 5127
	[NonSerialized]
	public GClass135 Gclass135_0;
}
