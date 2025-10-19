using System;
using EFT;
using UnityEngine;

// Token: 0x020002FD RID: 765
public class GClass136 : GClass135
{
	// Token: 0x06001704 RID: 5892 RVA: 0x001854C9 File Offset: 0x001836C9
	public GClass136(BotOwner bot, int priority, bool tryFinGreenFirst, CoverLevel minGreenPointCoverLevel = CoverLevel.Lay, bool usePeriodForceReched = false) : base(bot, priority, tryFinGreenFirst, minGreenPointCoverLevel, usePeriodForceReched)
	{
		this.Float_7 = GClass856.Random(0f, 10f);
	}

	// Token: 0x06001705 RID: 5893 RVA: 0x002C66E8 File Offset: 0x002C48E8
	public override bool ShallUseNow()
	{
		BotsPatrolGeneratorGameEvent botPatrolGeneratorGameEvent = this.BotOwner_0.BotsController.EventsController.BotPatrolGeneratorGameEvent;
		bool flag;
		if ((!this.BotOwner_0.Memory.HaveEnemy || Time.time - this.BotOwner_0.Memory.GoalEnemy.PersonalLastSeenTime >= 20f) && !base.method_12(20f) && botPatrolGeneratorGameEvent.IsActive)
		{
			EventObject.EState state = botPatrolGeneratorGameEvent.GeneratorData.State;
			flag = (state == EventObject.EState.Running || state == EventObject.EState.Broken);
		}
		else
		{
			flag = false;
		}
		bool flag2 = flag;
		if (botPatrolGeneratorGameEvent.ConnectionGroupId > 0 && this.BotOwner_0.StartCorePoint.ConnectionGroupId != botPatrolGeneratorGameEvent.ConnectionGroupId)
		{
			return false;
		}
		if (flag2 && Time.time - this.Float_6 > 5f)
		{
			this.Float_6 = Time.time;
			if (this.BotOwner_0.StandBy.StandByType != BotStandByType.active)
			{
				this.BotOwner_0.StandBy.Activate();
			}
			if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && botPatrolGeneratorGameEvent.GeneratorData != null && !GClass136.smethod_0(this.BotOwner_0.Memory.CurCustomCoverPoint.Position, botPatrolGeneratorGameEvent.GeneratorData.transform.position, 30))
			{
				this.BotOwner_0.Memory.CurCustomCoverPoint.Spotted(5f);
			}
		}
		return this.method_17(flag2);
	}

	// Token: 0x06001706 RID: 5894 RVA: 0x002C6858 File Offset: 0x002C4A58
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal", null);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			if (this.CustomNavigationPoint_0 != null)
			{
				this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run", null);
		}
		base.method_16();
		if (this.BotOwner_0.Memory.CurCustomCoverPoint == this.CustomNavigationPoint_0 || this.CustomNavigationPoint_0 == null)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "no better", null);
		}
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
		if (this.BotOwner_0.CanSprintPlayer)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "!=", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "CntSprint", null);
	}

	// Token: 0x06001707 RID: 5895 RVA: 0x001854ED File Offset: 0x001836ED
	public override string Name()
	{
		return "GeneratorDef";
	}

	// Token: 0x06001708 RID: 5896 RVA: 0x001854F4 File Offset: 0x001836F4
	public override void OnActivate()
	{
		base.SetCorePosition(this.BotOwner_0.BotsController.EventsController.BotPatrolGeneratorGameEvent.GeneratorData.transform.position);
	}

	// Token: 0x06001709 RID: 5897 RVA: 0x00185520 File Offset: 0x00183720
	public bool method_17(bool shallUse)
	{
		if (shallUse)
		{
			if (this.Float_8 == 0f)
			{
				this.Float_8 = Time.time;
			}
			if (Time.time - this.Float_8 > this.Float_7)
			{
				return true;
			}
		}
		else
		{
			this.Float_6 = 0f;
		}
		return false;
	}

	// Token: 0x0600170A RID: 5898 RVA: 0x002C6944 File Offset: 0x002C4B44
	public static bool smethod_0(Vector3 left, Vector3 right, int radius)
	{
		return (left - right).sqrMagnitude < (float)(radius * radius);
	}

	// Token: 0x040010A3 RID: 4259
	[NonSerialized]
	public float Float_6;

	// Token: 0x040010A4 RID: 4260
	[NonSerialized]
	public float Float_7;

	// Token: 0x040010A5 RID: 4261
	[NonSerialized]
	public float Float_8;

	// Token: 0x040010A6 RID: 4262
	[NonSerialized]
	public const float Float_9 = 5f;
}
