using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000340 RID: 832
public class GClass123 : GClass122
{
	// Token: 0x06001A0C RID: 6668 RVA: 0x00187AC5 File Offset: 0x00185CC5
	public GClass123(BotOwner bot, int priority, GClass48 avoidLayerToCheck) : base(bot, priority, avoidLayerToCheck)
	{
	}

	// Token: 0x06001A0D RID: 6669 RVA: 0x002D669C File Offset: 0x002D489C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		GClass123.Class223 @class = new GClass123.Class223();
		@class.enemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal", null);
		}
		ThrowWeapItemClass throwWeapItemClass;
		if (!this.BotOwner_0.MinesData.GetFirstFragGrenade(out throwWeapItemClass))
		{
			this.Bool_4 = true;
			this.HoldFor(1f);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "n887", null);
		}
		AIMinePoint closestsFromCache = this.BotOwner_0.MinesData.GetClosestsFromCache(this.BotOwner_0.Position);
		if (closestsFromCache == null)
		{
			this.BotOwner_0.MinesData.ClearCache();
			if (this.BotOwner_0.Memory.IsInCover)
			{
				this.HoldFor(5f);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "f4", null);
			}
			CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(this.BotOwner_0.Position, new Func<GroupPoint, bool>(@class.method_0), false, 30);
			if (closestPoint != null)
			{
				this.BotOwner_0.Memory.SetCoverPoints(closestPoint, "");
				GClass369.DebugDrawArc(this.BotOwner_0.Position, closestPoint.Position, 5f, 5f, Color.yellow);
				this.Bool_6 = false;
				return base.method_13("posiblePoint", closestPoint);
			}
			this.HoldFor(5f);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "u84", null);
		}
		else
		{
			float num = this.BotOwner_0.SDistTo(closestsFromCache.Position);
			this.BotOwner_0.MinesData.SetActive(closestsFromCache);
			if (num < 2.25f)
			{
				this.Bool_5 = false;
				this.Float_7 = Time.time;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.plantMine, "putMine", null);
			}
			CustomNavigationPoint closestPoint2 = this.BotOwner_0.Covers.GetClosestPoint(closestsFromCache.Position, new Func<GroupPoint, bool>(@class.method_0), false, 1000);
			this.Float_9 = Time.time;
			float num2 = this.BotOwner_0.SDistTo(closestPoint2.Position);
			float num3 = this.BotOwner_0.Memory.GoalEnemy.Distance * this.BotOwner_0.Memory.GoalEnemy.Distance;
			if (this.Bool_5)
			{
				this.BotOwner_0.GoToSomePointData.SetPoint(closestsFromCache.Position);
				this.Bool_5 = false;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPointTactical, "lstMStlt_" + num.ToString("0") + ":" + num2.ToString("0"), null);
			}
			if (num3 < num2 && !this.Bool_6)
			{
				this.Bool_6 = true;
				this.BotOwner_0.Memory.SetCoverPoints(closestPoint2, "");
				return base.method_13("arEnmy_" + num3.ToString("0") + ":" + num2.ToString("0"), closestPoint2);
			}
			if (num < num2)
			{
				this.BotOwner_0.GoToSomePointData.SetPoint(closestsFromCache.Position);
				this.Bool_5 = false;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPointTactical, "toMinePoint_" + num.ToString("0") + ":" + num2.ToString("0"), null);
			}
			this.BotOwner_0.Memory.Spotted(false, null, null);
			this.BotOwner_0.Memory.SetCoverPoints(closestPoint2, "");
			GClass369.DebugDrawArc(this.BotOwner_0.Position, closestPoint2.Position, 5f, 5f, Color.yellow);
			return base.method_13("onlon", closestPoint2);
		}
	}

	// Token: 0x06001A0E RID: 6670 RVA: 0x00187AE6 File Offset: 0x00185CE6
	public override AICoreActionEndStruct EndGoToCoverPointTactical()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001A0F RID: 6671 RVA: 0x00187AEE File Offset: 0x00185CEE
	public override AICoreActionEndStruct EndMoveStealthy()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("inCover", true);
		}
		if (base.method_14())
		{
			return new AICoreActionEndStruct("wntR1", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A10 RID: 6672 RVA: 0x00187B28 File Offset: 0x00185D28
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (Time.time - this.Float_9 > 20f)
		{
			return new AICoreActionEndStruct("n9v3", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x06001A11 RID: 6673 RVA: 0x00187B4F File Offset: 0x00185D4F
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (!this.Bool_2)
		{
			return new AICoreActionEndStruct("notHld", true);
		}
		if (this.Float_2 < Time.time)
		{
			this.Bool_2 = false;
			return new AICoreActionEndStruct("finisHld", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A12 RID: 6674 RVA: 0x00187B8B File Offset: 0x00185D8B
	public override string Name()
	{
		return "PartisanMine";
	}

	// Token: 0x06001A13 RID: 6675 RVA: 0x00187B92 File Offset: 0x00185D92
	public override AICoreActionEndStruct EndGoToPoint()
	{
		if (this.BotOwner_0.GoToSomePointData.IsCome())
		{
			return new AICoreActionEndStruct("Come", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A14 RID: 6676 RVA: 0x002D6A50 File Offset: 0x002D4C50
	public override bool ShallUseNow()
	{
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			return false;
		}
		if (this.Bool_4)
		{
			return false;
		}
		if (this.Float_10 > Time.time)
		{
			return false;
		}
		if (!base.method_15())
		{
			return false;
		}
		if (this.BotOwner_0.Memory.IsUnderFire)
		{
			this.Float_10 = Time.time + 30f;
			return false;
		}
		if ((this.BotOwner_0.MinesData.LastCacheCenter - this.BotOwner_0.Memory.GoalEnemy.CurrPosition).sqrMagnitude > 6400f)
		{
			this.BotOwner_0.MinesData.ClearCache();
		}
		if (!this.BotOwner_0.MinesData.HaveAtCache())
		{
			return false;
		}
		if (!this.BotOwner_0.Memory.HaveGoal)
		{
			return true;
		}
		GoalTargetClass goalTarget = this.BotOwner_0.Memory.GoalTarget;
		if (goalTarget.Position == null)
		{
			return true;
		}
		Vector3 vector = goalTarget.Position.Value - this.BotOwner_0.Position;
		float num;
		float num2;
		if (goalTarget.IsDanger)
		{
			num = 900f;
			num2 = 30f;
		}
		else
		{
			num = 100f;
			num2 = 10f;
		}
		if ((double)Time.time - goalTarget.CreatedTime > (double)num2)
		{
			return true;
		}
		if (vector.sqrMagnitude < num)
		{
			this.Float_10 = Time.time + 30f;
			return false;
		}
		return true;
	}

	// Token: 0x0400120A RID: 4618
	[NonSerialized]
	public float Float_7;

	// Token: 0x0400120B RID: 4619
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x0400120C RID: 4620
	[NonSerialized]
	public float Float_8 = 4f;

	// Token: 0x0400120D RID: 4621
	[NonSerialized]
	public const bool Bool_7 = true;

	// Token: 0x0400120E RID: 4622
	public const float WAIT_DANGER_PLACE = 30f;

	// Token: 0x0400120F RID: 4623
	public const float WAIT_SIMPLE_PLACE = 10f;

	// Token: 0x04001210 RID: 4624
	public const float SDIST_TO_STOP_ON_HEAR = 100f;

	// Token: 0x04001211 RID: 4625
	public const float SDIST_TO_STOP_ON_HEAR_DANGER = 900f;

	// Token: 0x04001212 RID: 4626
	public const float SDIST_ENEMY_GO_FAR = 6400f;

	// Token: 0x04001213 RID: 4627
	[NonSerialized]
	public float Float_9 = -9999f;

	// Token: 0x04001214 RID: 4628
	[NonSerialized]
	public float Float_10;

	// Token: 0x04001215 RID: 4629
	public const float PERIOD_STOP_ON_HEAR = 30f;

	// Token: 0x0200229D RID: 8861
	[CompilerGenerated]
	public class Class223
	{
		// Token: 0x06010EAF RID: 69295 RVA: 0x00645AE8 File Offset: 0x00643CE8
		public bool method_0(GroupPoint arg)
		{
			return this.enemy == null || (arg.Position - this.enemy.CurrPosition).sqrMagnitude > 400f;
		}

		// Token: 0x0400D131 RID: 53553
		public EnemyInfo enemy;
	}
}
