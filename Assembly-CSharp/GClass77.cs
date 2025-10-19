using System;
using EFT;
using UnityEngine;

// Token: 0x02000301 RID: 769
public class GClass77 : GClass76
{
	// Token: 0x06001729 RID: 5929 RVA: 0x002C7748 File Offset: 0x002C5948
	public GClass77(BotOwner bot, int priority, int preferAttackDist = -1, int minStackDist = -1) : base(bot, priority)
	{
		this.String_2 = "BirdEyeFight";
		if (preferAttackDist > 0)
		{
			this.Int_2 = preferAttackDist;
		}
		if (minStackDist > 0)
		{
			this.Int_1 = minStackDist;
		}
		this.Gclass483_0 = this.BotOwner_0.FindPlaceToShoot.Register(this.Int_2, this.Int_1, 0.2f);
		this.BotOwner_0.BotsGroup.OnMemberRemove += this.method_18;
	}

	// Token: 0x0600172A RID: 5930 RVA: 0x002C77C4 File Offset: 0x002C59C4
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "toDF", null);
		}
		if (this.method_20())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "hl", null);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool canShoot = goalEnemy.CanShoot;
		bool isVisible = goalEnemy.IsVisible;
		this.method_21();
		float num = Time.time - this.BotOwner_0.Memory.GoalEnemy.GroupInfo.EnemyLastSeenTimeReal;
		if (this.Bool_4 && num < 10f)
		{
			if (canShoot && isVisible)
			{
				return base.method_14("aggSht");
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToEnemy, "aggRun", null);
		}
		else
		{
			if (canShoot && isVisible && !this.method_17())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "!TA", null);
			}
			if (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0.CanIShootToEnemy)
			{
				this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
				if ((this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).sqrMagnitude > 2f)
				{
					this.BotOwner_0.Memory.CheckIsInCover2();
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "tc1", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromCover, "sfc1", null);
			}
			else
			{
				if (canShoot && isVisible && goalEnemy.Distance > 30f)
				{
					return base.method_14("canVis");
				}
				ShootPointClass shootToPoint = new ShootPointClass(goalEnemy.GetPartToShoot(), 1f);
				return base.method_13(false, this.Gclass483_0, shootToPoint);
			}
		}
	}

	// Token: 0x0600172B RID: 5931 RVA: 0x001856F1 File Offset: 0x001838F1
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x0600172C RID: 5932 RVA: 0x00185703 File Offset: 0x00183903
	public override string Name()
	{
		return this.String_2;
	}

	// Token: 0x0600172D RID: 5933 RVA: 0x0018570B File Offset: 0x0018390B
	public override AICoreActionEndStruct EndGoToPoint()
	{
		AICoreActionEndStruct aicoreActionEndStruct = this.method_19();
		if (aicoreActionEndStruct.Value)
		{
			this.CustomNavigationPoint_0 = null;
		}
		return aicoreActionEndStruct;
	}

	// Token: 0x0600172E RID: 5934 RVA: 0x002C796C File Offset: 0x002C5B6C
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		if (this.Float_6 > Time.time)
		{
			return this.AICoreActionEndStruct_1;
		}
		base.method_15(this.GetShootPoint());
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("noSh", true);
		}
		if (!goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("noVs", true);
		}
		if (!this.method_17())
		{
			return this.AICoreActionEndStruct_1;
		}
		if (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0.CanIShootToEnemy)
		{
			return new AICoreActionEndStruct("HC", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600172F RID: 5935 RVA: 0x002C7A08 File Offset: 0x002C5C08
	public bool method_17()
	{
		if (this.BotOwner_0.BotsGroup.MembersCount <= 1)
		{
			return false;
		}
		float num = float.MinValue;
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner = this.BotOwner_0.BotsGroup.Member(i);
			if (botOwner.Id != this.BotOwner_0.Id)
			{
				float num2 = Time.time - botOwner.ShootData.LastTriggerPressd;
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		return num < 5f;
	}

	// Token: 0x06001730 RID: 5936 RVA: 0x002C7A90 File Offset: 0x002C5C90
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		if (this.BotOwner_0.Memory.GoalEnemy.Distance < 30f)
		{
			this.Float_5 = Time.time + 15f;
			return new AICoreActionEndStruct("tooClose", true);
		}
		return base.EndRunToEnemy();
	}

	// Token: 0x06001731 RID: 5937 RVA: 0x00185722 File Offset: 0x00183922
	public override AICoreActionEndStruct EndRunToCover()
	{
		return base.EndRunToCover();
	}

	// Token: 0x06001732 RID: 5938 RVA: 0x0018572A File Offset: 0x0018392A
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001733 RID: 5939 RVA: 0x002C7ADC File Offset: 0x002C5CDC
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal > 10f)
		{
			return this.AICoreActionEndStruct_1;
		}
		this.method_21();
		if (this.Bool_4)
		{
			return new AICoreActionEndStruct("doAggro", true);
		}
		if (this.method_20())
		{
			return new AICoreActionEndStruct("wntHeal", true);
		}
		base.method_15(this.GetShootPoint());
		string text;
		if (base.method_6(out text))
		{
			return new AICoreActionEndStruct("cShootFC", true);
		}
		if (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0.CanIShootToEnemy && (this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).sqrMagnitude > 2f)
		{
			return new AICoreActionEndStruct("wrongC", true);
		}
		if (this.CustomNavigationPoint_0 != null && !this.CustomNavigationPoint_0.CanIShootToEnemy)
		{
			ShootPointClass shootPoint = this.GetShootPoint();
			Vector3 vector;
			if (this.Gclass483_0.ManualUpdateSearch(shootPoint, 20f, out vector))
			{
				return new AICoreActionEndStruct("havePoint", true);
			}
			if (this.Float_7 < Time.time)
			{
				this.Float_7 = Time.time + 10f;
				if (this.Gclass483_0.ShootPositionType == EShootPositionType.stand)
				{
					this.Gclass483_0.Set(EShootPositionType.lay);
				}
				else
				{
					this.Gclass483_0.Set(EShootPositionType.stand);
				}
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001734 RID: 5940 RVA: 0x00185732 File Offset: 0x00183932
	public override ShootPointClass GetShootPoint()
	{
		return this.BotOwner_0.CurrentEnemyTargetPosition(true);
	}

	// Token: 0x06001735 RID: 5941 RVA: 0x00185740 File Offset: 0x00183940
	public void method_18(BotOwner obj)
	{
		if (this.BotOwner_0.BotsGroup.MembersCount <= 1)
		{
			this.method_22(false);
		}
	}

	// Token: 0x06001736 RID: 5942 RVA: 0x002C7C3C File Offset: 0x002C5E3C
	public AICoreActionEndStruct method_19()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null || (goalEnemy.IsVisible && goalEnemy.CanShoot))
		{
			return new AICoreActionEndStruct("Enemy", true);
		}
		if (this.BotOwner_0.GoToSomePointData.IsCome())
		{
			return new AICoreActionEndStruct("Come", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001737 RID: 5943 RVA: 0x002C7CA0 File Offset: 0x002C5EA0
	public bool method_20()
	{
		return Time.time - this.BotOwner_0.Memory.GoalEnemy.GroupInfo.EnemyLastSeenTimeReal >= 30f && (this.BotOwner_0.Medecine.FirstAid.Have2Do || this.BotOwner_0.Medecine.SurgicalKit.HaveWork);
	}

	// Token: 0x06001738 RID: 5944 RVA: 0x002C7D04 File Offset: 0x002C5F04
	public void method_21()
	{
		if (this.Float_8 > Time.time)
		{
			return;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal > 10f)
		{
			if (this.Bool_4)
			{
				this.Bool_4 = false;
				this.String_2 = "BirdEyeFight";
			}
			return;
		}
		this.Float_8 = Time.time + 1f;
		bool val = this.BotOwner_0.BotsGroup.MembersCount > 0;
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner = this.BotOwner_0.BotsGroup.Member(i);
			if (botOwner.Id != this.BotOwner_0.Id)
			{
				if (botOwner.Memory.HaveEnemy)
				{
					if (botOwner.Memory.GoalEnemy.IsVisible)
					{
						goto IL_BF;
					}
					val = false;
				}
				else
				{
					val = false;
				}
				IL_DE:
				this.method_22(val);
				return;
			}
			IL_BF:;
		}
		goto IL_DE;
	}

	// Token: 0x06001739 RID: 5945 RVA: 0x0018575C File Offset: 0x0018395C
	public void method_22(bool val)
	{
		if (this.Bool_4 != val)
		{
			this.Bool_4 = val;
			if (this.Bool_4)
			{
				this.String_2 = "BirdEyeAgro";
				return;
			}
			this.String_2 = "BirdEyeFight";
		}
	}

	// Token: 0x0600173A RID: 5946 RVA: 0x0018578D File Offset: 0x0018398D
	public override void Dispose()
	{
		this.BotOwner_0.BotsGroup.OnMemberRemove -= this.method_18;
		base.Dispose();
	}

	// Token: 0x040010BD RID: 4285
	[NonSerialized]
	public const string String_0 = "BirdEyeAgro";

	// Token: 0x040010BE RID: 4286
	[NonSerialized]
	public const string String_1 = "BirdEyeFight";

	// Token: 0x040010BF RID: 4287
	[NonSerialized]
	public GClass483 Gclass483_0;

	// Token: 0x040010C0 RID: 4288
	[NonSerialized]
	public float Float_7;

	// Token: 0x040010C1 RID: 4289
	[NonSerialized]
	public string String_2;

	// Token: 0x040010C2 RID: 4290
	[NonSerialized]
	public float Float_8;

	// Token: 0x040010C3 RID: 4291
	[NonSerialized]
	public bool Bool_4;
}
