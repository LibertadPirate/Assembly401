using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020003A0 RID: 928
public class GClass362 : GClass356
{
	// Token: 0x06001DC5 RID: 7621 RVA: 0x002EC294 File Offset: 0x002EA494
	public GClass362(BotOwner owner) : base(owner)
	{
		this.Gclass151_0 = new GClass151(owner, 150);
		base.method_0(1, this.Gclass151_0, false);
		GClass48 layer = new GClass48(owner, 130);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 128);
		base.method_0(12, layer2, true);
		this.Gclass152_0 = new GClass152(owner, 120);
		base.method_0(4, this.Gclass152_0, true);
		GClass166 layer3 = new GClass166(owner, 100);
		base.method_0(11, layer3, true);
		GClass101 layer4 = new GClass101(owner, 47, new Func<bool>(GClass362.Class236.class236_0.method_0));
		base.method_0(3, layer4, true);
		this.Class103_0 = new Class103(owner, 12);
		base.method_0(7, this.Class103_0, true);
		this.Gclass135_0 = new GClass135(owner, 11, true, CoverLevel.Lay, false);
		base.method_0(2, this.Gclass135_0, true);
		this.Owner.Boss.OnFollowerStatusChange += this.method_7;
	}

	// Token: 0x06001DC6 RID: 7622 RVA: 0x0018AA9B File Offset: 0x00188C9B
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 125, 55, -1, -1, -1);
	}

	// Token: 0x06001DC7 RID: 7623 RVA: 0x0018AAAA File Offset: 0x00188CAA
	public override void ManualUpdate()
	{
		this.method_9();
		if (this.Float_1 < Time.time)
		{
			this.Float_1 = Time.time + 2f;
			this.method_6();
		}
		base.ManualUpdate();
	}

	// Token: 0x06001DC8 RID: 7624 RVA: 0x0018AADC File Offset: 0x00188CDC
	public override void SetCorePosition(Vector3 pos)
	{
		this.Gclass135_0.SetCorePosition(pos);
	}

	// Token: 0x06001DC9 RID: 7625 RVA: 0x0018AAEA File Offset: 0x00188CEA
	public override string ShortName()
	{
		return "SectantPriest";
	}

	// Token: 0x06001DCA RID: 7626 RVA: 0x002EC3B4 File Offset: 0x002EA5B4
	public void method_6()
	{
		this.Bool_0 = (this.Owner.AIData.PlaceInfo != null && this.Owner.AIData.PlaceInfo.IsInside);
		this.Gclass152_0.SetInside(this.Bool_0);
		this.Gclass151_0.SetInside(this.Bool_0);
	}

	// Token: 0x06001DCB RID: 7627 RVA: 0x0018AAF1 File Offset: 0x00188CF1
	public void method_7(BotOwner arg1, FollowerStatusChange arg2)
	{
		if (this.Owner.Boss.Followers.Count < 1)
		{
			this.method_8();
		}
	}

	// Token: 0x06001DCC RID: 7628 RVA: 0x0018AB11 File Offset: 0x00188D11
	public void method_8()
	{
		if (this.Owner.WeaponManager.Grenades.HaveGrenade)
		{
			base.method_1(1);
			return;
		}
		UnityEngine.Debug.LogError("sectant priest can't change logic to suicide because have no grenade");
	}

	// Token: 0x06001DCD RID: 7629 RVA: 0x002EC41C File Offset: 0x002EA61C
	public void method_9()
	{
		if (!this.Bool_0)
		{
			return;
		}
		if (this.Float_2 < Time.time)
		{
			this.Float_2 = Time.time + 5f;
			if (this.Owner.Memory.GoalEnemy != null)
			{
				return;
			}
			foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.Owner.EnemiesController.EnemyInfos)
			{
				if (keyValuePair.Value.Distance < 30f)
				{
					keyValuePair.Value.SetVisible(true);
				}
			}
		}
	}

	// Token: 0x06001DCE RID: 7630 RVA: 0x0018AB3C File Offset: 0x00188D3C
	public override void Dispose()
	{
		this.Owner.Boss.OnFollowerStatusChange -= this.method_7;
		base.Dispose();
	}

	// Token: 0x0400157D RID: 5501
	[NonSerialized]
	public const float Float_0 = 30f;

	// Token: 0x0400157E RID: 5502
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x0400157F RID: 5503
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001580 RID: 5504
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001581 RID: 5505
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x04001582 RID: 5506
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x04001583 RID: 5507
	[NonSerialized]
	public const int Int_5 = 7;

	// Token: 0x04001584 RID: 5508
	[NonSerialized]
	public const int Int_6 = 11;

	// Token: 0x04001585 RID: 5509
	[NonSerialized]
	public const int Int_7 = 12;

	// Token: 0x04001586 RID: 5510
	[NonSerialized]
	public float Float_1;

	// Token: 0x04001587 RID: 5511
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001588 RID: 5512
	[NonSerialized]
	public GClass135 Gclass135_0;

	// Token: 0x04001589 RID: 5513
	[NonSerialized]
	public GClass151 Gclass151_0;

	// Token: 0x0400158A RID: 5514
	[NonSerialized]
	public GClass152 Gclass152_0;

	// Token: 0x0400158B RID: 5515
	[NonSerialized]
	public Class103 Class103_0;

	// Token: 0x0400158C RID: 5516
	[NonSerialized]
	public float Float_2;

	// Token: 0x020022AC RID: 8876
	[CompilerGenerated]
	[Serializable]
	public class Class236
	{
		// Token: 0x06010ECE RID: 69326 RVA: 0x002301F4 File Offset: 0x0022E3F4
		public bool method_0()
		{
			return true;
		}

		// Token: 0x0400D156 RID: 53590
		public static readonly GClass362.Class236 class236_0 = new GClass362.Class236();

		// Token: 0x0400D157 RID: 53591
		public static Func<bool> func_0;
	}
}
