using System;
using EFT;

// Token: 0x02000394 RID: 916
public class GClass344 : BaseBrain
{
	// Token: 0x06001D8A RID: 7562 RVA: 0x002EB31C File Offset: 0x002E951C
	public GClass344(BotOwner owner) : base(owner)
	{
		this.Owner.Memory.OnGoalEnemyChanged += this.method_6;
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass114 layer3 = new GClass114(owner, 77);
		base.method_0(11, layer3, true);
		GClass166 layer4 = new GClass166(owner, 75);
		base.method_0(8, layer4, true);
		GClass84 layer5 = new GClass84(owner, 70);
		base.method_0(10, layer5, true);
		this.Gclass115_0 = new GClass115(owner, 60, 300f);
		base.method_0(1, this.Gclass115_0, true);
		this.Gclass113_0 = new GClass113(owner, 59);
		base.method_0(13, this.Gclass113_0, true);
		GClass139 layer6 = new GClass139(owner, 30);
		base.method_0(9, layer6, true);
		GClass116 layer7 = new GClass116(owner, 9);
		base.method_0(43, layer7, true);
		GClass86 layer8 = new GClass86(owner, 2);
		base.method_0(22, layer8, true);
		GClass133 layer9 = new GClass133(owner, 0);
		base.method_0(2, layer9, true);
		this.Gclass453_0 = new GClass453<GClass441>(owner);
		this.Gclass453_0.FindBoss(null);
		this.SetProtect(false);
	}

	// Token: 0x06001D8B RID: 7563 RVA: 0x0018A87B File Offset: 0x00188A7B
	public override string ShortName()
	{
		return "FlKlnAslt";
	}

	// Token: 0x06001D8C RID: 7564 RVA: 0x0018A882 File Offset: 0x00188A82
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 67, 45, 74, -1, -1);
	}

	// Token: 0x06001D8D RID: 7565 RVA: 0x002EB464 File Offset: 0x002E9664
	public void method_6(BotOwner obj)
	{
		EnemyInfo goalEnemy = this.Owner.Memory.GoalEnemy;
		if (goalEnemy != null)
		{
			this.method_7(goalEnemy);
		}
	}

	// Token: 0x06001D8E RID: 7566 RVA: 0x002EB48C File Offset: 0x002E968C
	public void method_7(EnemyInfo myEnemy)
	{
		if (myEnemy.IsVisible && myEnemy.HaveSeenPersonal)
		{
			bool protectBoss = myEnemy.Distance < 25f;
			this.Gclass453_0.BossLogic.MyAssaultCheckProtect(protectBoss);
		}
	}

	// Token: 0x06001D8F RID: 7567 RVA: 0x0018A892 File Offset: 0x00188A92
	public void SetProtect(bool v)
	{
		this.Gclass115_0.SetProtect(v);
		this.Gclass113_0.SetProtect(v);
	}

	// Token: 0x0400150E RID: 5390
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x0400150F RID: 5391
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001510 RID: 5392
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001511 RID: 5393
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x04001512 RID: 5394
	[NonSerialized]
	public const int Int_4 = 7;

	// Token: 0x04001513 RID: 5395
	[NonSerialized]
	public const int Int_5 = 8;

	// Token: 0x04001514 RID: 5396
	[NonSerialized]
	public const int Int_6 = 9;

	// Token: 0x04001515 RID: 5397
	[NonSerialized]
	public const int Int_7 = 10;

	// Token: 0x04001516 RID: 5398
	[NonSerialized]
	public const int Int_8 = 11;

	// Token: 0x04001517 RID: 5399
	[NonSerialized]
	public const int Int_9 = 12;

	// Token: 0x04001518 RID: 5400
	[NonSerialized]
	public const int Int_10 = 13;

	// Token: 0x04001519 RID: 5401
	[NonSerialized]
	public const int Int_11 = 22;

	// Token: 0x0400151A RID: 5402
	[NonSerialized]
	public const int Int_12 = 43;

	// Token: 0x0400151B RID: 5403
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400151C RID: 5404
	[NonSerialized]
	public GClass115 Gclass115_0;

	// Token: 0x0400151D RID: 5405
	[NonSerialized]
	public GClass113 Gclass113_0;

	// Token: 0x0400151E RID: 5406
	[NonSerialized]
	public GClass453<GClass441> Gclass453_0;
}
