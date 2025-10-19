using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020002F9 RID: 761
public class GClass72 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060016E1 RID: 5857 RVA: 0x0018531C File Offset: 0x0018351C
	public GClass72(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060016E2 RID: 5858 RVA: 0x002C5EC4 File Offset: 0x002C40C4
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Memory.HaveEnemy && !this.BotOwner_0.Memory.GoalEnemy.IsVisible)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "FindE", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.followPlayer, "follow", null);
	}

	// Token: 0x060016E3 RID: 5859 RVA: 0x00185331 File Offset: 0x00183531
	public override void OnActivate()
	{
		Singleton<BotEventHandler>.Instance.OnFlareDelegate += this.method_13;
		base.OnActivate();
	}

	// Token: 0x060016E4 RID: 5860 RVA: 0x002C5F14 File Offset: 0x002C4114
	public void method_13(IPlayer player, Vector3 position, AmmoTemplate ammoTemplate)
	{
		if (this.BotOwner_0.PlayerFollowData.HaveFound)
		{
			return;
		}
		if (player.IsAI)
		{
			return;
		}
		if (player.Id == this.BotOwner_0.AIData.Player.Id)
		{
			return;
		}
		if (ammoTemplate.ContainsType(FlareEventType.AIFollowEvent) && (player.Position - this.BotOwner_0.Position).sqrMagnitude < this.Float_3)
		{
			this.BotOwner_0.PlayerFollowData.SetToFollow(player);
		}
	}

	// Token: 0x060016E5 RID: 5861 RVA: 0x0018534F File Offset: 0x0018354F
	public override void Dispose()
	{
		Singleton<BotEventHandler>.Instance.OnFlareDelegate -= this.method_13;
		base.Dispose();
	}

	// Token: 0x060016E6 RID: 5862 RVA: 0x0018536D File Offset: 0x0018356D
	public override AICoreActionEndStruct EndPlayerFollow()
	{
		if (this.BotOwner_0.Memory.HaveEnemy && !this.BotOwner_0.Memory.GoalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("needAttack", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060016E7 RID: 5863 RVA: 0x001853AA File Offset: 0x001835AA
	public override AICoreActionEndStruct EndHoldPosition()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016E8 RID: 5864 RVA: 0x001853B2 File Offset: 0x001835B2
	public override AICoreActionEndStruct EndAttackMoving()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016E9 RID: 5865 RVA: 0x002C5F9C File Offset: 0x002C419C
	public override bool ShallUseNow()
	{
		if (!this.BotOwner_0.PlayerFollowData.HaveFound)
		{
			return false;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return (goalEnemy == null || Time.time - goalEnemy.PersonalLastSeenTime >= 20f) && this.BotOwner_0.PlayerFollowData.HaveToFollow && this.BotOwner_0.PlayerFollowData.IsEnoughtDist();
	}

	// Token: 0x060016EA RID: 5866 RVA: 0x001853BA File Offset: 0x001835BA
	public override string Name()
	{
		return "Follow Player";
	}

	// Token: 0x0400109A RID: 4250
	[NonSerialized]
	public float Float_3 = 40000f;
}
