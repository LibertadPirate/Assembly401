using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x0200038B RID: 907
public class GClass341 : GClass337
{
	// Token: 0x06001D5A RID: 7514 RVA: 0x002EA70C File Offset: 0x002E890C
	public GClass341(BotOwner owner) : base(owner)
	{
		GClass48 layer = new GClass48(owner, 80);
		base.method_0(5, layer, true);
		GClass118 layer2 = new GClass118(owner, 78);
		base.method_0(12, layer2, true);
		GClass166 layer3 = new GClass166(owner, 75);
		base.method_0(11, layer3, true);
		GClass84 layer4 = new GClass84(owner, 70);
		base.method_0(10, layer4, true);
		this.Gclass68_0 = new GClass68(owner, 65);
		base.method_0(1, this.Gclass68_0, true);
		GClass39 layer5 = new GClass39(owner, 50);
		base.method_0(7, layer5, true);
		GClass139 layer6 = new GClass139(owner, 30);
		base.method_0(9, layer6, true);
		GClass46 layer7 = new GClass46(owner, 9);
		base.method_0(6, layer7, true);
		GClass133 layer8 = new GClass133(owner, 0);
		base.method_0(2, layer8, true);
		this.method_6();
	}

	// Token: 0x06001D5B RID: 7515 RVA: 0x0018A652 File Offset: 0x00188852
	public override GClass671 EventsPriority()
	{
		return new GClass671(-1, 75, 55, 76, -1, -1);
	}

	// Token: 0x06001D5C RID: 7516 RVA: 0x0018A662 File Offset: 0x00188862
	public override void ManualUpdate()
	{
		if (this.Float_2 < Time.time)
		{
			this.Float_2 = Time.time + 2f;
			this.method_11();
		}
	}

	// Token: 0x06001D5D RID: 7517 RVA: 0x0018A688 File Offset: 0x00188888
	public override string ShortName()
	{
		return "FollowerGluharScout";
	}

	// Token: 0x06001D5E RID: 7518 RVA: 0x002EA7F4 File Offset: 0x002E89F4
	public void method_6()
	{
		if (this.Gclass435_0 == null)
		{
			if (this.Owner.BotFollower.BossToFollow != null)
			{
				this.method_7(this.Owner.BotFollower.BossToFollow);
				return;
			}
			this.Owner.BotFollower.OnBossFinded += this.method_9;
		}
	}

	// Token: 0x06001D5F RID: 7519 RVA: 0x002EA850 File Offset: 0x002E8A50
	public void method_7(IBossToFollow bossToFollow)
	{
		GClass435 gclass = bossToFollow.Player().AIData.BotOwner.Boss.BossLogic as GClass435;
		if (gclass != null)
		{
			this.SetBoss(gclass);
			gclass.OnScoutWannaAttack += this.method_8;
			return;
		}
		UnityEngine.Debug.LogError("Can't find boss gluhar");
	}

	// Token: 0x06001D60 RID: 7520 RVA: 0x0018A68F File Offset: 0x0018888F
	public void method_8(BotOwner obj)
	{
		if (obj.Id != this.Owner.Id)
		{
			this.method_10();
		}
	}

	// Token: 0x06001D61 RID: 7521 RVA: 0x0018A6AA File Offset: 0x001888AA
	public void method_9(IBossToFollow bossToFollow)
	{
		this.method_7(bossToFollow);
		this.Owner.BotFollower.OnBossFinded -= this.method_9;
	}

	// Token: 0x06001D62 RID: 7522 RVA: 0x0018A6CF File Offset: 0x001888CF
	public void method_10()
	{
		this.Bool_0 = true;
		this.Bool_1 = false;
		this.Owner.Tactic.SetTactic(BotsGroup.BotCurrentTactic.Protect, false, -1f);
		this.Gclass68_0.ShallAttack(this.Bool_1);
	}

	// Token: 0x06001D63 RID: 7523 RVA: 0x002EA8A4 File Offset: 0x002E8AA4
	public void method_11()
	{
		if (this.Gclass435_0 == null)
		{
			return;
		}
		EnemyInfo goalEnemy = this.Owner.Memory.GoalEnemy;
		if (this.Bool_1)
		{
			if (this.Float_1 < Time.time)
			{
				if (goalEnemy != null)
				{
					bool bool_ = goalEnemy.Distance > this.Owner.Settings.FileSettings.Boss.GLUHAR_FOLLOWER_SCOUT_DIST_END_ATTACK;
					this.Bool_1 = bool_;
				}
				else
				{
					this.Bool_1 = false;
				}
				this.Float_1 = Time.time + 3f;
				return;
			}
		}
		else if (this.Float_1 < Time.time && goalEnemy != null)
		{
			this.Bool_1 = (goalEnemy.Distance < this.Owner.Settings.FileSettings.Boss.GLUHAR_FOLLOWER_SCOUT_DIST_START_ATTACK && goalEnemy.IsVisible);
			this.Float_1 = Time.time + 3f;
			if (!this.Bool_1 && this.Owner.BotFollower.BossToFollow != null)
			{
				List<BotOwner> followers = this.Owner.BotFollower.BossToFollow.Followers;
				float num = float.MaxValue;
				foreach (BotOwner botOwner in followers)
				{
					if (botOwner.Profile.Info.Settings.Role == WildSpawnType.followerGluharAssault || botOwner.Profile.Info.Settings.Role == WildSpawnType.bossGluhar)
					{
						float sqrMagnitude = (botOwner.Position - this.Owner.Position).sqrMagnitude;
						if (sqrMagnitude < num)
						{
							num = sqrMagnitude;
						}
					}
				}
				if (num < this.Float_0)
				{
					this.Bool_1 = true;
					this.Gclass435_0.OneScoutDoAttack(this.Owner);
				}
			}
		}
	}

	// Token: 0x040014BA RID: 5306
	[NonSerialized]
	public const int Int_0 = 1;

	// Token: 0x040014BB RID: 5307
	[NonSerialized]
	public const int Int_1 = 2;

	// Token: 0x040014BC RID: 5308
	[NonSerialized]
	public const int Int_2 = 5;

	// Token: 0x040014BD RID: 5309
	[NonSerialized]
	public const int Int_3 = 6;

	// Token: 0x040014BE RID: 5310
	[NonSerialized]
	public const int Int_4 = 7;

	// Token: 0x040014BF RID: 5311
	[NonSerialized]
	public const int Int_5 = 9;

	// Token: 0x040014C0 RID: 5312
	[NonSerialized]
	public const int Int_6 = 10;

	// Token: 0x040014C1 RID: 5313
	[NonSerialized]
	public const int Int_7 = 11;

	// Token: 0x040014C2 RID: 5314
	[NonSerialized]
	public const int Int_8 = 12;

	// Token: 0x040014C3 RID: 5315
	[NonSerialized]
	public GClass68 Gclass68_0;

	// Token: 0x040014C4 RID: 5316
	[NonSerialized]
	public float Float_0 = 900f;

	// Token: 0x040014C5 RID: 5317
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040014C6 RID: 5318
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040014C7 RID: 5319
	[NonSerialized]
	public float Float_1;

	// Token: 0x040014C8 RID: 5320
	[NonSerialized]
	public float Float_2;
}
