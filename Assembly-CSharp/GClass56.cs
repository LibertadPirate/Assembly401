using System;
using EFT;
using UnityEngine;

// Token: 0x020002E8 RID: 744
public class GClass56 : GClass55
{
	// Token: 0x06001644 RID: 5700 RVA: 0x00184AF6 File Offset: 0x00182CF6
	public GClass56(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001645 RID: 5701 RVA: 0x002C2CDC File Offset: 0x002C0EDC
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMovingWithSuppress, "toCvr", null);
		}
		if (this.method_19())
		{
			this.Float_8 = Time.time;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressFire, "supp", null);
		}
		this.HoldFor(10f);
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "holdAnw", null);
	}

	// Token: 0x06001646 RID: 5702 RVA: 0x00184B00 File Offset: 0x00182D00
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x06001647 RID: 5703 RVA: 0x00184B12 File Offset: 0x00182D12
	public override string Name()
	{
		return "BossBoarFight";
	}

	// Token: 0x06001648 RID: 5704 RVA: 0x00184B19 File Offset: 0x00182D19
	public override void OnActivate()
	{
		this.BotOwner_0.ShootData.OnTriggerPressed += this.method_18;
		this.BotOwner_0.BotPersonalStats.OnHitTarget += this.method_17;
		base.OnActivate();
	}

	// Token: 0x06001649 RID: 5705 RVA: 0x002C2D5C File Offset: 0x002C0F5C
	public override void ManualUpdate()
	{
		if (this.Float_7 < Time.time)
		{
			return;
		}
		if (this.Float_5 - this.Float_6 > 5f && this.BotOwner_0.Memory.IsInCover && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 5f)
		{
			this.Float_7 = Time.time + 10f;
			this.BotOwner_0.Memory.Spotted(false, null, null);
		}
		base.ManualUpdate();
	}

	// Token: 0x0600164A RID: 5706 RVA: 0x00184B59 File Offset: 0x00182D59
	public override AICoreActionEndStruct EndSuppressFire()
	{
		if (Time.time - this.Float_8 > 4f)
		{
			return new AICoreActionEndStruct("stopSp", true);
		}
		return base.EndSuppressFire();
	}

	// Token: 0x0600164B RID: 5707 RVA: 0x002C2DF4 File Offset: 0x002C0FF4
	public override AICoreActionEndStruct EndHoldPosition()
	{
		string text;
		if (base.method_6(out text))
		{
			return new AICoreActionEndStruct("cst", true);
		}
		if (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0.CanIShootToEnemy && this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint.Id != this.CustomNavigationPoint_0.Id && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 3f && this.method_20())
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
			return new AICoreActionEndStruct("betterCover", true);
		}
		if (this.method_19())
		{
			return new AICoreActionEndStruct("canSupp", true);
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHol", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (this.BotOwner_0.Memory.HaveEnemy)
		{
			if (Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 3f && this.method_20())
			{
				this.BotOwner_0.Memory.Spotted(false, null, null);
				return new AICoreActionEndStruct("haveDelta", true);
			}
			if (this.BotOwner_0.Memory.GoalEnemy.IsVisible && this.BotOwner_0.Memory.GoalEnemy.CanShoot)
			{
				return new AICoreActionEndStruct("haveEnemy", true);
			}
		}
		base.method_15();
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600164C RID: 5708 RVA: 0x00184B80 File Offset: 0x00182D80
	public void method_17(IPlayer arg1, DamageInfoStruct arg2, EBodyPart arg3)
	{
		this.Float_5 = Time.time;
	}

	// Token: 0x0600164D RID: 5709 RVA: 0x00184B8D File Offset: 0x00182D8D
	public void method_18()
	{
		this.Float_6 = Time.time;
	}

	// Token: 0x0600164E RID: 5710 RVA: 0x002C2FD4 File Offset: 0x002C11D4
	public bool method_19()
	{
		if (Time.time - this.BotOwner_0.Memory.GoalEnemy.TimeLastSeen > 20f)
		{
			return false;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy.HaveSeenPersonal && Time.time - this.Float_8 > 10f && goalEnemy.Distance < 100f;
	}

	// Token: 0x0600164F RID: 5711 RVA: 0x002C3040 File Offset: 0x002C1240
	public bool method_20()
	{
		float num = Time.time - this.BotOwner_0.Memory.GoalEnemy.TimeLastSeen;
		return (this.BotOwner_0.Memory.GoalEnemy.Distance < 15f && num > 3f && num < 15f) || Time.time - this.BotOwner_0.Memory.LastTimeHit < 10f;
	}

	// Token: 0x06001650 RID: 5712 RVA: 0x00184B9A File Offset: 0x00182D9A
	public override void Dispose()
	{
		this.BotOwner_0.ShootData.OnTriggerPressed -= this.method_18;
		this.BotOwner_0.BotPersonalStats.OnHitTarget -= this.method_17;
		base.Dispose();
	}

	// Token: 0x04001057 RID: 4183
	public const float CAN_SPRESS_DELTA_SEEN = 20f;

	// Token: 0x04001058 RID: 4184
	public const float DIST_BOSS_CAN_ATTACK = 15f;

	// Token: 0x04001059 RID: 4185
	public const float SUPPRESS_PERIOD = 10f;

	// Token: 0x0400105A RID: 4186
	[NonSerialized]
	public const float Float_4 = 5f;

	// Token: 0x0400105B RID: 4187
	[NonSerialized]
	public float Float_5;

	// Token: 0x0400105C RID: 4188
	[NonSerialized]
	public float Float_6;

	// Token: 0x0400105D RID: 4189
	[NonSerialized]
	public float Float_7;

	// Token: 0x0400105E RID: 4190
	[NonSerialized]
	public float Float_8;
}
