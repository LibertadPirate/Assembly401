using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x020002D9 RID: 729
public abstract class BaseLogicLayerAbstractClass : AICoreLayerClass<BotLogicDecision>
{
	// Token: 0x0600150B RID: 5387 RVA: 0x00183DB8 File Offset: 0x00181FB8
	public static BotLogicDecision HoldOrCover(BotOwner owner)
	{
		if (owner.Memory.IsInCover)
		{
			return BotLogicDecision.holdPosition;
		}
		return BotLogicDecision.goToCoverPoint;
	}

	// Token: 0x0600150C RID: 5388 RVA: 0x00183DCB File Offset: 0x00181FCB
	public static BotLogicDecision HoldOrCoverRun(BotOwner owner)
	{
		if (owner.Memory.IsInCover)
		{
			return BotLogicDecision.holdPosition;
		}
		return BotLogicDecision.runToCover;
	}

	// Token: 0x170004A2 RID: 1186
	// (get) Token: 0x0600150D RID: 5389 RVA: 0x00183DDD File Offset: 0x00181FDD
	public sealed override int Priority { get; }

	// Token: 0x0600150E RID: 5390 RVA: 0x00183DE5 File Offset: 0x00181FE5
	public BaseLogicLayerAbstractClass(BotOwner bot, int priority)
	{
		this.Priority = priority;
		this.BotOwner_0 = bot;
	}

	// Token: 0x0600150F RID: 5391 RVA: 0x002BF0C8 File Offset: 0x002BD2C8
	public override void DecisionChanged(AICoreActionResultStruct<BotLogicDecision, GClass26>? prevDecision, AICoreActionResultStruct<BotLogicDecision, GClass26> nextDecision)
	{
		base.DecisionChanged(prevDecision, nextDecision);
		BotLogicDecision action = nextDecision.Action;
		if (action - BotLogicDecision.shootFromStationary > 1 && action != BotLogicDecision.debugStationary && this.BotOwner_0.WeaponManager.Stationary.Taken)
		{
			this.BotOwner_0.WeaponManager.Stationary.DropCurWeapon(false, true);
		}
	}

