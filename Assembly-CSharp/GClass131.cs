using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000343 RID: 835
public class GClass131 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001A33 RID: 6707 RVA: 0x002D7704 File Offset: 0x002D5904
	public GClass131(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass453_0 = new GClass453<GClass442>(this.BotOwner_0);
		this.BotOwner_0.MinesData.OnMinesStartCache += this.method_15;
		this.BotOwner_0.MinesData.OnMinesCacheCompleted += this.method_14;
	}

	// Token: 0x06001A34 RID: 6708 RVA: 0x00187E0D File Offset: 0x0018600D
	public override void Dispose()
	{
		this.BotOwner_0.MinesData.OnMinesStartCache -= this.method_15;
		this.BotOwner_0.MinesData.OnMinesCacheCompleted -= this.method_14;
		base.Dispose();
	}

	// Token: 0x06001A35 RID: 6709 RVA: 0x002D7764 File Offset: 0x002D5964
	public override AICoreActionEndStruct EndMoveStealthy()
	{
		if (this.CustomNavigationPoint_0 != null && (this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).sqrMagnitude < 1f)
		{
			return new AICoreActionEndStruct("cclt", true);
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A36 RID: 6710 RVA: 0x002D77B8 File Offset: 0x002D59B8
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		if (this.CustomNavigationPoint_0 != null && (this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).sqrMagnitude < 1f)
		{
			return new AICoreActionEndStruct("hloeq1", true);
		}
		return base.EndGoToCoverPoint();
	}

	// Token: 0x06001A37 RID: 6711 RVA: 0x002D780C File Offset: 0x002D5A0C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do && this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal", null);
		}
		this.method_13();
		if (!this.BotOwner_0.Memory.IsInCover && this.CustomNavigationPoint_0 != null)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.SetCoverPoints(this.CustomNavigationPoint_0, "");
			if (goalEnemy.Distance <= 50f)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.moveStealthy, "moveTl", null);
			}
			this.Bool_5 = !this.Bool_5;
			if (this.Bool_5)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.moveStealthy, "jh77", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "mk89", null);
		}
		else
		{
			if (goalEnemy.CanShoot && goalEnemy.IsVisible)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "gg", null);
			}
			float num = this.BotOwner_0.SuppressShoot.DeltaLastSupperss();
			this.BotOwner_0.BotTalk.Say(EPhraseTrigger.Toxic, true, null);
			if (num > 61f)
			{
				this.BotOwner_0.SuppressShoot.Init(goalEnemy, null);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressFire, "spr", null);
			}
			this.HoldFor(61f);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hld", null);
		}
	}

	// Token: 0x06001A38 RID: 6712 RVA: 0x002D799C File Offset: 0x002D5B9C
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
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("CanShoot", true);
		}
		if (goalEnemy.IsVisible && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Cover.END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE)
		{
			return new AICoreActionEndStruct("CLOSEANDVIS", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A39 RID: 6713 RVA: 0x002D7A44 File Offset: 0x002D5C44
	public void method_13()
	{
		if (Time.time - this.Float_4 < 6f)
		{
			return;
		}
		AIMinePoint closestsPlanted = this.BotOwner_0.MinesData.GetClosestsPlanted(this.BotOwner_0.Position);
		Vector3 pos;
		if (this.BotOwner_0.Memory.HaveEnemy && closestsPlanted != null)
		{
			Vector3 a = GClass855.NormalizeFastSelf(closestsPlanted.Position - this.BotOwner_0.Memory.GoalEnemy.CurrPosition);
			pos = closestsPlanted.Position + a * 20f;
		}
		else
		{
			pos = this.BotOwner_0.Position;
		}
		CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(pos, new Func<GroupPoint, bool>(this.method_16), false, 1000);
		this.CustomNavigationPoint_0 = closestPoint;
		this.Float_4 = Time.time;
	}

	// Token: 0x06001A3A RID: 6714 RVA: 0x00187E4D File Offset: 0x0018604D
	public void method_14()
	{
		this.Bool_4 = true;
	}

	// Token: 0x06001A3B RID: 6715 RVA: 0x00187E56 File Offset: 0x00186056
	public void method_15()
	{
		this.Bool_4 = false;
	}

	// Token: 0x06001A3C RID: 6716 RVA: 0x002D7B20 File Offset: 0x002D5D20
	public override bool ShallUseNow()
	{
		if (!this.Bool_4)
		{
			return false;
		}
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			return false;
		}
		if (this.BotOwner_0.Memory.GoalEnemy.Person.BtrState == EPlayerBtrState.Inside)
		{
			return false;
		}
		if (!this.Gclass453_0.HaveLogic())
		{
			return false;
		}
		if (this.Gclass453_0.BossLogic.EnemiesAtClosestsZone() > 1)
		{
			this.Float_3 = Time.time + 20f;
			return true;
		}
		return this.Float_3 > Time.time;
	}

	// Token: 0x06001A3D RID: 6717 RVA: 0x00187E5F File Offset: 0x0018605F
	public override string Name()
	{
		return "PrtMany";
	}

	// Token: 0x06001A3E RID: 6718 RVA: 0x00187E66 File Offset: 0x00186066
	[CompilerGenerated]
	public bool method_16(GroupPoint x)
	{
		return !x.IsSpotted && x.IsFreeById(this.BotOwner_0.Id);
	}

	// Token: 0x04001226 RID: 4646
	[NonSerialized]
	public GClass453<GClass442> Gclass453_0;

	// Token: 0x04001227 RID: 4647
	[NonSerialized]
	public float Float_3;

	// Token: 0x04001228 RID: 4648
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04001229 RID: 4649
	[NonSerialized]
	public float Float_4;

	// Token: 0x0400122A RID: 4650
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400122B RID: 4651
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x0400122C RID: 4652
	public const int MORE_ENEMIES_THAN = 1;

	// Token: 0x0400122D RID: 4653
	[NonSerialized]
	public const int Int_1 = 61;
}
