using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000377 RID: 887
public class GClass316 : BaseBrain
{
	// Token: 0x06001CF3 RID: 7411 RVA: 0x002E8918 File Offset: 0x002E6B18
	public GClass316(BotOwner owner) : base(owner)
	{
		GClass48 gclass = new GClass48(owner, 130);
		base.method_0(5, gclass, true);
		GClass118 layer = new GClass118(owner, 120);
		base.method_0(12, layer, true);
		GClass127 layer2 = new GClass127(owner, 110);
		base.method_0(14, layer2, true);
		GClass129 layer3 = new GClass129(owner, 100);
		base.method_0(7, layer3, true);
		GClass128 layer4 = new GClass128(owner, 95);
		base.method_0(16, layer4, true);
		GClass126 layer5 = new GClass126(owner, 90);
		base.method_0(1, layer5, true);
		GClass121 layer6 = new GClass121(owner, 85);
		base.method_0(15, layer6, true);
		GClass131 layer7 = new GClass131(owner, 80);
		base.method_0(4, layer7, true);
		GClass130 layer8 = new GClass130(owner, 70);
		base.method_0(3, layer8, true);
		GClass123 layer9 = new GClass123(owner, 60, gclass);
		base.method_0(6, layer9, true);
		GClass124 layer10 = new GClass124(owner, 50, gclass);
		base.method_0(17, layer10, true);
		GClass100 layer11 = new GClass100(owner, 40, new Func<bool>(GClass316.Class231.class231_0.method_0));
		base.method_0(18, layer11, true);
		this.Gclass135_0 = new GClass135(owner, 11, true, CoverLevel.Sit, false);
		base.method_0(2, this.Gclass135_0, true);
		this.Owner.Memory.OnGoalEnemyChanged += this.method_6;
		if (this.Owner.Memory.HaveEnemy)
		{
			this.Gclass135_0.SetCorePosition(this.Owner.Memory.GoalEnemy.CurrPosition);
		}
	}

	// Token: 0x06001CF4 RID: 7412 RVA: 0x0018A215 File Offset: 0x00188415
	public override void ManualUpdate()
	{
		base.ManualUpdate();
	}

	// Token: 0x06001CF5 RID: 7413 RVA: 0x002E8AC4 File Offset: 0x002E6CC4
	public void method_6(BotOwner obj)
	{
		if (Time.time - this.Float_0 > 180f && this.Owner.Memory.HaveEnemy)
		{
			this.Owner.MinesData.CacheAllInRadius(this.Owner.Memory.GoalEnemy.CurrPosition, 50f);
			this.Float_0 = Time.time;
			this.Gclass135_0.SetCorePosition(this.Owner.Memory.GoalEnemy.CurrPosition);
		}
	}

	// Token: 0x06001CF6 RID: 7414 RVA: 0x0018A21D File Offset: 0x0018841D
	public void method_7()
	{
	}

	// Token: 0x06001CF7 RID: 7415 RVA: 0x0018A21F File Offset: 0x0018841F
	public override void Dispose()
	{
		this.Owner.Memory.OnGoalEnemyChanged -= this.method_6;
		base.Dispose();
	}

	// Token: 0x06001CF8 RID: 7416 RVA: 0x0018A243 File Offset: 0x00188443
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 45, -1, -1, -1);
	}

	// Token: 0x06001CF9 RID: 7417 RVA: 0x0018A252 File Offset: 0x00188452
	public override string ShortName()
	{
		return "BossPartisan";
	}

	// Token: 0x04001408 RID: 5128
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001409 RID: 5129
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x0400140A RID: 5130
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x0400140B RID: 5131
	[NonSerialized]
	public const int Int_3 = 4;

	// Token: 0x0400140C RID: 5132
	[NonSerialized]
	public const int Int_4 = 5;

	// Token: 0x0400140D RID: 5133
	[NonSerialized]
	public const int Int_5 = 6;

	// Token: 0x0400140E RID: 5134
	[NonSerialized]
	public const int Int_6 = 7;

	// Token: 0x0400140F RID: 5135
	[NonSerialized]
	public const int Int_7 = 12;

	// Token: 0x04001410 RID: 5136
	[NonSerialized]
	public const int Int_8 = 14;

	// Token: 0x04001411 RID: 5137
	[NonSerialized]
	public const int Int_9 = 17;

	// Token: 0x04001412 RID: 5138
	[NonSerialized]
	public const int Int_10 = 18;

	// Token: 0x04001413 RID: 5139
	[NonSerialized]
	public const int Int_11 = 16;

	// Token: 0x04001414 RID: 5140
	[NonSerialized]
	public const int Int_12 = 15;

	// Token: 0x04001415 RID: 5141
	[NonSerialized]
	public float Float_0 = float.MinValue;

	// Token: 0x04001416 RID: 5142
	[NonSerialized]
	public GClass135 Gclass135_0;

	// Token: 0x020022A7 RID: 8871
	[CompilerGenerated]
	[Serializable]
	public class Class231
	{
		// Token: 0x06010EC2 RID: 69314 RVA: 0x0023017C File Offset: 0x0022E37C
		public bool method_0()
		{
			return true;
		}

		// Token: 0x0400D14D RID: 53581
		public static readonly GClass316.Class231 class231_0 = new GClass316.Class231();

		// Token: 0x0400D14E RID: 53582
		public static Func<bool> func_0;
	}
}
