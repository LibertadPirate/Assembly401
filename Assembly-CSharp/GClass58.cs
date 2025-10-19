using System;
using EFT;
using UnityEngine;

// Token: 0x020002EF RID: 751
public class GClass58 : GClass55
{
	// Token: 0x06001679 RID: 5753 RVA: 0x00184DE9 File Offset: 0x00182FE9
	public GClass58(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x0600167A RID: 5754 RVA: 0x002C3C28 File Offset: 0x002C1E28
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "cdg", null);
		}
		StationaryWeaponLink stationaryWeaponLink = this.BotOwner_0.WeaponManager.Stationary.CheckWantTakeStationary(this.BotOwner_0.Settings.FileSettings.Cover.STATIONARY_WEAPON_MAX_DIST_TO_USE, false, -1f, false);
		bool flag = true;
		if (stationaryWeaponLink != null && !stationaryWeaponLink.CanTakeByPrevDeath(9999f))
		{
			flag = false;
			if (Time.time - this.BotOwner_0.Memory.GoalEnemy.GroupInfo.LastShootTime < 3f || (this.BotOwner_0.Brain.LastDecision != null && this.BotOwner_0.Brain.LastDecision.Value == BotLogicDecision.runToStationary))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			stationaryWeaponLink = null;
		}
		if (stationaryWeaponLink != null)
		{
			BotLogicDecision? currentDecision = this.BotOwner_0.WeaponManager.Stationary.GetCurrentDecision();
			if (currentDecision != null)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(currentDecision.Value, "stationaryW", null);
			}
		}
		if (this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			if (this.Gclass430_0.IsHitted)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "sfp", null);
			}
			if (this.BotOwner_0.BewareGrenade.SawGrenadeSoFar(5f))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "aftGr", null);
			}
		}
		base.method_15();
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			bool flag2 = false;
			if (this.CustomNavigationPoint_0 != null)
			{
				if (!this.CustomNavigationPoint_0.CanIShootToEnemy)
				{
					flag2 = true;
				}
				else if ((this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).magnitude > 20f)
				{
					flag2 = true;
				}
			}
			if (flag2)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "doRun", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "toCvr", null);
		}
		else
		{
			if (!this.Gclass430_0.IsHitted || !this.BotOwner_0.Memory.HaveEnemy)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "holdAnw", null);
			}
			if (this.BotOwner_0.Memory.GoalEnemy.IsVisible && this.BotOwner_0.Memory.GoalEnemy.CanShoot)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "sfp", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToEnemy, "rfp", null);
		}
	}

	// Token: 0x0600167B RID: 5755 RVA: 0x00184DF3 File Offset: 0x00182FF3
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x0600167C RID: 5756 RVA: 0x00184E05 File Offset: 0x00183005
	public override string Name()
	{
		return "FBoarFght";
	}

	// Token: 0x0600167D RID: 5757 RVA: 0x00184E0C File Offset: 0x0018300C
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		return base.EndRunToEnemy();
	}

	// Token: 0x0600167E RID: 5758 RVA: 0x002C3EB0 File Offset: 0x002C20B0
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.BewareGrenade.SawGrenadeSoFar(5f))
		{
			return new AICoreActionEndStruct("saw grenade", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		if (!this.BotOwner_0.CanSprintPlayer)
		{
			return new AICoreActionEndStruct("CanSprintPl", true);
		}
		if (base.method_3())
		{
			return new AICoreActionEndStruct("StartD", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600167F RID: 5759 RVA: 0x002C3F5C File Offset: 0x002C215C
	public override void OnActivate()
	{
		if (this.Gclass430_0 == null)
		{
			if (this.BotOwner_0.BotFollower.HaveBoss)
			{
				this.method_17(this.BotOwner_0.BotFollower.BossToFollow);
			}
			else
			{
				this.BotOwner_0.BotFollower.OnBossFinded += this.method_17;
			}
		}
		base.OnActivate();
	}

	// Token: 0x06001680 RID: 5760 RVA: 0x002C3FC0 File Offset: 0x002C21C0
	public override AICoreActionEndStruct EndRunToStationary()
	{
		if (this.BotOwner_0.Memory.HaveEnemy && !this.BotOwner_0.WeaponManager.Stationary.IsEnemyAtSector(this.BotOwner_0.WeaponManager.Stationary.CurLink, this.BotOwner_0.Memory.GoalEnemy.CurrPosition))
		{
			return new AICoreActionEndStruct("notAtSector", true);
		}
		return base.EndRunToStationary();
	}

	// Token: 0x06001681 RID: 5761 RVA: 0x00184E14 File Offset: 0x00183014
	public override AICoreActionEndStruct EndSuppressStationary()
	{
		return new AICoreActionEndStruct("justEnd", true);
	}

	// Token: 0x06001682 RID: 5762 RVA: 0x002C4034 File Offset: 0x002C2234
	public override AICoreActionEndStruct EndHoldPosition()
	{
		string text;
		if (base.method_6(out text))
		{
			return new AICoreActionEndStruct("cst", true);
		}
		if (this.CustomNavigationPoint_0 != null && !this.CustomNavigationPoint_0.IsFreeById(this.BotOwner_0.Id))
		{
			this.CustomNavigationPoint_0 = null;
		}
		if (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0.CanIShootToEnemy && this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint.Id != this.CustomNavigationPoint_0.Id && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 3f && this.Gclass430_0 != null && this.Gclass430_0.CanStartMoveToAttackPoint(this.BotOwner_0))
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
			GClass430 gclass430_ = this.Gclass430_0;
			if (gclass430_ != null)
			{
				gclass430_.StartMoveToAttackPoint(this.BotOwner_0.Id);
			}
			return new AICoreActionEndStruct("betterCover", true);
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHol", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("notInCover", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("CanShoot", true);
		}
		if (this.Gclass430_0.IsHitted)
		{
			return new AICoreActionEndStruct("bossHit", true);
		}
		base.method_15();
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001683 RID: 5763 RVA: 0x00184E21 File Offset: 0x00183021
	public override AICoreActionEndStruct EndAttackMoving()
	{
		return base.EndAttackMoving();
	}

	// Token: 0x06001684 RID: 5764 RVA: 0x00184E29 File Offset: 0x00183029
	public void method_17(IBossToFollow obj)
	{
		this.BotOwner_0.BotFollower.OnBossFinded -= this.method_17;
		this.Gclass430_0 = (this.BotOwner_0.BotFollower.BossToFollow.GetBossLogic() as GClass430);
	}

	// Token: 0x06001685 RID: 5765 RVA: 0x00184E67 File Offset: 0x00183067
	public override void Dispose()
	{
		this.BotOwner_0.BotFollower.OnBossFinded -= this.method_17;
		base.Dispose();
	}

	// Token: 0x04001066 RID: 4198
	[NonSerialized]
	public GClass430 Gclass430_0;
}
