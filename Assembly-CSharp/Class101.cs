using System;
using EFT;
using UnityEngine;

// Token: 0x02000320 RID: 800
public class Class101 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060018A2 RID: 6306 RVA: 0x002CFBC4 File Offset: 0x002CDDC4
	public Class101(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotOwner_0.Memory.GoalTarget.OnGoalTargetChange += this.method_14;
		this.BotOwner_0.Memory.GoalTarget.OnZeroGoalSetted += this.method_13;
	}

	// Token: 0x060018A3 RID: 6307 RVA: 0x002CFC28 File Offset: 0x002CDE28
	public void method_13()
	{
		if (this.BotOwner_0.Memory.GoalTarget.HaveMainTarget() && !this.BotOwner_0.Memory.HaveEnemy)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.BotCurrentCoverInfo.Spotted();
		}
	}

	// Token: 0x060018A4 RID: 6308 RVA: 0x002CFC98 File Offset: 0x002CDE98
	public void method_14(PlaceForCheck prev, PlaceForCheck next)
	{
		this.Float_4 = Time.time;
		if (prev == null && next != null && this.BotOwner_0.Memory.GoalTarget.HaveMainTarget() && !this.BotOwner_0.Memory.HaveEnemy)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.BotCurrentCoverInfo.Spotted();
		}
		if (this.BotOwner_0.Memory.GoalTarget.Position != null)
		{
			this.BotOwner_0.Mover.GoToPoint(this.BotOwner_0.Memory.GoalTarget.Position.Value, false, 1f, false, true, false, false);
		}
	}

	// Token: 0x060018A5 RID: 6309 RVA: 0x001866F9 File Offset: 0x001848F9
	public override string Name()
	{
		return "InfectedTarget";
	}

	// Token: 0x060018A6 RID: 6310 RVA: 0x002CFD70 File Offset: 0x002CDF70
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.method_16() && this.BotOwner_0.Memory.GoalTarget.Position != null)
		{
			this.BotOwner_0.GoToSomePointData.SetPoint(this.BotOwner_0.Memory.GoalTarget.Position.Value);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "search1", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "hoc", null);
	}

	// Token: 0x060018A7 RID: 6311 RVA: 0x002CFDF8 File Offset: 0x002CDFF8
	public bool method_15()
	{
		return this.BotOwner_0.Memory.GoalTarget.HaveZeroTarget() || (this.BotOwner_0.Memory.GoalTarget.HavePlaceTarget() && this.BotOwner_0.Memory.GoalTarget.Type == PlaceForCheckType.danger && (double)Time.time - this.BotOwner_0.Memory.GoalTarget.CreatedTime < 15.0);
	}

	// Token: 0x060018A8 RID: 6312 RVA: 0x002CFE78 File Offset: 0x002CE078
	public override bool ShallUseNow()
	{
		if (!this.BotOwner_0.Memory.GoalTarget.HaveMainTarget() && this.Gclass674_0 != null && !this.Gclass674_0.Disposed)
		{
			this.BotOwner_0.BotsGroup.AddPointToSearch(this.Gclass674_0.TargetLastSeenPosition, 1000f, this.BotOwner_0, true, true);
		}
		if (this.BotOwner_0.Memory.GoalTarget.HaveMainTarget())
		{
			float targetPointSearchRadiusLimit = this.BotOwner_0.BotsController.EventsController.BotHalloweenWithZombies.TargetPointSearchRadiusLimit;
			return this.BotOwner_0.Memory.GoalTarget.Position == null || this.BotOwner_0.Memory.GoalTarget.Position.Value.SqrDistance(this.BotOwner_0.Position) < targetPointSearchRadiusLimit * targetPointSearchRadiusLimit;
		}
		return false;
	}

	// Token: 0x060018A9 RID: 6313 RVA: 0x00186700 File Offset: 0x00184900
	public override AICoreActionEndStruct EndSearch()
	{
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060018AA RID: 6314 RVA: 0x002CFF64 File Offset: 0x002CE164
	public override AICoreActionEndStruct EndGoToPoint()
	{
		if (this.BotOwner_0.Memory.GoalTarget != null && this.BotOwner_0.Memory.GoalTarget.Position != null && (this.BotOwner_0.Memory.GoalTarget.Position.Value - this.BotOwner_0.Position).sqrMagnitude < 16f)
		{
			this.BotOwner_0.BotsGroup.PointChecked(this.BotOwner_0.Memory.GoalTarget.GoalTarget);
		}
		if (this.method_16())
		{
			return this.AICoreActionEndStruct_1;
		}
		return base.EndGoToPoint();
	}

	// Token: 0x060018AB RID: 6315 RVA: 0x002D001C File Offset: 0x002CE21C
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (base.method_12(10f) && !this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("hit&noCover", true);
		}
		if (this.method_15())
		{
			return new AICoreActionEndStruct("PlaceCreatRecently", true);
		}
		if (Time.time < this.Float_4 + 1f)
		{
			return new AICoreActionEndStruct("GoalTargetChange", true);
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("CauseTime", true);
		}
		if (this.BotOwner_0.EnemiesController.HavePursuitableEnemy && !this.Bool_2)
		{
			return new AICoreActionEndStruct("HavePursuit", true);
		}
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do || this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			return new AICoreActionEndStruct("FirstAid", true);
		}
		if (this.method_16())
		{
			return new AICoreActionEndStruct("Search", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060018AC RID: 6316 RVA: 0x00186708 File Offset: 0x00184908
	public override AICoreActionEndStruct EndAttackMoving()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060018AD RID: 6317 RVA: 0x002D0118 File Offset: 0x002CE318
	public void SetActivePursuit(GClass674 activePursuit)
	{
		if (this.Gclass674_0 != null && this.Gclass674_0.Disposed)
		{
			this.Gclass674_0 = null;
		}
		if (this.Gclass674_0 != null && !this.Gclass674_0.Disposed && this.Gclass674_0.TargetAllowToSpawnCrowd && activePursuit != null && !activePursuit.Disposed && !activePursuit.TargetAllowToSpawnCrowd)
		{
			return;
		}
		this.Gclass674_0 = activePursuit;
	}

	// Token: 0x060018AE RID: 6318 RVA: 0x002D0180 File Offset: 0x002CE380
	public bool method_16()
	{
		return !this.BotOwner_0.Memory.GoalTarget.HaveZeroTarget() || this.BotOwner_0.Memory.GoalTarget.HavePlaceTarget() || this.BotOwner_0.Memory.GoalTarget.Position != null;
	}

	// Token: 0x060018AF RID: 6319 RVA: 0x002D01E0 File Offset: 0x002CE3E0
	public override void Dispose()
	{
		this.BotOwner_0.Memory.GoalTarget.OnZeroGoalSetted -= this.method_13;
		this.BotOwner_0.Memory.GoalTarget.OnGoalTargetChange -= this.method_14;
		base.Dispose();
	}

	// Token: 0x0400117C RID: 4476
	[NonSerialized]
	public const float Float_3 = 3f;

	// Token: 0x0400117D RID: 4477
	[NonSerialized]
	public Vector3 Vector3_0 = Vector3.zero;

	// Token: 0x0400117E RID: 4478
	[NonSerialized]
	public float Float_4;

	// Token: 0x0400117F RID: 4479
	[NonSerialized]
	public GClass674 Gclass674_0;
}
