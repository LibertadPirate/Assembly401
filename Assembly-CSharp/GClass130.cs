using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000342 RID: 834
public class GClass130 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001A1F RID: 6687 RVA: 0x002D6F48 File Offset: 0x002D5148
	public GClass130(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotOwner_0.MinesData.OnMinesStartCache += this.method_19;
		this.BotOwner_0.MinesData.OnMinesCacheCompleted += this.method_18;
	}

	// Token: 0x06001A20 RID: 6688 RVA: 0x002D6FA0 File Offset: 0x002D51A0
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do && this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal", null);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			this.method_14();
			if (this.CustomNavigationPoint_0 != null)
			{
				this.BotOwner_0.Memory.Spotted(false, null, null);
				this.BotOwner_0.Memory.SetCoverPoints(this.CustomNavigationPoint_0, "");
				if (this.method_20())
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "jy6", null);
				}
				if (goalEnemy.Distance > 70f)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "nt3", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.moveStealthy, "moveTl", null);
			}
		}
		else
		{
			if (this.method_13())
			{
				this.Float_6 = GClass856.Random(15f, 35f);
				this.Float_4 = Time.time;
				this.BotOwner_0.BotTalk.Say(EPhraseTrigger.Provocation, true, null);
				this.BotOwner_0.SuppressShoot.InitToPoint(goalEnemy.CurrPosition + new Vector3(0f, GClass856.Random(0f, 5f), 0f), null);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressFire, "prov", null);
			}
			if (goalEnemy.Distance > 70f || !this.method_15(this.BotOwner_0.Position))
			{
				this.method_14();
				if (this.CustomNavigationPoint_0 != null)
				{
					this.BotOwner_0.Memory.Spotted(false, null, null);
					this.BotOwner_0.Memory.SetCoverPoints(this.CustomNavigationPoint_0, "");
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.moveStealthy, "moveT2", null);
				}
				if (this.method_20())
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "jh8", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "moveT2", null);
			}
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "st4", null);
	}

	// Token: 0x06001A21 RID: 6689 RVA: 0x00187CBD File Offset: 0x00185EBD
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		if (!this.BotOwner_0.CanSprintPlayer)
		{
			return new AICoreActionEndStruct("CanSprintPl", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A22 RID: 6690 RVA: 0x002D71D0 File Offset: 0x002D53D0
	public bool method_13()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return false;
		}
		if (goalEnemy.Distance > 60f)
		{
			return false;
		}
		if ((this.BotOwner_0.MinesData.LastCacheCenter - goalEnemy.CurrPosition).sqrMagnitude > 2500f)
		{
			return false;
		}
		float num = Time.time - this.BotOwner_0.Memory.ComeToCoverTime;
		float num2 = Time.time - this.Float_4;
		return num > 20f && num2 > this.Float_6;
	}

	// Token: 0x06001A23 RID: 6691 RVA: 0x00187CFC File Offset: 0x00185EFC
	public override AICoreActionEndStruct EndSuppressFire()
	{
		if (Time.time - this.Float_4 > 5f)
		{
			this.Float_4 = Time.time;
			return this.AICoreActionEndStruct;
		}
		return base.EndSuppressFire();
	}

	// Token: 0x06001A24 RID: 6692 RVA: 0x002D7264 File Offset: 0x002D5464
	public void method_14()
	{
		if (Time.time - this.Float_5 < 6f)
		{
			return;
		}
		Vector3 pos;
		if (this.BotOwner_0.Memory.HaveEnemy)
		{
			Vector3 a = GClass855.NormalizeFastSelf(this.BotOwner_0.Memory.GoalEnemy.CurrPosition - this.BotOwner_0.Position);
			pos = this.BotOwner_0.Memory.GoalEnemy.CurrPosition - a * 50f;
		}
		else
		{
			pos = this.BotOwner_0.Position;
		}
		CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(pos, new Func<GroupPoint, bool>(this.method_21), false, 1000);
		this.CustomNavigationPoint_0 = closestPoint;
		this.Float_5 = Time.time;
	}

	// Token: 0x06001A25 RID: 6693 RVA: 0x002D7330 File Offset: 0x002D5530
	public bool method_15(Vector3 groupPoint)
	{
		return this.BotOwner_0.MinesData.LastPlanted == null || (this.BotOwner_0.MinesData.LastPlanted.Position - groupPoint).sqrMagnitude > 100f;
	}

	// Token: 0x06001A26 RID: 6694 RVA: 0x00187D29 File Offset: 0x00185F29
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 != null)
		{
			return this.CustomNavigationPoint_0;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001A27 RID: 6695 RVA: 0x002D7384 File Offset: 0x002D5584
	public void method_16()
	{
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + GClass856.Random(15f, 60f);
			this.BotOwner_0.BotTalk.Say(EPhraseTrigger.Provocation, true, null);
		}
	}

	// Token: 0x06001A28 RID: 6696 RVA: 0x002D73D8 File Offset: 0x002D55D8
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.Distance < 50f)
		{
			this.method_16();
			if (Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 90f)
			{
				this.BotOwner_0.MinesData.CacheAllInRadius(goalEnemy.CurrPosition, 50f);
				return this.AICoreActionEndStruct_1;
			}
			AICoreActionEndStruct result;
			if (Time.time - this.BotOwner_0.MinesData.LastPlantTime < 5f && this.method_17(out result))
			{
				return result;
			}
		}
		AICoreActionEndStruct result2;
		if (goalEnemy.Distance > 70f && this.method_17(out result2))
		{
			return result2;
		}
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do && goalEnemy.Distance > 20f && !goalEnemy.IsVisible && Time.time - goalEnemy.PersonalLastSeenTime > 15f && this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("heal", true);
		}
		if (this.method_13())
		{
			return new AICoreActionEndStruct("prEnd", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A29 RID: 6697 RVA: 0x002D7504 File Offset: 0x002D5704
	public bool method_17(out AICoreActionEndStruct aiCoreActionEnd)
	{
		this.method_14();
		if (this.BotOwner_0.Memory.CurCustomCoverPoint == null)
		{
			aiCoreActionEnd = new AICoreActionEndStruct("noCv4", true);
			return true;
		}
		if (this.CustomNavigationPoint_0 == null)
		{
			aiCoreActionEnd = this.AICoreActionEndStruct_1;
			return true;
		}
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			aiCoreActionEnd = default(AICoreActionEndStruct);
			return false;
		}
		Vector3 currPosition = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
		float magnitude = (this.BotOwner_0.Memory.CurCustomCoverPoint.Position - currPosition).magnitude;
		float magnitude2 = (this.CustomNavigationPoint_0.Position - currPosition).magnitude;
		float num = Mathf.Abs(50f - magnitude);
		float num2 = Mathf.Abs(50f - magnitude2);
		if (num2 < num)
		{
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.SetCoverPoints(this.CustomNavigationPoint_0, "");
			aiCoreActionEnd = new AICoreActionEndStruct(string.Format("goNext:{0}<{1}", num2, num), true);
			return true;
		}
		aiCoreActionEnd = default(AICoreActionEndStruct);
		return false;
	}

	// Token: 0x06001A2A RID: 6698 RVA: 0x00187D43 File Offset: 0x00185F43
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && this.Bool_4 && this.BotOwner_0.Memory.GoalEnemy.Person.BtrState != EPlayerBtrState.Inside;
	}

	// Token: 0x06001A2B RID: 6699 RVA: 0x00187D81 File Offset: 0x00185F81
	public void method_18()
	{
		this.Bool_4 = true;
	}

	// Token: 0x06001A2C RID: 6700 RVA: 0x00187D8A File Offset: 0x00185F8A
	public void method_19()
	{
		this.Bool_4 = false;
	}

	// Token: 0x06001A2D RID: 6701 RVA: 0x002D7650 File Offset: 0x002D5850
	public bool method_20()
	{
		return this.CustomNavigationPoint_0 != null && (this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).sqrMagnitude < 1f;
	}

	// Token: 0x06001A2E RID: 6702 RVA: 0x002D7694 File Offset: 0x002D5894
	public override AICoreActionEndStruct EndMoveStealthy()
	{
		if (this.method_20())
		{
			return new AICoreActionEndStruct("cclt", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("inCover", true);
		}
		if (this.BotOwner_0.Memory.GoalEnemy.Distance > 70f)
		{
			return new AICoreActionEndStruct("wantSpr", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A2F RID: 6703 RVA: 0x00187D93 File Offset: 0x00185F93
	public override AICoreActionEndStruct EndHeal()
	{
		return base.EndHeal();
	}

	// Token: 0x06001A30 RID: 6704 RVA: 0x00187D9B File Offset: 0x00185F9B
	public override string Name()
	{
		return "PrtStalk";
	}

	// Token: 0x06001A31 RID: 6705 RVA: 0x00187DA2 File Offset: 0x00185FA2
	public override void Dispose()
	{
		this.BotOwner_0.MinesData.OnMinesStartCache -= this.method_19;
		this.BotOwner_0.MinesData.OnMinesCacheCompleted -= this.method_18;
		base.Dispose();
	}

	// Token: 0x06001A32 RID: 6706 RVA: 0x00187DE2 File Offset: 0x00185FE2
	[CompilerGenerated]
	public bool method_21(GroupPoint x)
	{
		return !x.IsSpotted && x.IsFreeById(this.BotOwner_0.Id) && this.method_15(x.Position);
	}

	// Token: 0x0400121B RID: 4635
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400121C RID: 4636
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x0400121D RID: 4637
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400121E RID: 4638
	[NonSerialized]
	public float Float_4;

	// Token: 0x0400121F RID: 4639
	[NonSerialized]
	public float Float_5;

	// Token: 0x04001220 RID: 4640
	[NonSerialized]
	public float Float_6 = 20f;

	// Token: 0x04001221 RID: 4641
	[NonSerialized]
	public const float Float_7 = 2500f;

	// Token: 0x04001222 RID: 4642
	[NonSerialized]
	public const float Float_8 = 60f;

	// Token: 0x04001223 RID: 4643
	[NonSerialized]
	public const float Float_9 = 50f;

	// Token: 0x04001224 RID: 4644
	[NonSerialized]
	public const float Float_10 = 70f;

	// Token: 0x04001225 RID: 4645
	[NonSerialized]
	public const float Float_11 = 90f;
}
