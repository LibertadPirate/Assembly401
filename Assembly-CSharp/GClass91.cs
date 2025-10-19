using System;
using EFT;
using UnityEngine;

// Token: 0x02000315 RID: 789
public class GClass91 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001848 RID: 6216 RVA: 0x00186399 File Offset: 0x00184599
	public GClass91(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001849 RID: 6217 RVA: 0x002CE66C File Offset: 0x002CC86C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do && !this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "holdOrRun", null);
			}
			Vector3 b = this.method_13();
			Vector3 vector = this.BotOwner_0.Memory.CurCustomCoverPoint.Position - b;
			if (Mathf.Abs(vector.y) < LocalBotSettingsProviderClass.Core.MAX_Y_DIFF_TO_PROTECT && vector.sqrMagnitude < LocalBotSettingsProviderClass.Core.COVER_TOOFAR_FROM_BOSS_SQRT)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "holdFine", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "hold!Fine", null);
		}
		else
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "first aid", null);
			}
			if (base.method_12(20f))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "goforheal", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal now", null);
		}
	}

	// Token: 0x0600184A RID: 6218 RVA: 0x001863A3 File Offset: 0x001845A3
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		data.CenterPos = this.method_13();
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x0600184B RID: 6219 RVA: 0x001863BA File Offset: 0x001845BA
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveGoal && this.BotOwner_0.BotFollower.HaveBoss;
	}

	// Token: 0x0600184C RID: 6220 RVA: 0x001863E0 File Offset: 0x001845E0
	public override string Name()
	{
		return "HoldNearBoss";
	}

	// Token: 0x0600184D RID: 6221 RVA: 0x002CE784 File Offset: 0x002CC984
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionEndStruct("IsInCover", true);
			}
		}
		else
		{
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return new AICoreActionEndStruct("CanShoot", true);
			}
			if (goalEnemy.IsVisible && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Cover.END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE)
			{
				return new AICoreActionEndStruct("IFENEMYCLOS", true);
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600184E RID: 6222 RVA: 0x002CE81C File Offset: 0x002CCA1C
	public Vector3 method_13()
	{
		if (this.BotOwner_0.Boss.IamBoss)
		{
			return this.BotOwner_0.Position;
		}
		IBossToFollow bossToFollow = this.BotOwner_0.BotFollower.BossToFollow;
		if (bossToFollow == null)
		{
			return this.BotOwner_0.Position;
		}
		return bossToFollow.PositionIfInCover;
	}
}
