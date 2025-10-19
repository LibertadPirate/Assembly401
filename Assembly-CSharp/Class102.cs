using System;
using EFT;
using UnityEngine;

// Token: 0x02000321 RID: 801
public class Class102 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060018B0 RID: 6320 RVA: 0x00186710 File Offset: 0x00184910
	public Class102(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060018B1 RID: 6321 RVA: 0x00186725 File Offset: 0x00184925
	public override string Name()
	{
		return "InfectedWait";
	}

	// Token: 0x060018B2 RID: 6322 RVA: 0x002D0238 File Offset: 0x002CE438
	public override void ManualUpdate()
	{
		base.ManualUpdate();
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + GClass856.Random(1f, 3f);
			this.BotOwner_0.BotTalk.Say(EPhraseTrigger.OnEnemyConversation, false, null);
		}
	}

	// Token: 0x060018B3 RID: 6323 RVA: 0x002D0290 File Offset: 0x002CE490
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.Bool_4)
		{
			Vector3 vector = this.BotOwner_0.Memory.GoalEnemy.CurrPosition + GClass856.RandomHorizontal(5f, 9f);
			CustomNavigationPoint customNavigationPoint = this.BotOwner_0.Covers.FindClosestPoint(vector, 1f, vector, true, null, false);
			if (customNavigationPoint != null)
			{
				this.Bool_4 = !this.Bool_4;
				this.BotOwner_0.GoToSomePointData.SetPoint(customNavigationPoint.BasePosition);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "36nma", null);
			}
		}
		this.Bool_4 = !this.Bool_4;
		this.BotOwner_0.GetPlayer.TriggerZombieLost();
		this.HoldFor(GClass856.Random(3f, 8f));
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "y46y3", null);
	}

	// Token: 0x060018B4 RID: 6324 RVA: 0x0018672C File Offset: 0x0018492C
	public override bool ShallUseNow()
	{
		return false;
	}

	// Token: 0x060018B5 RID: 6325 RVA: 0x0018672F File Offset: 0x0018492F
	public override AICoreActionEndStruct EndSearch()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060018B6 RID: 6326 RVA: 0x00186737 File Offset: 0x00184937
	public override AICoreActionEndStruct EndGoToPoint()
	{
		if (this.BotOwner_0.GoToSomePointData.IsCome())
		{
			return new AICoreActionEndStruct("Come", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060018B7 RID: 6327 RVA: 0x002D0364 File Offset: 0x002CE564
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (base.method_12(10f))
		{
			return new AICoreActionEndStruct("hit", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			if (Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 10f)
			{
				this.BotOwner_0.Memory.Spotted(false, null, new float?(5f));
				return new AICoreActionEndStruct("ct1", true);
			}
			return this.AICoreActionEndStruct_1;
		}
		else
		{
			if (!this.Bool_2)
			{
				return this.AICoreActionEndStruct;
			}
			if (this.Float_2 < Time.time)
			{
				this.Bool_2 = false;
				return this.AICoreActionEndStruct;
			}
			return this.AICoreActionEndStruct_1;
		}
	}

	// Token: 0x060018B8 RID: 6328 RVA: 0x0018675D File Offset: 0x0018495D
	public override void Dispose()
	{
		base.Dispose();
	}

	// Token: 0x04001180 RID: 4480
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001181 RID: 4481
	[NonSerialized]
	public float Float_3;

	// Token: 0x04001182 RID: 4482
	[NonSerialized]
	public float Float_4 = 20f;
}
