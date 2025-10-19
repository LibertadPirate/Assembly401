using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000314 RID: 788
public class GClass90 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004B3 RID: 1203
	// (get) Token: 0x0600183F RID: 6207 RVA: 0x00186340 File Offset: 0x00184540
	// (set) Token: 0x06001840 RID: 6208 RVA: 0x00186348 File Offset: 0x00184548
	public GClass435 GClass435_0 { get; set; }

	// Token: 0x06001841 RID: 6209 RVA: 0x00186351 File Offset: 0x00184551
	public GClass90(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001842 RID: 6210 RVA: 0x0018635B File Offset: 0x0018455B
	public void SetBoss(GClass435 gluhar)
	{
		this.GClass435_0 = gluhar;
	}

	// Token: 0x06001843 RID: 6211 RVA: 0x002CE3B0 File Offset: 0x002CC5B0
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "cover_heal", null);
		}
		else
		{
			if (!this.GClass435_0.TrainSecure)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "last", null);
			}
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "v4", null);
			}
			CustomNavigationPoint curCustomCoverPoint = this.BotOwner_0.Memory.CurCustomCoverPoint;
			if (this.Float_3 <= 0f)
			{
				float good_DIST_TO_POINT_COEF = this.BotOwner_0.Settings.FileSettings.Cover.GOOD_DIST_TO_POINT_COEF;
				float num = LocalBotSettingsProviderClass.Core.GOOD_DIST_TO_POINT * good_DIST_TO_POINT_COEF;
				float float_ = num * num;
				this.Float_3 = float_;
			}
			bool flag = (curCustomCoverPoint.Position - this.Vector3_0).sqrMagnitude < this.Float_3;
			bool flag2 = (curCustomCoverPoint.Position - this.BotOwner_0.Position).sqrMagnitude < 4f;
			if (flag && flag2)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "holdTargetL", null);
			}
			CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(this.Vector3_0, null, false, 1000);
			if (closestPoint != null)
			{
				this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(closestPoint, true);
				float sqrMagnitude = (this.BotOwner_0.Position - closestPoint.Position).sqrMagnitude;
				this.Float_3 = sqrMagnitude + 1f;
				this.CustomNavigationPoint_0 = closestPoint;
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "runTargetL", null);
		}
	}

	// Token: 0x06001844 RID: 6212 RVA: 0x00186364 File Offset: 0x00184564
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveGoal && this.GClass435_0 != null && this.BotOwner_0.BotFollower.HaveBoss;
	}

	// Token: 0x06001845 RID: 6213 RVA: 0x00186392 File Offset: 0x00184592
	public override string Name()
	{
		return "GlGoal";
	}

	// Token: 0x06001846 RID: 6214 RVA: 0x002CE570 File Offset: 0x002CC770
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("cover", true);
		}
		if (goalEnemy != null && goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("VisibleCanS", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001847 RID: 6215 RVA: 0x002CE5D4 File Offset: 0x002CC7D4
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (goalEnemy != null)
		{
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return new AICoreActionEndStruct("CanShoot", true);
			}
			if (goalEnemy.IsVisible && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Cover.END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE)
			{
				return new AICoreActionEndStruct("ENEMYCLOSE", true);
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x04001156 RID: 4438
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04001157 RID: 4439
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001158 RID: 4440
	[NonSerialized]
	public float Float_3;

	// Token: 0x04001159 RID: 4441
	[CompilerGenerated]
	[NonSerialized]
	public GClass435 Gclass435_0;
}
