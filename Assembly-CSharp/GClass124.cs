using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000341 RID: 833
public class GClass124 : GClass122
{
	// Token: 0x06001A15 RID: 6677 RVA: 0x00187BB8 File Offset: 0x00185DB8
	public GClass124(BotOwner bot, int priority, GClass48 avoidLayerToCheck) : base(bot, priority, avoidLayerToCheck)
	{
	}

	// Token: 0x06001A16 RID: 6678 RVA: 0x00187BD9 File Offset: 0x00185DD9
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 != null)
		{
			return this.CustomNavigationPoint_0;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001A17 RID: 6679 RVA: 0x002D6BC4 File Offset: 0x002D4DC4
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		GClass124.Class224 @class = new GClass124.Class224();
		@class.enemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal", null);
		}
		AIMinePoint aiminePoint = this.BotOwner_0.MinesData.FindClosestsUnplanted(this.BotOwner_0.Position);
		ThrowWeapItemClass throwWeapItemClass;
		if (!this.BotOwner_0.MinesData.GetFirstFragGrenade(out throwWeapItemClass))
		{
			this.Bool_4 = true;
			this.HoldFor(1f);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "n887", null);
		}
		if (aiminePoint == null)
		{
			this.HoldFor(5f);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "n865", null);
		}
		float num = this.BotOwner_0.SDistTo(aiminePoint.Position);
		this.BotOwner_0.MinesData.SetActive(aiminePoint);
		if (num < 2.25f)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.plantMine, "fdgh65", null);
		}
		CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(aiminePoint.Position, new Func<GroupPoint, bool>(@class.method_0), false, 30);
		if (this.HashSet_0.Count > 15)
		{
			this.HashSet_0.Clear();
		}
		if (closestPoint != null && !this.HashSet_0.Contains(closestPoint))
		{
			float sqrMagnitude = (closestPoint.Position - aiminePoint.Position).sqrMagnitude;
			float sqrMagnitude2 = (this.BotOwner_0.Position - aiminePoint.Position).sqrMagnitude;
			if (sqrMagnitude < sqrMagnitude2)
			{
				this.CustomNavigationPoint_0 = closestPoint;
				this.HashSet_0.Add(this.CustomNavigationPoint_0);
				this.BotOwner_0.Memory.SetCoverPoints(this.CustomNavigationPoint_0, "");
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPointTactical, "tcvr5", null);
			}
		}
		this.CustomNavigationPoint_0 = null;
		this.BotOwner_0.GoToSomePointData.SetPoint(aiminePoint.Position);
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPointTactical, "uity5", null);
	}

	// Token: 0x06001A18 RID: 6680 RVA: 0x002D6DC0 File Offset: 0x002D4FC0
	public override AICoreActionEndStruct EndGoToCoverPointTactical()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint == null)
		{
			return new AICoreActionEndStruct("noCov", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && (this.BotOwner_0.Position - this.BotOwner_0.Memory.CurCustomCoverPoint.Position).sqrMagnitude < 4f)
		{
			return new AICoreActionEndStruct("toclose", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A19 RID: 6681 RVA: 0x00187BF3 File Offset: 0x00185DF3
	public override AICoreActionEndStruct EndMoveStealthy()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("inCover", true);
		}
		if (base.method_14())
		{
			return new AICoreActionEndStruct("wnr4", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A1A RID: 6682 RVA: 0x00187C2D File Offset: 0x00185E2D
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (Time.time - this.Float_7 > 20f)
		{
			return new AICoreActionEndStruct("n9v3", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x06001A1B RID: 6683 RVA: 0x00187C54 File Offset: 0x00185E54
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

	// Token: 0x06001A1C RID: 6684 RVA: 0x00187C90 File Offset: 0x00185E90
	public override string Name()
	{
		return "PartMineAll";
	}

	// Token: 0x06001A1D RID: 6685 RVA: 0x00187C97 File Offset: 0x00185E97
	public override AICoreActionEndStruct EndGoToPoint()
	{
		if (this.BotOwner_0.GoToSomePointData.IsCome())
		{
			return new AICoreActionEndStruct("Come", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001A1E RID: 6686 RVA: 0x002D6E64 File Offset: 0x002D5064
	public override bool ShallUseNow()
	{
		if (!this.BotOwner_0.MinesData.HaveUnplanted)
		{
			return false;
		}
		if (this.Bool_4)
		{
			return false;
		}
		if (this.Float_8 > Time.time)
		{
			return false;
		}
		if (this.BotOwner_0.Memory.IsUnderFire)
		{
			this.Float_8 = Time.time + 30f;
			return false;
		}
		if (!this.BotOwner_0.Memory.HaveGoal)
		{
			return true;
		}
		if (!base.method_15())
		{
			return false;
		}
		GoalTargetClass goalTarget = this.BotOwner_0.Memory.GoalTarget;
		if (goalTarget.Position == null)
		{
			return true;
		}
		Vector3 vector = goalTarget.Position.Value - this.BotOwner_0.Position;
		float num = 2025f;
		if (vector.sqrMagnitude < num)
		{
			this.Float_8 = Time.time + 30f;
			return false;
		}
		return true;
	}

	// Token: 0x04001216 RID: 4630
	[NonSerialized]
	public float Float_7 = -9999f;

	// Token: 0x04001217 RID: 4631
	[NonSerialized]
	public float Float_8;

	// Token: 0x04001218 RID: 4632
	public const float SDIST_TO_STOP_ON_HEAR = 2025f;

	// Token: 0x04001219 RID: 4633
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x0400121A RID: 4634
	[NonSerialized]
	public HashSet<CustomNavigationPoint> HashSet_0 = new HashSet<CustomNavigationPoint>();

	// Token: 0x0200229E RID: 8862
	[CompilerGenerated]
	public class Class224
	{
		// Token: 0x06010EB1 RID: 69297 RVA: 0x00645B28 File Offset: 0x00643D28
		public bool method_0(GroupPoint arg)
		{
			return this.enemy == null || (arg.Position - this.enemy.CurrPosition).sqrMagnitude > 400f;
		}

		// Token: 0x0400D132 RID: 53554
		public EnemyInfo enemy;
	}
}
