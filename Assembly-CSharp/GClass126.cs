using System;
using EFT;
using UnityEngine;

// Token: 0x0200033D RID: 829
public class GClass126 : GClass125
{
	// Token: 0x060019E5 RID: 6629 RVA: 0x00187872 File Offset: 0x00185A72
	public GClass126(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060019E6 RID: 6630 RVA: 0x002D56F0 File Offset: 0x002D38F0
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			base.method_14();
			return aicoreActionResultStruct.Value;
		}
		if (base.method_15())
		{
			base.method_14();
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "ht09", null);
		}
		if (this.BotOwner_0.Memory.GoalEnemy.IsVisible)
		{
			base.method_14();
			return this.method_16("uk87");
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			this.HoldFor(10f);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hf10", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "atk53", null);
	}

	// Token: 0x060019E7 RID: 6631 RVA: 0x002D5798 File Offset: 0x002D3998
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHol", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (goalEnemy != null)
		{
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return new AICoreActionEndStruct("CanShoot", true);
			}
			if (goalEnemy.IsVisible && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Cover.END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE)
			{
				return new AICoreActionEndStruct("CLOSEANDVIS", true);
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060019E8 RID: 6632 RVA: 0x0018787C File Offset: 0x00185A7C
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_16(string info)
	{
		if (this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, info, null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, info, null);
	}

	// Token: 0x060019E9 RID: 6633 RVA: 0x002D5844 File Offset: 0x002D3A44
	public override AICoreActionEndStruct EndDogFight()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		if (!goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("!visible", true);
		}
		if (goalEnemy.VisibleType == EEnemyPartVisibleType.Visible)
		{
			return this.AICoreActionEndStruct_1;
		}
		if (Time.time - goalEnemy.LastChangeVisionTypeTime < 1f)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("!enemy.V", true);
	}

	// Token: 0x060019EA RID: 6634 RVA: 0x002D58BC File Offset: 0x002D3ABC
	public override bool ShallUseNow()
	{
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			return false;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (Time.time - this.BotOwner_0.Memory.LastTimeHit < 40f)
		{
			return true;
		}
		if (this.Float_4 > Time.time && Time.time - goalEnemy.PersonalLastSeenTime < 40f)
		{
			this.Float_4 = Time.time + 10f;
			return true;
		}
		if (goalEnemy.Distance < 200f && goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			this.Float_4 = Time.time + 10f;
			return true;
		}
		return !this.BotOwner_0.MinesData.HaveAtCache() && this.Float_4 > Time.time;
	}

	// Token: 0x060019EB RID: 6635 RVA: 0x001878A7 File Offset: 0x00185AA7
	public override string Name()
	{
		return "PrtFight";
	}

	// Token: 0x040011F2 RID: 4594
	[NonSerialized]
	public float Float_4;

	// Token: 0x040011F3 RID: 4595
	[NonSerialized]
	public const float Float_5 = 200f;
}
