using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02000393 RID: 915
public class GClass343 : BaseBrain
{
	// Token: 0x06001D82 RID: 7554 RVA: 0x002EB084 File Offset: 0x002E9284
	public GClass343(BotOwner owner) : base(owner)
	{
		this.Owner.Memory.OnGoalEnemyChanged += this.method_8;
		this.Owner.WeaponManager.Melee.OnTryHit += this.method_6;
		GClass48 layer = new GClass48(owner, 90);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 88);
		base.method_0(12, layer2, true);
		GClass114 layer3 = new GClass114(owner, 77);
		base.method_0(11, layer3, true);
		this.Gclass111_0 = new GClass111(owner, 75);
		base.method_0(7, this.Gclass111_0, true);
		this.Gclass110_0 = new GClass110(owner, 65);
		base.method_0(3, this.Gclass110_0, true);
		GClass116 layer4 = new GClass116(owner, 45);
		base.method_0(1, layer4, true);
		GClass133 layer5 = new GClass133(owner, 0);
		base.method_0(2, layer5, true);
		this.Owner.GetPlayer.BeingHitAction += this.method_9;
	}

	// Token: 0x06001D83 RID: 7555 RVA: 0x0018A85C File Offset: 0x00188A5C
	public void method_6(BotOwner obj)
	{
		this.method_7();
	}

	// Token: 0x06001D84 RID: 7556 RVA: 0x002EB190 File Offset: 0x002E9390
	public void method_7()
	{
		for (int i = 0; i < this.Owner.BotsGroup.MembersCount; i++)
		{
			if (GClass856.IsTrue100(70f))
			{
				GClass343.Class235 @class = new GClass343.Class235();
				@class.mem = this.Owner.BotsGroup.Member(i);
				if (@class.mem != this.Owner)
				{
					@class.mem.AITaskManager.RegisterDelayedTask(GClass856.Random(0f, 2f), new Action(@class.method_0));
				}
			}
		}
	}

	// Token: 0x06001D85 RID: 7557 RVA: 0x002EB220 File Offset: 0x002E9420
	public void method_8(BotOwner obj)
	{
		EnemyInfo goalEnemy = this.Owner.Memory.GoalEnemy;
		if (goalEnemy != null && !goalEnemy.IsVisible)
		{
			this.Owner.BotTalk.SetSilence(30f);
		}
	}

	// Token: 0x06001D86 RID: 7558 RVA: 0x0018A864 File Offset: 0x00188A64
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 45, 76, -1, -1);
	}

	// Token: 0x06001D87 RID: 7559 RVA: 0x002EB260 File Offset: 0x002E9460
	public void method_9(DamageInfoStruct damageInfo, EBodyPart bodyPart, float damageReducedByArmor)
	{
		EnemyInfo goalEnemy = this.Owner.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return;
		}
		if (damageInfo.Player != goalEnemy)
		{
			return;
		}
		if (goalEnemy.Distance > 5f)
		{
			this.Gclass111_0.UpdateLastFarShotTime();
			this.Gclass110_0.UpdateLastFarShotTime();
		}
	}

	// Token: 0x06001D88 RID: 7560 RVA: 0x002EB2B0 File Offset: 0x002E94B0
	public override void Dispose()
	{
		this.Owner.Memory.OnGoalEnemyChanged -= this.method_8;
		this.Owner.WeaponManager.Melee.OnTryHit -= this.method_6;
		this.Owner.GetPlayer.BeingHitAction -= this.method_9;
		base.Dispose();
	}

	// Token: 0x06001D89 RID: 7561 RVA: 0x0018A874 File Offset: 0x00188A74
	public override string ShortName()
	{
		return "BossKolontay";
	}

	// Token: 0x04001503 RID: 5379
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x04001504 RID: 5380
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x04001505 RID: 5381
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001506 RID: 5382
	[NonSerialized]
	public const int Int_3 = 5;

	// Token: 0x04001507 RID: 5383
	[NonSerialized]
	public const int Int_4 = 7;

	// Token: 0x04001508 RID: 5384
	[NonSerialized]
	public const int Int_5 = 8;

	// Token: 0x04001509 RID: 5385
	[NonSerialized]
	public const int Int_6 = 11;

	// Token: 0x0400150A RID: 5386
	[NonSerialized]
	public const int Int_7 = 12;

	// Token: 0x0400150B RID: 5387
	[NonSerialized]
	public const float Float_0 = 5f;

	// Token: 0x0400150C RID: 5388
	[NonSerialized]
	public GClass111 Gclass111_0;

	// Token: 0x0400150D RID: 5389
	[NonSerialized]
	public GClass110 Gclass110_0;

	// Token: 0x020022AB RID: 8875
	[CompilerGenerated]
	public class Class235
	{
		// Token: 0x06010ECB RID: 69323 RVA: 0x00645D20 File Offset: 0x00643F20
		public void method_0()
		{
			this.mem.BotTalk.Say(EPhraseTrigger.Toxic, true, null);
		}

		// Token: 0x0400D155 RID: 53589
		public BotOwner mem;
	}
}
