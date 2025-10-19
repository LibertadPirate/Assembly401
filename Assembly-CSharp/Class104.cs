using System;
using EFT;
using UnityEngine;

// Token: 0x0200034C RID: 844
public class Class104 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001ACD RID: 6861 RVA: 0x001887EC File Offset: 0x001869EC
	public Class104(BotOwner bot, int priority, bool withSearch) : base(bot, priority)
	{
		this.Bool_4 = withSearch;
		this.BotOwner_0.Memory.GoalTarget.OnGoalTargetChange += this.method_13;
	}

	// Token: 0x06001ACE RID: 6862 RVA: 0x0018881E File Offset: 0x00186A1E
	public void method_13(PlaceForCheck p1, PlaceForCheck p2)
	{
		this.Float_4 = float.MaxValue;
	}

	// Token: 0x06001ACF RID: 6863 RVA: 0x0018882B File Offset: 0x00186A2B
	public override string Name()
	{
		return "PmcPveTarget";
	}

	// Token: 0x06001AD0 RID: 6864 RVA: 0x002DABC0 File Offset: 0x002D8DC0
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do && !this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			if (this.method_14())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.search, "search1", null);
			}
			float num = UnityEngine.Random.Range(30f, 150f);
			this.Float_4 = Time.time + num - 0.1f;
			this.HoldFor(num);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "HoldOrCover", null);
		}
		else
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "first aid", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "goforheal", null);
		}
	}

	// Token: 0x06001AD1 RID: 6865 RVA: 0x002DAC80 File Offset: 0x002D8E80
	public override bool ShallUseNow()
	{
		return (this.BotOwner_0.Memory.GoalTarget.HaveMainTarget() && this.BotOwner_0.Memory.GoalTarget.IsDanger && this.BotOwner_0.Memory.GoalTarget.Position != null && this.BotOwner_0.Memory.GoalTarget.Position.Value.SqrDistance(this.BotOwner_0.Position) < 40000f && Time.time < this.Float_4) || Time.time > this.Float_4 + 160f;
	}

	// Token: 0x06001AD2 RID: 6866 RVA: 0x00188832 File Offset: 0x00186A32
	public override AICoreActionEndStruct EndHeal()
	{
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionEndStruct("EndHeal", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001AD3 RID: 6867 RVA: 0x0018885D File Offset: 0x00186A5D
	public override AICoreActionEndStruct EndSearch()
	{
		if (this.method_14())
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("!Searc", true);
	}

	// Token: 0x06001AD4 RID: 6868 RVA: 0x00188879 File Offset: 0x00186A79
	public override AICoreActionEndStruct EndAxeTarget()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001AD5 RID: 6869 RVA: 0x00188881 File Offset: 0x00186A81
	public override AICoreActionEndStruct EndShootToSmoke()
	{
		if (!this.BotOwner_0.SmokeGrenade.ShallShoot())
		{
			return new AICoreActionEndStruct("EndShootSmo", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001AD6 RID: 6870 RVA: 0x001888A7 File Offset: 0x00186AA7
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001AD7 RID: 6871 RVA: 0x002DAD30 File Offset: 0x002D8F30
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do || this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			return new AICoreActionEndStruct("FirstAid", true);
		}
		if (this.method_14())
		{
			return new AICoreActionEndStruct("Search", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("!Cover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001AD8 RID: 6872 RVA: 0x001888CD File Offset: 0x00186ACD
	public override AICoreActionEndStruct EndGoToLootPointNode()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001AD9 RID: 6873 RVA: 0x002DADB0 File Offset: 0x002D8FB0
	public bool method_14()
	{
		return this.Bool_4 && (this.BotOwner_0.Memory.AttackImmediately || this.BotOwner_0.Memory.LastEnemy == null || (Time.time - this.BotOwner_0.Memory.LastEnemy.TimeLastSeen >= this.BotOwner_0.Settings.FileSettings.Cover.TIME_TO_MOVE_TO_COVER && !this.BotOwner_0.BotsGroup.IsLastPositionOld));
	}

	// Token: 0x04001264 RID: 4708
	[NonSerialized]
	public const float Float_3 = 40000f;

	// Token: 0x04001265 RID: 4709
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001266 RID: 4710
	[NonSerialized]
	public float Float_4;
}
