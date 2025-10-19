using System;
using EFT;
using UnityEngine;

// Token: 0x0200030A RID: 778
public class GClass86 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060017D1 RID: 6097 RVA: 0x00185E90 File Offset: 0x00184090
	public GClass86(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060017D2 RID: 6098 RVA: 0x002CBFB8 File Offset: 0x002CA1B8
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		this.BotOwner_0.DeadBodyWork.UpdateCheck();
		if (this.BotOwner_0.DeadBodyWork.ShallUse)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.deadBody, "DeadBodyWor", null);
		}
		if (this.BotOwner_0.PeaceHardAim.HaveActions())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.peaceHardAim, "PeaceHardAi", null);
		}
		if (this.BotOwner_0.PeaceLook.HaveActions())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.peaceLook, "PeaceLook", null);
		}
		if (this.BotOwner_0.SecondWeaponData.HaveActions())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.watchSecondWeapon, "Look2ndWeap", null);
		}
		this.BotOwner_0.ItemTaker.RefreshClosestItems();
		if (this.BotOwner_0.ItemTaker.HaveItemToTake())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.botTakeItem, "PlanDropIte", null);
		}
		if ((float)this.BotOwner_0.WeaponManager.Reload.BulletCount / (float)this.BotOwner_0.WeaponManager.Reload.MaxBulletCount < 0.6f && this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + 30f;
			this.BotOwner_0.WeaponManager.Reload.TryReload();
		}
		this.BotOwner_0.PatrollingData.SetTargetMoveSpeed();
		this.BotOwner_0.PatrollingData.PointChooser.ShallChangeWay(false);
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.followerPatrol, "Basic", null);
	}

	// Token: 0x060017D3 RID: 6099 RVA: 0x00185E9A File Offset: 0x0018409A
	public override string Name()
	{
		return "PatrolFollower";
	}

	// Token: 0x060017D4 RID: 6100 RVA: 0x00185EA1 File Offset: 0x001840A1
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.BotFollower.HaveBoss;
	}

	// Token: 0x060017D5 RID: 6101 RVA: 0x002CC120 File Offset: 0x002CA320
	public override AICoreActionEndStruct EndSimplePatrol()
	{
		string reason;
		if (this.method_13(out reason))
		{
			return new AICoreActionEndStruct(reason, true);
		}
		if (this.BotOwner_0.PatrollingData.Way.PatrolType == PatrolType.reserved)
		{
			return new AICoreActionEndStruct("way is alt", true);
		}
		if (this.BotOwner_0.BotFollower.HaveBoss && !this.BotOwner_0.Boss.IamBoss)
		{
			return new AICoreActionEndStruct("new boss", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060017D6 RID: 6102 RVA: 0x00185EB3 File Offset: 0x001840B3
	public override AICoreActionEndStruct EndWatchSecondWeapon()
	{
		if (this.BotOwner_0.SecondWeaponData.HaveActions())
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017D7 RID: 6103 RVA: 0x002CC19C File Offset: 0x002CA39C
	public override AICoreActionEndStruct EndAlternativePatrol()
	{
		string reason;
		if (this.method_13(out reason))
		{
			return new AICoreActionEndStruct(reason, true);
		}
		if (this.BotOwner_0.PatrollingData.Way.PatrolType == PatrolType.reserved)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("no alt way", true);
	}

	// Token: 0x060017D8 RID: 6104 RVA: 0x002CC1E8 File Offset: 0x002CA3E8
	public override AICoreActionEndStruct EndFollowerPatrolItem()
	{
		if (this.BotOwner_0.Boss.IamBoss)
		{
			return new AICoreActionEndStruct("IamBoss", true);
		}
		if (!this.BotOwner_0.BotFollower.HaveBoss)
		{
			return new AICoreActionEndStruct("no boss", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060017D9 RID: 6105 RVA: 0x00185ED4 File Offset: 0x001840D4
	public override AICoreActionEndStruct EndSearch()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017DA RID: 6106 RVA: 0x002CC238 File Offset: 0x002CA438
	public bool method_13(out string reason)
	{
		if (this.BotOwner_0.EatDrinkData.HaveActions())
		{
			reason = "eatDrink";
			return true;
		}
		if (this.BotOwner_0.FriendlyTilt.HaveActions())
		{
			reason = "FriendlyTilt";
			return true;
		}
		if (this.BotOwner_0.Gesture.HaveRequest())
		{
			reason = "Gesture";
			return true;
		}
		reason = null;
		return false;
	}

	// Token: 0x04001137 RID: 4407
	[NonSerialized]
	public float Float_3;
}
