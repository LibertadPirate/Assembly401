using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020002E4 RID: 740
public class GClass48 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060015E1 RID: 5601 RVA: 0x00184745 File Offset: 0x00182945
	public GClass48(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x170004AC RID: 1196
	// (get) Token: 0x060015E2 RID: 5602 RVA: 0x0018474F File Offset: 0x0018294F
	public float LastUseAvoidLayer
	{
		get
		{
			return this.Float_3;
		}
	}

	// Token: 0x060015E3 RID: 5603 RVA: 0x002C1D40 File Offset: 0x002BFF40
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.FlashGrenade.IsFlashed)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.flashed, "Flashed", null);
		}
		if (this.BotOwner_0.BotTurnAwayLight.IsActive)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.turnAwayLight, "BotTurnAway", null);
		}
		if (this.BotOwner_0.ArtilleryDangerPlace.ShallRunAway())
		{
			if (GClass856.IsTrue100((float)this.BotOwner_0.Settings.FileSettings.Lay.SHALL_LAY_PROBABILTY_WHEN_ARTILLERY))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.lay, "ArtLay", null);
			}
			if (this.method_13())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "ArtInCover", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runAwayArtillery, "ArtRun", null);
		}
		else
		{
			if (this.method_16())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "InCover", null);
			}
			if (this.BotOwner_0.BewareGrenade.ShallRunAway())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runAwayGrenade, "BewareGrena", null);
			}
			if (this.BotOwner_0.BewareBTR.ShallRunAway())
			{
				if (this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.Memory.GoalEnemy.CanShoot)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromCover, "BwrBTRShot", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "BewareBTR", null);
			}
			else
			{
				if (this.method_15())
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "PeaceSmoke", null);
				}
				if (this.BotOwner_0.BewarePlantedMine.CanDeactivate())
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.deactivateMine, "deactM", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "HoldOrCover", null);
			}
		}
	}

	// Token: 0x060015E4 RID: 5604 RVA: 0x002C1EE0 File Offset: 0x002C00E0
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		CoverSearchData arg = new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, 2500f, 0f, CoverSearchType.distToBot, null, null, null, ECheckSHootHide.nothing, new CoverSearchDefenceDataClass(0f), PointsArrayType.allWithBush, false, null, null, "Default");
		CustomNavigationPoint customNavigationPoint = p(arg);
		if (customNavigationPoint == null || (customNavigationPoint.Position - this.BotOwner_0.Position).sqrMagnitude < LocalBotSettingsProviderClass.Core.DELTA_GRENADE_BEWARE_DIST_SQRT)
		{
			if (customNavigationPoint != null && this.BotOwner_0.BewareGrenade.GrenadeDangerPoint != null && customNavigationPoint.IsGoodForGrenade(this.BotOwner_0.BewareGrenade.GrenadeDangerPoint, this.BotOwner_0))
			{
				return customNavigationPoint;
			}
			customNavigationPoint = this.method_14();
		}
		return customNavigationPoint;
	}

	// Token: 0x060015E5 RID: 5605 RVA: 0x00184757 File Offset: 0x00182957
	public override string Name()
	{
		return "AvoidDanger";
	}

	// Token: 0x060015E6 RID: 5606 RVA: 0x002C1FC0 File Offset: 0x002C01C0
	public override bool ShallUseNow()
	{
		if (this.BotOwner_0.WeaponManager.Grenades.ThrowindNow)
		{
			return false;
		}
		int result;
		if (!this.BotOwner_0.ArtilleryDangerPlace.ShallRunAway() && !this.BotOwner_0.BewareGrenade.ShallRunAway() && !this.BotOwner_0.BewareBTR.ShallRunAway() && !this.BotOwner_0.BotTurnAwayLight.IsActive && !this.BotOwner_0.FlashGrenade.IsFlashed && !this.method_15())
		{
			if ((result = (this.BotOwner_0.BewarePlantedMine.CanDeactivate() ? 1 : 0)) == 0)
			{
				return result != 0;
			}
		}
		else
		{
			result = 1;
		}
		this.Float_3 = Time.time;
		return result != 0;
	}

	// Token: 0x060015E7 RID: 5607 RVA: 0x0018475E File Offset: 0x0018295E
	public override AICoreActionEndStruct EndRunAwayArtillery()
	{
		if (this.method_13())
		{
			return this.AICoreActionEndStruct;
		}
		if (this.BotOwner_0.ArtilleryDangerPlace.ShallRunAway())
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015E8 RID: 5608 RVA: 0x002C206C File Offset: 0x002C026C
	public bool method_13()
	{
		return this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.BewareArtillery.IsCoverSafe(this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint) && this.BotOwner_0.Memory.GoalEnemy.CanShoot;
	}

	// Token: 0x060015E9 RID: 5609 RVA: 0x002C20DC File Offset: 0x002C02DC
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		if (!this.BotOwner_0.ArtilleryDangerPlace.ShallRunAway() && !this.BotOwner_0.BewareGrenade.ShallRunAway())
		{
			if (this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.SmokeGrenade.IsInSmoke)
			{
				this.BotOwner_0.Memory.CurCustomCoverPoint.Spotted(10f);
			}
			return this.AICoreActionEndStruct;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015EA RID: 5610 RVA: 0x0018478E File Offset: 0x0018298E
	public override AICoreActionEndStruct EndTurnAway()
	{
		if (this.BotOwner_0.BotTurnAwayLight.IsActive)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("lightisoff", true);
	}

	// Token: 0x060015EB RID: 5611 RVA: 0x002C2158 File Offset: 0x002C0358
	public override AICoreActionEndStruct EndRunAwayGrenade()
	{
		if (this.method_16())
		{
			return this.AICoreActionEndStruct;
		}
		if (this.BotOwner_0.BewareGrenade.ShallRunAway())
		{
			return this.AICoreActionEndStruct_1;
		}
		if (this.BotOwner_0.ArtilleryDangerPlace.ShallRunAway())
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("noDanager", true);
	}

	// Token: 0x060015EC RID: 5612 RVA: 0x001847B4 File Offset: 0x001829B4
	public CustomNavigationPoint method_14()
	{
		return this.BotOwner_0.Covers.GetClosestPoint(this.BotOwner_0.Position, new Func<GroupPoint, bool>(this.method_19), false, 1000);
	}

	// Token: 0x060015ED RID: 5613 RVA: 0x001847E3 File Offset: 0x001829E3
	public bool method_15()
	{
		return !this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.SmokeGrenade.IsInSmoke;
	}

	// Token: 0x060015EE RID: 5614 RVA: 0x00184809 File Offset: 0x00182A09
	public override AICoreActionEndStruct EndGoToPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015EF RID: 5615 RVA: 0x00184811 File Offset: 0x00182A11
	public override AICoreActionEndStruct EndStandBy()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015F0 RID: 5616 RVA: 0x00184819 File Offset: 0x00182A19
	public override AICoreActionEndStruct EndKhorovodChristmasEvent()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015F1 RID: 5617 RVA: 0x00184821 File Offset: 0x00182A21
	public override AICoreActionEndStruct EndDoGiftChristmasEvent()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015F2 RID: 5618 RVA: 0x00184829 File Offset: 0x00182A29
	public override AICoreActionEndStruct EndDogFight()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015F3 RID: 5619 RVA: 0x00184831 File Offset: 0x00182A31
	public override AICoreActionEndStruct EndRunToStationary()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015F4 RID: 5620 RVA: 0x00184839 File Offset: 0x00182A39
	public override AICoreActionEndStruct EndPanicSitting()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015F5 RID: 5621 RVA: 0x00184841 File Offset: 0x00182A41
	public override AICoreActionEndStruct EndRunToEnemyZigZag()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015F6 RID: 5622 RVA: 0x00184849 File Offset: 0x00182A49
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015F7 RID: 5623 RVA: 0x00184851 File Offset: 0x00182A51
	public override AICoreActionEndStruct EndSuppressFire()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015F8 RID: 5624 RVA: 0x00184859 File Offset: 0x00182A59
	public override AICoreActionEndStruct EndRepairMalfunction()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015F9 RID: 5625 RVA: 0x00184861 File Offset: 0x00182A61
	public override AICoreActionEndStruct EndLayNode()
	{
		if (this.BotOwner_0.ArtilleryDangerPlace.IsActive)
		{
			return this.AICoreActionEndStruct_1;
		}
		return base.EndLayNode();
	}

	// Token: 0x060015FA RID: 5626 RVA: 0x00184882 File Offset: 0x00182A82
	public override AICoreActionEndStruct EndSearch()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015FB RID: 5627 RVA: 0x0018488A File Offset: 0x00182A8A
	public override AICoreActionEndStruct EndShootFromCover()
	{
		if (this.method_16())
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015FC RID: 5628 RVA: 0x002C21B4 File Offset: 0x002C03B4
	public override AICoreActionEndStruct EndHeal()
	{
		if (this.BotOwner_0.BewareGrenade.ShallRunAway() && this.method_18() && this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return this.AICoreActionEndStruct_1;
		}
		if (this.method_16())
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015FD RID: 5629 RVA: 0x001848A1 File Offset: 0x00182AA1
	public override AICoreActionEndStruct EndSimplePatrol()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060015FE RID: 5630 RVA: 0x001848A9 File Offset: 0x00182AA9
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		if (!this.method_16() && !this.method_17())
		{
			return this.AICoreActionEndStruct;
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060015FF RID: 5631 RVA: 0x001848C8 File Offset: 0x00182AC8
	public override AICoreActionEndStruct EndAttackMoving()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001600 RID: 5632 RVA: 0x001848D0 File Offset: 0x00182AD0
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return this.AICoreActionEndStruct;
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001601 RID: 5633 RVA: 0x001848F1 File Offset: 0x00182AF1
	public override AICoreActionEndStruct EndSuppressGrenade()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001602 RID: 5634 RVA: 0x001848F9 File Offset: 0x00182AF9
	public override AICoreActionEndStruct EndRunAndThrowGrenadeFromPlace()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001603 RID: 5635 RVA: 0x00184901 File Offset: 0x00182B01
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001604 RID: 5636 RVA: 0x00184909 File Offset: 0x00182B09
	public override AICoreActionEndStruct EndHealAnotherTarget()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001605 RID: 5637 RVA: 0x00184911 File Offset: 0x00182B11
	public override AICoreActionEndStruct EndAxeTarget()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001606 RID: 5638 RVA: 0x00184919 File Offset: 0x00182B19
	public override AICoreActionEndStruct EndStimulators()
	{
		if (this.method_16())
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001607 RID: 5639 RVA: 0x00184930 File Offset: 0x00182B30
	public override AICoreActionEndStruct EndShootFromStationary()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001608 RID: 5640 RVA: 0x00184938 File Offset: 0x00182B38
	public override AICoreActionEndStruct EndSuppressStationary()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001609 RID: 5641 RVA: 0x00184940 File Offset: 0x00182B40
	public override AICoreActionEndStruct EndGrenadeSuicide()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600160A RID: 5642 RVA: 0x00184948 File Offset: 0x00182B48
	public override AICoreActionEndStruct EndLeaveMap()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600160B RID: 5643 RVA: 0x00184950 File Offset: 0x00182B50
	public override AICoreActionEndStruct EndDeadBody()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600160C RID: 5644 RVA: 0x00184958 File Offset: 0x00182B58
	public override AICoreActionEndStruct EndFriendlyTilt()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600160D RID: 5645 RVA: 0x00184960 File Offset: 0x00182B60
	public override AICoreActionEndStruct EndEatDrink()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600160E RID: 5646 RVA: 0x00184968 File Offset: 0x00182B68
	public override AICoreActionEndStruct EndWatchSecondWeapon()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600160F RID: 5647 RVA: 0x00184970 File Offset: 0x00182B70
	public override AICoreActionEndStruct EndRunToCoverZigZag()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001610 RID: 5648 RVA: 0x00184978 File Offset: 0x00182B78
	public override AICoreActionEndStruct EndFollowerPatrolItem()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001611 RID: 5649 RVA: 0x00184980 File Offset: 0x00182B80
	public override AICoreActionEndStruct EndAlternativePatrol()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001612 RID: 5650 RVA: 0x00184988 File Offset: 0x00182B88
	public override AICoreActionEndStruct EndTakeItem()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001613 RID: 5651 RVA: 0x00184990 File Offset: 0x00182B90
	public override AICoreActionEndStruct EndDropItem()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001614 RID: 5652 RVA: 0x00184998 File Offset: 0x00182B98
	public override AICoreActionEndStruct EndGestus()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001615 RID: 5653 RVA: 0x001849A0 File Offset: 0x00182BA0
	public override AICoreActionEndStruct EndPeaceful()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001616 RID: 5654 RVA: 0x001849A8 File Offset: 0x00182BA8
	public override AICoreActionEndStruct EndPeaceHardAim()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001617 RID: 5655 RVA: 0x001849B0 File Offset: 0x00182BB0
	public override AICoreActionEndStruct EndPeaceLook()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001618 RID: 5656 RVA: 0x001849B8 File Offset: 0x00182BB8
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001619 RID: 5657 RVA: 0x002C2220 File Offset: 0x002C0420
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.BewareGrenade.ShallRunAway() && this.method_18() && this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return this.AICoreActionEndStruct;
		}
		if (this.BotOwner_0.BewareGrenade.ShallRunAway() && this.method_16())
		{
			return this.AICoreActionEndStruct_1;
		}
		if (this.BotOwner_0.ArtilleryDangerPlace.IsActive)
		{
			this.method_13();
			return this.AICoreActionEndStruct;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600161A RID: 5658 RVA: 0x002C22C0 File Offset: 0x002C04C0
	public bool method_16()
	{
		return this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Memory.CurCustomCoverPoint.CoverLevel == CoverLevel.Stay && this.BotOwner_0.Memory.CurCustomCoverPoint.IsGoodForGrenade(this.BotOwner_0.BewareGrenade.GrenadeDangerPoint, this.BotOwner_0) && !this.BotOwner_0.BewareBTR.ShallRunAway();
	}

	// Token: 0x0600161B RID: 5659 RVA: 0x002C2338 File Offset: 0x002C0538
	public bool method_17()
	{
		return this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.BewareArtillery.IsCoverSafe(this.BotOwner_0.Memory.CurCustomCoverPoint) && !this.BotOwner_0.BewareBTR.ShallRunAway();
	}

	// Token: 0x0600161C RID: 5660 RVA: 0x001849C0 File Offset: 0x00182BC0
	public bool method_18()
	{
		return this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.BewareBTR.ShallRunAway();
	}

	// Token: 0x0600161D RID: 5661 RVA: 0x001849E6 File Offset: 0x00182BE6
	public override AICoreActionEndStruct EndFlashed()
	{
		if (this.BotOwner_0.FlashGrenade.IsFlashed)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600161E RID: 5662 RVA: 0x00184A07 File Offset: 0x00182C07
	public override AICoreActionEndStruct EndShootToSmoke()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600161F RID: 5663 RVA: 0x00184A0F File Offset: 0x00182C0F
	public override AICoreActionEndStruct EndDoorOpenRequest()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001620 RID: 5664 RVA: 0x00184A17 File Offset: 0x00182C17
	public override AICoreActionEndStruct EndWarnPlayer()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001621 RID: 5665 RVA: 0x00184A1F File Offset: 0x00182C1F
	public override AICoreActionEndStruct EndFollowMeRequest()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001622 RID: 5666 RVA: 0x00184A27 File Offset: 0x00182C27
	public override AICoreActionEndStruct EndDebugMove()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001623 RID: 5667 RVA: 0x00184A2F File Offset: 0x00182C2F
	public override AICoreActionEndStruct EndDebugRun()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001624 RID: 5668 RVA: 0x00184A37 File Offset: 0x00182C37
	public override AICoreActionEndStruct EndDebugDrop()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001625 RID: 5669 RVA: 0x00184A3F File Offset: 0x00182C3F
	public override AICoreActionEndStruct EndDebugTake()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001626 RID: 5670 RVA: 0x00184A47 File Offset: 0x00182C47
	public override AICoreActionEndStruct EndDebugGestus()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001627 RID: 5671 RVA: 0x00184A4F File Offset: 0x00182C4F
	public override AICoreActionEndStruct EndDebugLay()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001628 RID: 5672 RVA: 0x00184A57 File Offset: 0x00182C57
	public override AICoreActionEndStruct EndDebugGrenade()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001629 RID: 5673 RVA: 0x00184A5F File Offset: 0x00182C5F
	public override AICoreActionEndStruct EndDebugMelee()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600162A RID: 5674 RVA: 0x00184A67 File Offset: 0x00182C67
	public override AICoreActionEndStruct EndDebugMeleeChange()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600162B RID: 5675 RVA: 0x00184A6F File Offset: 0x00182C6F
	public override AICoreActionEndStruct EndDebugRotateHead()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600162C RID: 5676 RVA: 0x00184A77 File Offset: 0x00182C77
	public override AICoreActionEndStruct EndDebugRotate()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600162D RID: 5677 RVA: 0x00184A7F File Offset: 0x00182C7F
	public override AICoreActionEndStruct EndDebugRunToPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600162E RID: 5678 RVA: 0x00184A87 File Offset: 0x00182C87
	public override AICoreActionEndStruct EndDebugRunToCloseCover()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600162F RID: 5679 RVA: 0x00184A8F File Offset: 0x00182C8F
	public override AICoreActionEndStruct EndDebugShoot()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001630 RID: 5680 RVA: 0x00184A97 File Offset: 0x00182C97
	public override AICoreActionEndStruct EndDebugStationary()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001631 RID: 5681 RVA: 0x00184A9F File Offset: 0x00182C9F
	public override AICoreActionEndStruct EndDebugWeaponChange()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001632 RID: 5682 RVA: 0x002C2390 File Offset: 0x002C0590
	[CompilerGenerated]
	public bool method_19(GroupPoint point)
	{
		return !point.IsSpotted && point.IsFreeById(this.BotOwner_0.Id) && this.BotOwner_0.BewareGrenade.GrenadeDangerPoint != null && (point.Position - this.BotOwner_0.BewareGrenade.GrenadeDangerPoint.DangerPoint).sqrMagnitude >= LocalBotSettingsProviderClass.Core.DELTA_GRENADE_BEWARE_DIST_SQRT;
	}

	// Token: 0x04001043 RID: 4163
	[NonSerialized]
	public float Float_3;
}
