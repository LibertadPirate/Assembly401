using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x0200039F RID: 927
public class GClass361 : GClass356
{
	// Token: 0x06001DBC RID: 7612 RVA: 0x002EC130 File Offset: 0x002EA330
	public GClass361(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 130);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 128);
		base.method_0(12, layer2, true);
		this.Gclass147_0 = new GClass147(owner, 100);
		base.method_0(1, this.Gclass147_0, true);
		Class99 layer3 = new Class99(owner, 47, false);
		base.method_0(3, layer3, true);
		this.Gclass135_0 = new GClass135(owner, 11, true, CoverLevel.Lay, false);
		base.method_0(2, this.Gclass135_0, true);
		this.Owner.Boss.OnFollowerStatusChange += this.method_6;
	}

	// Token: 0x06001DBD RID: 7613 RVA: 0x0018A9FA File Offset: 0x00188BFA
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 125, 55, -1, -1, -1);
	}

	// Token: 0x06001DBE RID: 7614 RVA: 0x0018AA09 File Offset: 0x00188C09
	public override void ManualUpdate()
	{
		this.method_8();
		base.ManualUpdate();
	}

	// Token: 0x06001DBF RID: 7615 RVA: 0x0018AA17 File Offset: 0x00188C17
	public override void SetCorePosition(Vector3 pos)
	{
		this.Gclass135_0.SetCorePosition(pos);
	}

	// Token: 0x06001DC0 RID: 7616 RVA: 0x0018AA25 File Offset: 0x00188C25
	public override string ShortName()
	{
		return "SctPredvst";
	}

	// Token: 0x06001DC1 RID: 7617 RVA: 0x0018AA2C File Offset: 0x00188C2C
	public void method_6(BotOwner arg1, FollowerStatusChange arg2)
	{
		if (this.Owner.Boss.Followers.Count < 1)
		{
			this.method_7();
		}
	}

	// Token: 0x06001DC2 RID: 7618 RVA: 0x0018AA4C File Offset: 0x00188C4C
	public void method_7()
	{
		if (this.Owner.WeaponManager.Grenades.HaveGrenade)
		{
			base.method_1(1);
			return;
		}
		UnityEngine.Debug.LogError("sectant priest can't change logic to suicide because have no grenade");
	}

	// Token: 0x06001DC3 RID: 7619 RVA: 0x002EC1E0 File Offset: 0x002EA3E0
	public void method_8()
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

	// Token: 0x06001DC4 RID: 7620 RVA: 0x0018AA77 File Offset: 0x00188C77
	public override void Dispose()
	{
		this.Owner.Boss.OnFollowerStatusChange -= this.method_6;
		base.Dispose();
	}

	// Token: 0x0400156F RID: 5487
	[NonSerialized]
	public const float Float_0 = 30f;

	// Token: 0x04001570 RID: 5488
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001571 RID: 5489
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001572 RID: 5490
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001573 RID: 5491
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x04001574 RID: 5492
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x04001575 RID: 5493
	[NonSerialized]
	public const int Int_5 = 7;

	// Token: 0x04001576 RID: 5494
	[NonSerialized]
	public const int Int_6 = 12;

	// Token: 0x04001577 RID: 5495
	[NonSerialized]
	public float Float_1;

	// Token: 0x04001578 RID: 5496
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001579 RID: 5497
	[NonSerialized]
	public GClass135 Gclass135_0;

	// Token: 0x0400157A RID: 5498
	[NonSerialized]
	public GClass147 Gclass147_0;

	// Token: 0x0400157B RID: 5499
	[NonSerialized]
	public Class103 Class103_0;

	// Token: 0x0400157C RID: 5500
	[NonSerialized]
	public float Float_2;
}
