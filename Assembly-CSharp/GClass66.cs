using System;
using EFT;
using UnityEngine;

// Token: 0x0200030E RID: 782
public class GClass66 : GClass65
{
	// Token: 0x06001809 RID: 6153 RVA: 0x0018609C File Offset: 0x0018429C
	public GClass66(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x0600180A RID: 6154 RVA: 0x001860A6 File Offset: 0x001842A6
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && base.GClass435_0.BossShallAttack;
	}

	// Token: 0x0600180B RID: 6155 RVA: 0x001860C7 File Offset: 0x001842C7
	public override string Name()
	{
		return "BossGlFight";
	}

	// Token: 0x0600180C RID: 6156 RVA: 0x002CD74C File Offset: 0x002CB94C
	public override void OnActivate()
	{
		this.BotOwner_0.GetPlayer.ActiveHealthController.DoPainKiller();
		GClass435 gclass = this.BotOwner_0.Boss.BossLogic as GClass435;
		if (gclass != null)
		{
			base.SetBoss(gclass);
		}
		base.OnActivate();
	}

	// Token: 0x0600180D RID: 6157 RVA: 0x002CD794 File Offset: 0x002CB994
	public override void ManualUpdate()
	{
		bool securityWannaAttack = this.method_33();
		base.GClass435_0.SecurityWannaAttack = securityWannaAttack;
	}

	// Token: 0x0600180E RID: 6158 RVA: 0x002CD7B4 File Offset: 0x002CB9B4
	public override AICoreActionEndStruct EndSearch()
	{
		if (!base.GClass435_0.BossShallAttack && this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("BossAt", true);
		}
		if (this.CanSearchEnemy())
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("CanSearchEn", true);
	}

	// Token: 0x0600180F RID: 6159 RVA: 0x002CD808 File Offset: 0x002CBA08
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null || (goalEnemy.IsVisible && goalEnemy.CanShoot))
		{
			this.Bool_2 = false;
			return new AICoreActionEndStruct("endHoldEnab", true);
		}
		if (base.GClass435_0.BossShallAttack)
		{
			if (!this.Bool_2)
			{
				return new AICoreActionEndStruct("endHoldEnab", true);
			}
			if (this.Float_2 < Time.time)
			{
				this.Bool_2 = false;
				return new AICoreActionEndStruct("BossAt", true);
			}
			return this.AICoreActionEndStruct_1;
		}
		else if (this.Bool_2)
		{
			if (this.Float_2 < Time.time)
			{
				this.Bool_2 = false;
				return new AICoreActionEndStruct("endHoldEnab", true);
			}
			return this.AICoreActionEndStruct_1;
		}
		else
		{
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionEndStruct("!IsInCover", true);
			}
			return this.AICoreActionEndStruct_1;
		}
	}

	// Token: 0x06001810 RID: 6160 RVA: 0x001860CE File Offset: 0x001842CE
	public void method_32()
	{
		if (base.GClass435_0 != null)
		{
			base.GClass435_0.AssaultFollowersShallAttack = true;
		}
	}

	// Token: 0x06001811 RID: 6161 RVA: 0x002CD8F0 File Offset: 0x002CBAF0
	public bool method_33()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		int num;
		return base.GClass435_0.SeenLessTimeBoss(this.BotOwner_0.Settings.FileSettings.Mind.ATTACK_ENEMY_IF_PROTECT_DELTA_LAST_TIME_SEEN) || (base.GClass435_0.SeenLessTimeFollowersSecurity(this.BotOwner_0.Settings.FileSettings.Mind.ATTACK_ENEMY_IF_PROTECT_DELTA_LAST_TIME_SEEN, out num) && num > 1) || (base.GClass435_0.AssaultFollowersShallAttack && goalEnemy != null && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_BOSS_DIST_TO_ENEMY_WANT_KILL);
	}

	// Token: 0x06001812 RID: 6162 RVA: 0x002CD9A0 File Offset: 0x002CBBA0
	public bool method_34()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy == null || goalEnemy.PersonalLastSeenTime <= 1f || Time.time - goalEnemy.PersonalLastSeenTime < 10f;
	}

	// Token: 0x06001813 RID: 6163 RVA: 0x001860E4 File Offset: 0x001842E4
	public override void Dispose()
	{
		this.BotOwner_0.ShootData.OnTriggerPressed -= this.method_32;
		base.Dispose();
	}
}
