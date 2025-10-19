using System;
using EFT;
using UnityEngine;

// Token: 0x02000355 RID: 853
public class GClass151 : GClass150
{
	// Token: 0x06001B49 RID: 6985 RVA: 0x00188E8B File Offset: 0x0018708B
	public GClass151(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001B4A RID: 6986 RVA: 0x00188E95 File Offset: 0x00187095
	public override void OnActivate()
	{
		this.BotOwner_0.GetPlayer.BeingHitAction += this.method_15;
		base.OnActivate();
	}

	// Token: 0x06001B4B RID: 6987 RVA: 0x00188EB9 File Offset: 0x001870B9
	public void SetInside(bool isInside)
	{
		this.Bool_5 = isInside;
	}

	// Token: 0x06001B4C RID: 6988 RVA: 0x002DE044 File Offset: 0x002DC244
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.GrenadeSuicide.Stay)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "Stay", null);
		}
		if (this.method_13())
		{
			this.Bool_4 = true;
		}
		if (this.Bool_4)
		{
			this.Float_4 = Time.time + 5f;
			this.Bool_4 = false;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.grenadeSuicide, "_doGrenade", null);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "last", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "last", null);
	}

	// Token: 0x06001B4D RID: 6989 RVA: 0x00188EC2 File Offset: 0x001870C2
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.Boss.Followers.Count <= 0;
	}

	// Token: 0x06001B4E RID: 6990 RVA: 0x00188EF3 File Offset: 0x001870F3
	public override string Name()
	{
		return "GrenSuicide";
	}

	// Token: 0x06001B4F RID: 6991 RVA: 0x002DE0D8 File Offset: 0x002DC2D8
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.method_13())
		{
			this.Bool_4 = true;
		}
		if (this.Bool_4)
		{
			return new AICoreActionEndStruct("_doGrenade", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("!IsInCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001B50 RID: 6992 RVA: 0x00188EFA File Offset: 0x001870FA
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		if (this.BotOwner_0.GrenadeSuicide.Stay)
		{
			return this.AICoreActionEndStruct_1;
		}
		return base.EndShootFromPlace();
	}

	// Token: 0x06001B51 RID: 6993 RVA: 0x002DE140 File Offset: 0x002DC340
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.GrenadeSuicide.Stay)
		{
			return new AICoreActionEndStruct("Stay", true);
		}
		if (this.Bool_4 && this.method_14())
		{
			return new AICoreActionEndStruct("CanDoSuicid", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x06001B52 RID: 6994 RVA: 0x002DE190 File Offset: 0x002DC390
	public bool method_13()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return false;
		}
		if (goalEnemy.Distance < 10f && this.method_14())
		{
			if (!this.Bool_5)
			{
				return true;
			}
			if (Mathf.Abs(goalEnemy.CurrPosition.y - this.BotOwner_0.Position.y) < 1f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001B53 RID: 6995 RVA: 0x00188F1B File Offset: 0x0018711B
	public bool method_14()
	{
		return this.Float_4 < Time.time;
	}

	// Token: 0x06001B54 RID: 6996 RVA: 0x00188F2A File Offset: 0x0018712A
	public void method_15(DamageInfoStruct arg1, EBodyPart arg2, float arg3)
	{
		if (this.BotOwner_0.Memory.IsInCover || Time.time - this.BotOwner_0.Memory.BotCurrentCoverInfo.LeaveCoverTime < 0.5f)
		{
			this.Bool_4 = true;
		}
	}

	// Token: 0x06001B55 RID: 6997 RVA: 0x00188F67 File Offset: 0x00187167
	public override void Dispose()
	{
		this.BotOwner_0.GetPlayer.BeingHitAction -= this.method_15;
		base.Dispose();
	}

	// Token: 0x040012BF RID: 4799
	[NonSerialized]
	public const float Float_3 = 10f;

	// Token: 0x040012C0 RID: 4800
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040012C1 RID: 4801
	[NonSerialized]
	public float Float_4;

	// Token: 0x040012C2 RID: 4802
	[NonSerialized]
	public bool Bool_5;
}
