using System;
using EFT;
using UnityEngine;

// Token: 0x020002E1 RID: 737
public class GClass45 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060015B9 RID: 5561 RVA: 0x001844DC File Offset: 0x001826DC
	public GClass45(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060015BA RID: 5562 RVA: 0x001844F1 File Offset: 0x001826F1
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.Distance > this.method_13();
	}

	// Token: 0x060015BB RID: 5563 RVA: 0x002C091C File Offset: 0x002BEB1C
	public float method_13()
	{
		if (this.BotOwner_0.WeaponManager.CurrentWeapon is ShotgunItemClass)
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.FAR_DISTANCE_SHOTGUNS;
		}
		if (!(this.BotOwner_0.WeaponManager.CurrentWeapon is PistolItemClass) && !(this.BotOwner_0.WeaponManager.CurrentWeapon is RevolverItemClass))
		{
			return this.BotOwner_0.Settings.FileSettings.Shoot.FAR_DISTANCE_ALL_WEAPONS;
		}
		return this.BotOwner_0.Settings.FileSettings.Shoot.FAR_DISTANCE_PISTOLS;
	}

	// Token: 0x060015BC RID: 5564 RVA: 0x00184524 File Offset: 0x00182724
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		data.coverSearchDefenceData.minDefenceLevel = 22f;
		data.coverSearchDefenceData.maxDangerLevel = 0;
		data.CheckShootHide = ECheckSHootHide.hide;
		data.shootType = CoverShootType.hide;
		return base.FindPoint(data, p, false);
	}

	// Token: 0x060015BD RID: 5565 RVA: 0x00184559 File Offset: 0x00182759
	public override string Name()
	{
		return "AssaultEnemyFar";
	}

	// Token: 0x060015BE RID: 5566 RVA: 0x002C09C0 File Offset: 0x002BEBC0
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Memory.IsInCover && !this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "holdfar", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "coverfar", null);
	}

	// Token: 0x060015BF RID: 5567 RVA: 0x002C0A1C File Offset: 0x002BEC1C
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.Memory.GoalEnemy.IsVisible)
		{
			if (this.Float_3 < 0f)
			{
				this.Float_3 = Time.time + this.BotOwner_0.Settings.FileSettings.Shoot.FAR_DIST_EYE_CONTACT_TIME_TO_CHANGE_COVER;
				return this.AICoreActionEndStruct_1;
			}
			if (Time.time > this.Float_3)
			{
				this.BotOwner_0.Memory.Spotted(true, null, new float?(10f));
				this.Float_3 = -1f;
				return new AICoreActionEndStruct("SeenPersonal", true);
			}
			return this.AICoreActionEndStruct_1;
		}
		else
		{
			this.Float_3 = -1f;
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionEndStruct("IsInCover", true);
			}
			if (goalEnemy == null && this.CanSearchEnemy())
			{
				return new AICoreActionEndStruct("CanSearchEn", true);
			}
			return this.AICoreActionEndStruct_1;
		}
	}

	// Token: 0x060015C0 RID: 5568 RVA: 0x00184560 File Offset: 0x00182760
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060015C1 RID: 5569 RVA: 0x002C0B24 File Offset: 0x002BED24
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		if (base.method_3())
		{
			return new AICoreActionEndStruct("StartD", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionEndStruct("IsSpotted", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0400103A RID: 4154
	[NonSerialized]
	public float Float_3 = -1f;

	// Token: 0x0400103B RID: 4155
	[NonSerialized]
	public float Float_4;
}