	// Token: 0x06001510 RID: 5392 RVA: 0x002BF120 File Offset: 0x002BD320
	public override AICoreActionEndStruct ShallEndCurrentDecision(AICoreActionResultStruct<BotLogicDecision, GClass26> curDecision)
	{
		if (this.Bool_1)
		{
			this.Bool_1 = false;
			return new AICoreActionEndStruct("nextFrameDr", true);
		}
		switch (curDecision.Action)
		{
		case BotLogicDecision.doorOpen:
			return this.EndDoorOpenRequest();
		case BotLogicDecision.warnPlayer:
			return this.EndWarnPlayer();
		case BotLogicDecision.shootToSmoke:
			return this.EndShootToSmoke();
		case BotLogicDecision.holdPosition:
			return this.EndHoldPosition();
		case BotLogicDecision.runToCover:
		{
			AICoreActionEndStruct aicoreActionEndStruct = this.EndRunToCover();
			if (aicoreActionEndStruct.Value)
			{
				this.BotOwner_0.BotRun.EndMove();
			}
			return aicoreActionEndStruct;
		}
		case BotLogicDecision.attackMoving:
			return this.EndAttackMoving();
		case BotLogicDecision.attackMovingWithSuppress:
			return this.EndAttackMovingWithSuppress();
		case BotLogicDecision.shootFromPlace:
			return this.EndShootFromPlace();
		case BotLogicDecision.goToEnemy:
			return this.EndGoToEnemy();
		case BotLogicDecision.heal:
			return this.EndHeal();
		case BotLogicDecision.goToCoverPoint:
			return this.EndGoToCoverPoint();
		case BotLogicDecision.repairMalfunction:
			return this.EndRepairMalfunction();
		case BotLogicDecision.goToCoverPointTactical:
			return this.EndGoToCoverPointTactical();
		case BotLogicDecision.goToPointTactical:
			return this.EndGoSomePointTactical();
		case BotLogicDecision.lay:
			return this.EndLayNode();
		case BotLogicDecision.search:
			return this.EndSearch();
		case BotLogicDecision.shootFromCover:
			return this.EndShootFromCover();
		case BotLogicDecision.dogFight:
			return this.EndDogFight();
		case BotLogicDecision.turnAwayLight:
			return this.EndTurnAway();
		case BotLogicDecision.standBy:
			return this.EndStandBy();
		case BotLogicDecision.suppressFire:
			return this.EndSuppressFire();
		case BotLogicDecision.suppressGrenade:
			return this.EndSuppressGrenade();
		case BotLogicDecision.throwGrenadeFromPlace:
			return this.EndThrowGrenadeFromPlace();
		case BotLogicDecision.runAndThrowGrenadeFromPlace:
			return this.EndRunAndThrowGrenadeFromPlace();
		case BotLogicDecision.runToEnemy:
			return this.EndRunToEnemy();
		case BotLogicDecision.runToEnemyZigZag:
			return this.EndRunToEnemyZigZag();
		case BotLogicDecision.goToEnemyZigZag:
			return this.EndGoToEnemyZigZag();
		case BotLogicDecision.goToPoint:
			return this.EndGoToPoint();
		case BotLogicDecision.panicSitting:
			return this.EndPanicSitting();
		case BotLogicDecision.runToStationary:
			return this.EndRunToStationary();
		case BotLogicDecision.shootFromStationary:
			return this.EndShootFromStationary();
		case BotLogicDecision.suppressStationary:
			return this.EndSuppressStationary();
		case BotLogicDecision.healStimulators:
			return this.EndStimulators();
		case BotLogicDecision.axeTarget:
			return this.EndAxeTarget();
		case BotLogicDecision.healAnotherTarget:
			return this.EndHealAnotherTarget();
		case BotLogicDecision.oneMeleeAttack:
			return this.EndOneMeleeAttack();
		case BotLogicDecision.grenadeSuicide:
			return this.EndGrenadeSuicide();
		case BotLogicDecision.leaveMap:
			return this.EndLeaveMap();
		case BotLogicDecision.deadBody:
			return this.EndDeadBody();
		case BotLogicDecision.friendlyTilt:
			return this.EndFriendlyTilt();
		case BotLogicDecision.eatDrink:
			return this.EndEatDrink();
		case BotLogicDecision.watchSecondWeapon:
			return this.EndWatchSecondWeapon();
		case BotLogicDecision.peaceHardAim:
			return this.EndPeaceHardAim();
		case BotLogicDecision.peaceLook:
			return this.EndPeaceLook();
		case BotLogicDecision.gesture:
			return this.EndGestus();
		case BotLogicDecision.peaceful:
			return this.EndPeaceful();
		case BotLogicDecision.botDropItem:
			return this.EndDropItem();
		case BotLogicDecision.botTakeItem:
			return this.EndTakeItem();
		case BotLogicDecision.followerPatrol:
			return this.EndFollowerPatrolItem();
		case BotLogicDecision.alternativePatrol:
			return this.EndAlternativePatrol();
		case BotLogicDecision.simplePatrol:
			return this.EndSimplePatrol();
		case BotLogicDecision.runAwayGrenade:
			return this.EndRunAwayGrenade();
		case BotLogicDecision.runAwayArtillery:
			return this.EndRunAwayArtillery();
		case BotLogicDecision.runAwayBTR:
			return this.EndRunAwayBTR();
		case BotLogicDecision.followMeRequest:
			return this.EndFollowMeRequest();
		case BotLogicDecision.runToCoverZigZag:
			return this.EndRunToCoverZigZag();
		case BotLogicDecision.flashed:
			return this.EndFlashed();
		case BotLogicDecision.teleportToCover:
			return this.method_1();
		case BotLogicDecision.crawl:
			return this.EndCrawlNode();
		case BotLogicDecision.moveStealthy:
			return this.EndMoveStealthy();
		case BotLogicDecision.plantMine:
			return this.EndPlantMine();
		case BotLogicDecision.attackMovingFlank:
			return this.EndAttackMovingFlank();
		case BotLogicDecision.deactivateMine:
			return this.EndDeactivateMine();
		case BotLogicDecision.goToLootPointNode:
			return this.EndGoToLootPointNode();
		case BotLogicDecision.goToExfiltrationPointNode:
			return this.EndGoToExfiltrationPointNode();
		case BotLogicDecision.khorovodChristmasEvent:
			return this.EndKhorovodChristmasEvent();
		case BotLogicDecision.doGiftChristmasEvent:
			return this.EndDoGiftChristmasEvent();
		case BotLogicDecision.summon:
			return this.method_2();
		case BotLogicDecision.followPlayer:
			return this.EndPlayerFollow();
		case BotLogicDecision.debugMove:
			return this.EndDebugMove();
		case BotLogicDecision.debugRun:
			return this.EndDebugRun();
		case BotLogicDecision.debugDrop:
			return this.EndDebugDrop();
		case BotLogicDecision.debugTake:
			return this.EndDebugTake();
		case BotLogicDecision.debugGestus:
			return this.EndDebugGestus();
		case BotLogicDecision.debugMeleeChange:
			return this.EndDebugMeleeChange();
		case BotLogicDecision.debugGrenade:
			return this.EndDebugGrenade();
		case BotLogicDecision.debugLay:
			return this.EndDebugLay();
		case BotLogicDecision.debugMelee:
			return this.EndDebugMelee();
		case BotLogicDecision.debugShuttle:
			return this.EndDebugShuttle();
		case BotLogicDecision.debugTacticalShuttle:
			return this.EndDebugTaticalShuttle();
		case BotLogicDecision.debugRotateHead:
			return this.EndDebugRotateHead();
		case BotLogicDecision.debugRotate:
			return this.EndDebugRotateLay();
		case BotLogicDecision.debugRotateLay:
			return this.EndDebugRotate();
		case BotLogicDecision.debugRunToPoint:
			return this.EndDebugRunToPoint();
		case BotLogicDecision.debugShoot:
			return this.EndDebugShoot();
		case BotLogicDecision.debugStationary:
		case BotLogicDecision.debugStationaryInstantTake:
			return this.EndDebugStationary();
		case BotLogicDecision.debugWeaponChange:
			return this.EndDebugWeaponChange();
		case BotLogicDecision.debugRunToCloseCover:
			return this.EndDebugRunToCloseCover();
		case BotLogicDecision.debugZigZagRunNode:
			return this.EndDebugZigZagRunNode();
		case BotLogicDecision.debugMeds:
			return this.EndMedsNode();
		case BotLogicDecision.debugtacticalMove:
			return this.EndDebugTacticalMove();
		case BotLogicDecision.debugToggleLauncher:
			return this.method_0();
		default:
			return new AICoreActionEndStruct("any way", true);
		}
	}

