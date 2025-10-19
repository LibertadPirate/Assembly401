using System;
using EFT;

// Token: 0x02000395 RID: 917
public class GClass345 : BaseBrain
{
	// Token: 0x06001D90 RID: 7568 RVA: 0x002EB4C8 File Offset: 0x002E96C8
	public GClass345(BotOwner owner) : base(owner)
	{
		this.Owner.Memory.OnGoalEnemyChanged += this.method_6;
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass114 layer3 = new GClass114(owner, 77);
		base.method_0(11, layer3, true);
		GClass84 layer4 = new GClass84(owner, 70);
		base.method_0(10, layer4, true);
		GClass112 layer5 = new GClass112(owner, 60);
		base.method_0(1, layer5, true);
		GClass166 layer6 = new GClass166(owner, 50);
		base.method_0(8, layer6, true);
		GClass92 layer7 = new GClass92(owner, 46);
		base.method_0(3, layer7, true);
		GClass139 layer8 = new GClass139(owner, 30);
		base.method_0(9, layer8, true);
		GClass116 layer9 = new GClass116(owner, 9);
		base.method_0(43, layer9, true);
		GClass86 layer10 = new GClass86(owner, 2);
		base.method_0(22, layer10, true);
		GClass133 layer11 = new GClass133(owner, 0);
		base.method_0(2, layer11, true);
	}

	// Token: 0x06001D91 RID: 7569 RVA: 0x002EB5DC File Offset: 0x002E97DC
	public void method_6(BotOwner obj)
	{
		EnemyInfo goalEnemy = this.Owner.Memory.GoalEnemy;
		if (goalEnemy != null && !goalEnemy.IsVisible)
		{
			this.Owner.BotTalk.SetSilence(30f);
		}
	}

	// Token: 0x06001D92 RID: 7570 RVA: 0x0018A8AC File Offset: 0x00188AAC
	public override string ShortName()
	{
		return "KolonSec";
	}

	// Token: 0x06001D93 RID: 7571 RVA: 0x0018A8B3 File Offset: 0x00188AB3
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 67, 48, 74, -1, -1);
	}

	// Token: 0x06001D94 RID: 7572 RVA: 0x0018A8C3 File Offset: 0x00188AC3
	public override void Dispose()
	{
		this.Owner.Memory.OnGoalEnemyChanged -= this.method_6;
		base.Dispose();
	}

	// Token: 0x0400151F RID: 5407
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001520 RID: 5408
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001521 RID: 5409
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001522 RID: 5410
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x04001523 RID: 5411
	[NonSerialized]
	public const int Int_4 = 7;

	// Token: 0x04001524 RID: 5412
	[NonSerialized]
	public const int Int_5 = 8;

	// Token: 0x04001525 RID: 5413
	[NonSerialized]
	public const int Int_6 = 9;

	// Token: 0x04001526 RID: 5414
	[NonSerialized]
	public const int Int_7 = 10;

	// Token: 0x04001527 RID: 5415
	[NonSerialized]
	public const int Int_8 = 11;

	// Token: 0x04001528 RID: 5416
	[NonSerialized]
	public const int Int_9 = 12;

	// Token: 0x04001529 RID: 5417
	[NonSerialized]
	public const int Int_10 = 22;

	// Token: 0x0400152A RID: 5418
	[NonSerialized]
	public const int Int_11 = 43;
}
