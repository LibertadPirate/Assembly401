using System;
using EFT;
using UnityEngine;

// Token: 0x02000447 RID: 1095
public class BotTacticData : GClass429
{
	// Token: 0x170005C3 RID: 1475
	// (get) Token: 0x06002394 RID: 9108 RVA: 0x0018E93C File Offset: 0x0018CB3C
	public BotsGroup.BotCurrentTactic Tactic
	{
		get
		{
			return this.SubTactic.Tactic;
		}
	}

	// Token: 0x170005C4 RID: 1476
	// (get) Token: 0x06002395 RID: 9109 RVA: 0x0018E949 File Offset: 0x0018CB49
	// (set) Token: 0x06002396 RID: 9110 RVA: 0x0018E951 File Offset: 0x0018CB51
	public BotSubTactic SubTactic { get; set; }

	// Token: 0x06002397 RID: 9111 RVA: 0x0018E95A File Offset: 0x0018CB5A
	public BotTacticData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06002398 RID: 9112 RVA: 0x0018E96E File Offset: 0x0018CB6E
	public bool IsCurTactic(BotsGroup.BotCurrentTactic tactic)
	{
		return this.SubTactic.Tactic == tactic;
	}

	// Token: 0x06002399 RID: 9113 RVA: 0x00305C50 File Offset: 0x00303E50
	public void Activate()
	{
		this.AggressionCoef = GClass856.Random(this.BotOwner_0.Settings.FileSettings.Mind.MIN_START_AGGRESION_COEF, this.BotOwner_0.Settings.FileSettings.Mind.MAX_START_AGGRESION_COEF);
		if (this.BotOwner_0.Boss.IamBoss)
		{
			switch (this.BotOwner_0.Profile.Info.Settings.Role)
			{
			case WildSpawnType.bossTest:
			case WildSpawnType.bossKilla:
			case WildSpawnType.cursedAssault:
				this.SubTactic = new GClass522(this.BotOwner_0);
				goto IL_10A;
			case WildSpawnType.bossBully:
				this.SubTactic = new GClass520(this.BotOwner_0);
				goto IL_10A;
			case WildSpawnType.bossGluhar:
				this.SubTactic = new GClass521(this.BotOwner_0);
				goto IL_10A;
			case WildSpawnType.followerGluharAssault:
			case WildSpawnType.followerGluharScout:
				this.SubTactic = new GClass524(this.BotOwner_0);
				goto IL_10A;
			}
			this.SubTactic = new BotSubTactic(this.BotOwner_0);
		}
		IL_10A:
		if (this.SubTactic == null)
		{
			this.SubTactic = new BotSubTactic(this.BotOwner_0);
		}
	}

	// Token: 0x0600239A RID: 9114 RVA: 0x0018E97E File Offset: 0x0018CB7E
	public void AggressionChange(float val)
	{
		this.AggressionCoef = Mathf.Clamp(this.AggressionCoef + val, LocalBotSettingsProviderClass.Core.MIN_ARG_COEF, LocalBotSettingsProviderClass.Core.MAX_ARG_COEF);
	}

	// Token: 0x0600239B RID: 9115 RVA: 0x00305D80 File Offset: 0x00303F80
	public void SetTactic(BotsGroup.BotCurrentTactic tactic, bool shallAutoReturnToAttack = false, float delta = -1f)
	{
		if (this.ShallReturnToAttack)
		{
			return;
		}
		if (shallAutoReturnToAttack && tactic == BotsGroup.BotCurrentTactic.Ambush)
		{
			this.ShallReturnToAttack = shallAutoReturnToAttack;
			this.ReturnToAttackTime = this.SubTactic.SetTactic(tactic, shallAutoReturnToAttack, delta);
			return;
		}
		this.ReturnToAttackTime = this.SubTactic.SetTactic(tactic, false, -1f);
	}

	// Token: 0x0600239C RID: 9116 RVA: 0x0018E9A7 File Offset: 0x0018CBA7
	public void UpdateChangeTactics()
	{
		if (this.ShallReturnToAttack && this.ReturnToAttackTime < Time.time)
		{
			this.ShallReturnToAttack = false;
			this.method_0();
		}
	}

	// Token: 0x0600239D RID: 9117 RVA: 0x0018E9CB File Offset: 0x0018CBCB
	public void method_0()
	{
		this.SubTactic.SetLastTactic();
	}

	// Token: 0x0600239E RID: 9118 RVA: 0x0018E9D8 File Offset: 0x0018CBD8
	public void Dispose()
	{
		BotSubTactic subTactic = this.SubTactic;
		if (subTactic == null)
		{
			return;
		}
		subTactic.Dispose();
	}

	// Token: 0x04001936 RID: 6454
	public float AggressionCoef = 1f;

	// Token: 0x04001937 RID: 6455
	[NonSerialized]
	public bool ShallReturnToAttack;

	// Token: 0x04001938 RID: 6456
	[NonSerialized]
	public float ReturnToAttackTime;
}