	// Token: 0x06001511 RID: 5393 RVA: 0x00183E0C File Offset: 0x0018200C
	public AICoreActionEndStruct method_0()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001512 RID: 5394 RVA: 0x00183E14 File Offset: 0x00182014
	public AICoreActionEndStruct method_1()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001513 RID: 5395 RVA: 0x00183E1C File Offset: 0x0018201C
	public virtual AICoreActionEndStruct EndAttackMovingWithSuppress()
	{
		return this.EndAttackMoving();
	}

	// Token: 0x06001514 RID: 5396 RVA: 0x00183E24 File Offset: 0x00182024
	public virtual AICoreActionEndStruct EndGoToPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001515 RID: 5397 RVA: 0x00183E2C File Offset: 0x0018202C
	public virtual AICoreActionEndStruct EndStandBy()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001516 RID: 5398 RVA: 0x00183E34 File Offset: 0x00182034
	public virtual AICoreActionEndStruct EndGoToLootPointNode()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001517 RID: 5399 RVA: 0x00183E3C File Offset: 0x0018203C
	public virtual AICoreActionEndStruct EndGoToExfiltrationPointNode()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001518 RID: 5400 RVA: 0x00183E44 File Offset: 0x00182044
	public virtual AICoreActionEndStruct EndKhorovodChristmasEvent()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001519 RID: 5401 RVA: 0x00183E4C File Offset: 0x0018204C
	public virtual AICoreActionEndStruct EndSummon()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600151A RID: 5402 RVA: 0x00183E54 File Offset: 0x00182054
	public AICoreActionEndStruct method_2()
	{
		AICoreActionEndStruct aicoreActionEndStruct = this.EndSummon();
		if (aicoreActionEndStruct.Value)
		{
			this.BotOwner_0.GetPlayer.SetAnimatorLayerWeight(17, 0);
		}
		return aicoreActionEndStruct;
	}

