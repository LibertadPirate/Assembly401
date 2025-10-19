using System;
using EFT;
using UnityEngine;

// Token: 0x02000337 RID: 823
public class GClass40 : GClass38
{
	// Token: 0x170004BC RID: 1212
	// (get) Token: 0x060019B6 RID: 6582 RVA: 0x00187532 File Offset: 0x00185732
	public bool Boolean_0
	{
		get
		{
			return this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.IsVisible;
		}
	}

	// Token: 0x060019B7 RID: 6583 RVA: 0x00187562 File Offset: 0x00185762
	public GClass40(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060019B8 RID: 6584 RVA: 0x0018756C File Offset: 0x0018576C
	public override AICoreActionEndStruct EndHoldPosition()
	{
		this.Gclass25_0.Update();
		if (this.Bool_4)
		{
			return this.AICoreActionEndStruct_1;
		}
		return base.EndHoldPosition();
	}

	// Token: 0x060019B9 RID: 6585 RVA: 0x002D50C0 File Offset: 0x002D32C0
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		this.Gclass25_0.Update();
		if (this.Bool_4)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "toofar", null);
		}
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "StartD", null);
		}
		if (this.Boolean_0)
		{
			if (this.BotOwner_0.BotLay.CanShootPos(this.BotOwner_0.Memory.GoalEnemy, true, false))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.lay, "inCov", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "inPlc", null);
		}
		else
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.lay, "inCov", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run", null);
		}
	}

	// Token: 0x060019BA RID: 6586 RVA: 0x0018758E File Offset: 0x0018578E
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x060019BB RID: 6587 RVA: 0x001875A0 File Offset: 0x001857A0
	public override string Name()
	{
		return "MarksmanEnemy";
	}

	// Token: 0x060019BC RID: 6588 RVA: 0x001875A7 File Offset: 0x001857A7
	public override AICoreActionEndStruct EndDogFight()
	{
		return base.EndDogFight();
	}

	// Token: 0x060019BD RID: 6589 RVA: 0x002D5180 File Offset: 0x002D3380
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		if (this.BotOwner_0.DogFight.ShallStartCauseHavePlace())
		{
			return new AICoreActionEndStruct("StartDF", true);
		}
		if (!this.Boolean_0)
		{
			return new AICoreActionEndStruct("noVision", true);
		}
		if (base.method_12(5f))
		{
			return new AICoreActionEndStruct("getHit", true);
		}
		if (this.Float_4 < Time.time)
		{
			this.Float_4 = Time.time + 3f;
			if (this.BotOwner_0.BotLay.CanShootPos(this.BotOwner_0.Memory.GoalEnemy, true, false))
			{
				return new AICoreActionEndStruct("canLay", true);
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060019BE RID: 6590 RVA: 0x001875AF File Offset: 0x001857AF
	public override AICoreActionEndStruct EndRunToCover()
	{
		return base.EndRunToCover();
	}

	// Token: 0x060019BF RID: 6591 RVA: 0x002D522C File Offset: 0x002D342C
	public override AICoreActionEndStruct EndLayNode()
	{
		if (this.BotOwner_0.Memory.GoalEnemy.Distance < 5f)
		{
			return new AICoreActionEndStruct("tooClose", true);
		}
		if (this.BotOwner_0.DogFight.ShallStartCauseHavePlace())
		{
			return new AICoreActionEndStruct("StartDF", true);
		}
		if (base.method_12(5f) && !this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("getHitLay", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x040011E5 RID: 4581
	[NonSerialized]
	public float Float_4;
}