	// Token: 0x0600151B RID: 5403 RVA: 0x00183E77 File Offset: 0x00182077
	public virtual AICoreActionEndStruct EndDoGiftChristmasEvent()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600151C RID: 5404 RVA: 0x00183E7F File Offset: 0x0018207F
	public virtual AICoreActionEndStruct EndTurnAway()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600151D RID: 5405 RVA: 0x00183E87 File Offset: 0x00182087
	public virtual AICoreActionEndStruct EndDogFight()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600151E RID: 5406 RVA: 0x00183E8F File Offset: 0x0018208F
	public virtual AICoreActionEndStruct EndRunToStationary()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600151F RID: 5407 RVA: 0x00183E97 File Offset: 0x00182097
	public virtual AICoreActionEndStruct EndPanicSitting()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001520 RID: 5408 RVA: 0x00183E9F File Offset: 0x0018209F
	public virtual AICoreActionEndStruct EndRunToEnemyZigZag()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001521 RID: 5409 RVA: 0x00183EA7 File Offset: 0x001820A7
	public virtual AICoreActionEndStruct EndRunToEnemy()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001522 RID: 5410 RVA: 0x00183EAF File Offset: 0x001820AF
	public virtual AICoreActionEndStruct EndSuppressFire()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001523 RID: 5411 RVA: 0x00183EB7 File Offset: 0x001820B7
	public virtual AICoreActionEndStruct EndGoToCoverPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001524 RID: 5412 RVA: 0x00183EBF File Offset: 0x001820BF
	public virtual AICoreActionEndStruct EndPlayerFollow()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001525 RID: 5413 RVA: 0x00183EC7 File Offset: 0x001820C7
	public virtual AICoreActionEndStruct EndRepairMalfunction()
	{
		if (this.BotOwner_0.WeaponManager.Malfunctions.HaveMalfunction())
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001526 RID: 5414 RVA: 0x00183EED File Offset: 0x001820ED
	public virtual AICoreActionEndStruct EndPlantMine()
	{
		if (this.BotOwner_0.MinesData.Planting)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001527 RID: 5415 RVA: 0x00183F0E File Offset: 0x0018210E
	public virtual AICoreActionEndStruct EndMoveStealthy()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001528 RID: 5416 RVA: 0x00183F16 File Offset: 0x00182116
	public virtual AICoreActionEndStruct EndAttackMovingFlank()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001529 RID: 5417 RVA: 0x00183F1E File Offset: 0x0018211E
	public virtual AICoreActionEndStruct EndCrawlNode()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600152A RID: 5418 RVA: 0x00183F26 File Offset: 0x00182126
	public virtual AICoreActionEndStruct EndLayNode()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600152B RID: 5419 RVA: 0x00183F2E File Offset: 0x0018212E
	public virtual AICoreActionEndStruct EndSearch()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600152C RID: 5420 RVA: 0x00183F36 File Offset: 0x00182136
	public virtual AICoreActionEndStruct EndShootFromCover()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600152D RID: 5421 RVA: 0x00183F3E File Offset: 0x0018213E
	public virtual AICoreActionEndStruct EndHeal()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600152E RID: 5422 RVA: 0x00183F46 File Offset: 0x00182146
	public virtual AICoreActionEndStruct EndSimplePatrol()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600152F RID: 5423 RVA: 0x00183F4E File Offset: 0x0018214E
	public virtual AICoreActionEndStruct EndShootFromPlace()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001530 RID: 5424 RVA: 0x00183F56 File Offset: 0x00182156
	public virtual AICoreActionEndStruct EndAttackMoving()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001531 RID: 5425 RVA: 0x00183F5E File Offset: 0x0018215E
	public virtual AICoreActionEndStruct EndRunToCover()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001532 RID: 5426 RVA: 0x00183F66 File Offset: 0x00182166
	public virtual AICoreActionEndStruct EndSuppressGrenade()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001533 RID: 5427 RVA: 0x00183F6E File Offset: 0x0018216E
	public virtual AICoreActionEndStruct EndRunAndThrowGrenadeFromPlace()
	{
		if (this.BotOwner_0.WeaponManager.Grenades.ThrowindNow)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001534 RID: 5428 RVA: 0x00183F94 File Offset: 0x00182194
	public virtual AICoreActionEndStruct EndThrowGrenadeFromPlace()
	{
		if (this.BotOwner_0.WeaponManager.Grenades.ThrowindNow)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001535 RID: 5429 RVA: 0x00183FBA File Offset: 0x001821BA
	public virtual AICoreActionEndStruct EndOneMeleeAttack()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001536 RID: 5430 RVA: 0x00183FC2 File Offset: 0x001821C2
	public virtual AICoreActionEndStruct EndHealAnotherTarget()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x00183FCA File Offset: 0x001821CA
	public virtual AICoreActionEndStruct EndAxeTarget()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001538 RID: 5432 RVA: 0x00183FD2 File Offset: 0x001821D2
	public virtual AICoreActionEndStruct EndStimulators()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001539 RID: 5433 RVA: 0x00183FDA File Offset: 0x001821DA
	public virtual AICoreActionEndStruct EndShootFromStationary()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600153A RID: 5434 RVA: 0x00183FE2 File Offset: 0x001821E2
	public virtual AICoreActionEndStruct EndSuppressStationary()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600153B RID: 5435 RVA: 0x00183FEA File Offset: 0x001821EA
	public virtual AICoreActionEndStruct EndGrenadeSuicide()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600153C RID: 5436 RVA: 0x00183FF2 File Offset: 0x001821F2
	public virtual AICoreActionEndStruct EndGoSomePointTactical()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600153D RID: 5437 RVA: 0x00183FFA File Offset: 0x001821FA
	public virtual AICoreActionEndStruct EndGoToCoverPointTactical()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600153E RID: 5438 RVA: 0x00184002 File Offset: 0x00182202
	public virtual AICoreActionEndStruct EndLeaveMap()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600153F RID: 5439 RVA: 0x0018400A File Offset: 0x0018220A
	public virtual AICoreActionEndStruct EndDeadBody()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001540 RID: 5440 RVA: 0x00184012 File Offset: 0x00182212
	public virtual AICoreActionEndStruct EndFriendlyTilt()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001541 RID: 5441 RVA: 0x0018401A File Offset: 0x0018221A
	public virtual AICoreActionEndStruct EndEatDrink()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001542 RID: 5442 RVA: 0x00184022 File Offset: 0x00182222
	public virtual AICoreActionEndStruct EndWatchSecondWeapon()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001543 RID: 5443 RVA: 0x0018402A File Offset: 0x0018222A
	public virtual AICoreActionEndStruct EndRunToCoverZigZag()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001544 RID: 5444 RVA: 0x00184032 File Offset: 0x00182232
	public virtual AICoreActionEndStruct EndRunAwayGrenade()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001545 RID: 5445 RVA: 0x0018403A File Offset: 0x0018223A
	public virtual AICoreActionEndStruct EndRunAwayBTR()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001546 RID: 5446 RVA: 0x00184042 File Offset: 0x00182242
	public virtual AICoreActionEndStruct EndDeactivateMine()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001547 RID: 5447 RVA: 0x0018404A File Offset: 0x0018224A
	public virtual AICoreActionEndStruct EndFollowerPatrolItem()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001548 RID: 5448 RVA: 0x00184052 File Offset: 0x00182252
	public virtual AICoreActionEndStruct EndAlternativePatrol()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001549 RID: 5449 RVA: 0x0018405A File Offset: 0x0018225A
	public virtual AICoreActionEndStruct EndTakeItem()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600154A RID: 5450 RVA: 0x00184062 File Offset: 0x00182262
	public virtual AICoreActionEndStruct EndDropItem()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600154B RID: 5451 RVA: 0x0018406A File Offset: 0x0018226A
	public virtual AICoreActionEndStruct EndGestus()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600154C RID: 5452 RVA: 0x00184072 File Offset: 0x00182272
	public virtual AICoreActionEndStruct EndPeaceful()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600154D RID: 5453 RVA: 0x0018407A File Offset: 0x0018227A
	public virtual AICoreActionEndStruct EndPeaceHardAim()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600154E RID: 5454 RVA: 0x00184082 File Offset: 0x00182282
	public virtual AICoreActionEndStruct EndPeaceLook()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600154F RID: 5455 RVA: 0x0018408A File Offset: 0x0018228A
	public virtual AICoreActionEndStruct EndGoToEnemyZigZag()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001550 RID: 5456 RVA: 0x00184092 File Offset: 0x00182292
	public virtual AICoreActionEndStruct EndGoToEnemy()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001551 RID: 5457 RVA: 0x0018409A File Offset: 0x0018229A
	public virtual AICoreActionEndStruct EndHoldPosition()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001552 RID: 5458 RVA: 0x001840A2 File Offset: 0x001822A2
	public virtual AICoreActionEndStruct EndFlashed()
	{
		if (this.BotOwner_0.FlashGrenade.IsFlashed)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001553 RID: 5459 RVA: 0x001840C3 File Offset: 0x001822C3
	public virtual AICoreActionEndStruct EndShootToSmoke()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001554 RID: 5460 RVA: 0x001840CB File Offset: 0x001822CB
	public virtual AICoreActionEndStruct EndDoorOpenRequest()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001555 RID: 5461 RVA: 0x001840D3 File Offset: 0x001822D3
	public virtual AICoreActionEndStruct EndWarnPlayer()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001556 RID: 5462 RVA: 0x001840DB File Offset: 0x001822DB
	public virtual AICoreActionEndStruct EndFollowMeRequest()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001557 RID: 5463 RVA: 0x001840E3 File Offset: 0x001822E3
	public virtual AICoreActionEndStruct EndDebugMove()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001558 RID: 5464 RVA: 0x001840EB File Offset: 0x001822EB
	public virtual AICoreActionEndStruct EndDebugRun()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001559 RID: 5465 RVA: 0x001840F3 File Offset: 0x001822F3
	public virtual AICoreActionEndStruct EndDebugDrop()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600155A RID: 5466 RVA: 0x001840FB File Offset: 0x001822FB
	public virtual AICoreActionEndStruct EndDebugTake()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600155B RID: 5467 RVA: 0x00184103 File Offset: 0x00182303
	public virtual AICoreActionEndStruct EndDebugGestus()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600155C RID: 5468 RVA: 0x0018410B File Offset: 0x0018230B
	public virtual AICoreActionEndStruct EndDebugLay()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600155D RID: 5469 RVA: 0x00184113 File Offset: 0x00182313
	public virtual AICoreActionEndStruct EndDebugGrenade()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600155E RID: 5470 RVA: 0x0018411B File Offset: 0x0018231B
	public virtual AICoreActionEndStruct EndDebugMelee()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600155F RID: 5471 RVA: 0x00184123 File Offset: 0x00182323
	public virtual AICoreActionEndStruct EndDebugTaticalShuttle()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001560 RID: 5472 RVA: 0x0018412B File Offset: 0x0018232B
	public virtual AICoreActionEndStruct EndDebugShuttle()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001561 RID: 5473 RVA: 0x00184133 File Offset: 0x00182333
	public virtual AICoreActionEndStruct EndDebugMeleeChange()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001562 RID: 5474 RVA: 0x0018413B File Offset: 0x0018233B
	public virtual AICoreActionEndStruct EndDebugRotateHead()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001563 RID: 5475 RVA: 0x00184143 File Offset: 0x00182343
	public virtual AICoreActionEndStruct EndDebugRotate()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001564 RID: 5476 RVA: 0x0018414B File Offset: 0x0018234B
	public virtual AICoreActionEndStruct EndDebugRotateLay()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001565 RID: 5477 RVA: 0x00184153 File Offset: 0x00182353
	public virtual AICoreActionEndStruct EndDebugRunToPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001566 RID: 5478 RVA: 0x0018415B File Offset: 0x0018235B
	public virtual AICoreActionEndStruct EndDebugRunToCloseCover()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001567 RID: 5479 RVA: 0x00184163 File Offset: 0x00182363
	public virtual AICoreActionEndStruct EndDebugZigZagRunNode()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001568 RID: 5480 RVA: 0x0018416B File Offset: 0x0018236B
	public virtual AICoreActionEndStruct EndMedsNode()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001569 RID: 5481 RVA: 0x00184173 File Offset: 0x00182373
	public virtual AICoreActionEndStruct EndDebugShoot()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600156A RID: 5482 RVA: 0x0018417B File Offset: 0x0018237B
	public virtual AICoreActionEndStruct EndDebugStationary()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600156B RID: 5483 RVA: 0x00184183 File Offset: 0x00182383
	public virtual AICoreActionEndStruct EndDebugWeaponChange()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600156C RID: 5484 RVA: 0x0018418B File Offset: 0x0018238B
	public virtual AICoreActionEndStruct EndDebugTacticalMove()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600156D RID: 5485 RVA: 0x00184193 File Offset: 0x00182393
	public virtual AICoreActionEndStruct EndRunAwayArtillery()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x04001026 RID: 4134
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x04001027 RID: 4135
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04001028 RID: 4136
	[NonSerialized]
	public AICoreActionEndStruct AICoreActionEndStruct = new AICoreActionEndStruct("Base logic", true);

	// Token: 0x04001029 RID: 4137
	[NonSerialized]
	public AICoreActionEndStruct AICoreActionEndStruct_1;

	// Token: 0x0400102A RID: 4138
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;
}
