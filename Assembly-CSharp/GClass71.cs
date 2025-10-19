using System;
using EFT;

// Token: 0x020002F8 RID: 760
public class GClass71 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060016C6 RID: 5830 RVA: 0x001850D1 File Offset: 0x001832D1
	public GClass71(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060016C7 RID: 5831 RVA: 0x002C5CC8 File Offset: 0x002C3EC8
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		switch (this.Desition)
		{
		case DebugBotDesition.go:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugMove, "dGo", null);
		case DebugBotDesition.run:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugRun, "dRun", null);
		case DebugBotDesition.shoot:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugShoot, "dSPlace", null);
		case DebugBotDesition.grenade:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugGrenade, "dGrenade", null);
		case DebugBotDesition.gestus:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugGestus, "dGestus", null);
		case DebugBotDesition.lay:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugLay, "dLay", null);
		case DebugBotDesition.shootFromPlace:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "dShoot", null);
		case DebugBotDesition.flashed:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.flashed, "dFlashed", null);
		case DebugBotDesition.weaponChange:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugWeaponChange, "dChange", null);
		case DebugBotDesition.rotate:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugRotate, "dRotate", null);
		case DebugBotDesition.rotateLay:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugRotateLay, "dLayRotate", null);
		case DebugBotDesition.rotateHead:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugRotateHead, "dHead", null);
		case DebugBotDesition.shuttleMove:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugShuttle, "Shuttle", null);
		case DebugBotDesition.runToTarget:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugRunToPoint, "ToPoint", null);
		case DebugBotDesition.runToCloseCover:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugRunToCloseCover, "ToCloseCover", null);
		case DebugBotDesition.useStationary:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugStationary, "Stationary", null);
		case DebugBotDesition.botTakeItem:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugTake, "Take", null);
		case DebugBotDesition.botDropItem:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugDrop, "Drop", null);
		case DebugBotDesition.botGetMelee:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugMeleeChange, "MeleeChange", null);
		case DebugBotDesition.oneMeleeAtack:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugMelee, "Melee", null);
		case DebugBotDesition.debugZigZagRunNode:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugZigZagRunNode, "debugZigZagRunNode", null);
		case DebugBotDesition.useStationaryInsta:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugStationaryInstantTake, "Stationary Insta", null);
		case DebugBotDesition.debugMeds:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugMeds, "debugMeds", null);
		case DebugBotDesition.debugTacticalMove:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugtacticalMove, "debugTMove", null);
		case DebugBotDesition.shuttleTacticalMove:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugTacticalShuttle, "ShuttleT", null);
		case DebugBotDesition.toggleLauncher:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.debugToggleLauncher, "debugToggleLauncher", null);
		default:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "error", null);
		}
	}

	// Token: 0x060016C8 RID: 5832 RVA: 0x001850DB File Offset: 0x001832DB
	public override string Name()
	{
		return "Debug";
	}

	// Token: 0x060016C9 RID: 5833 RVA: 0x001850E2 File Offset: 0x001832E2
	public override bool ShallUseNow()
	{
		return true;
	}

	// Token: 0x060016CA RID: 5834 RVA: 0x001850E5 File Offset: 0x001832E5
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x060016CB RID: 5835 RVA: 0x001850F0 File Offset: 0x001832F0
	public override AICoreActionEndStruct EndDebugMove()
	{
		if (this.Desition == DebugBotDesition.go)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016CC RID: 5836 RVA: 0x00185108 File Offset: 0x00183308
	public override AICoreActionEndStruct EndDebugRun()
	{
		if (this.Desition == DebugBotDesition.run)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016CD RID: 5837 RVA: 0x00185120 File Offset: 0x00183320
	public override AICoreActionEndStruct EndDebugDrop()
	{
		if (this.Desition == DebugBotDesition.botDropItem)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016CE RID: 5838 RVA: 0x00185139 File Offset: 0x00183339
	public override AICoreActionEndStruct EndDebugTake()
	{
		if (this.Desition == DebugBotDesition.botTakeItem)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016CF RID: 5839 RVA: 0x00185152 File Offset: 0x00183352
	public override AICoreActionEndStruct EndDebugGestus()
	{
		if (this.Desition == DebugBotDesition.gestus)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016D0 RID: 5840 RVA: 0x0018516A File Offset: 0x0018336A
	public override AICoreActionEndStruct EndDebugLay()
	{
		if (this.Desition == DebugBotDesition.lay)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016D1 RID: 5841 RVA: 0x00185182 File Offset: 0x00183382
	public override AICoreActionEndStruct EndDebugGrenade()
	{
		if (this.Desition == DebugBotDesition.grenade)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016D2 RID: 5842 RVA: 0x0018519A File Offset: 0x0018339A
	public override AICoreActionEndStruct EndDebugMelee()
	{
		if (this.Desition == DebugBotDesition.oneMeleeAtack)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016D3 RID: 5843 RVA: 0x001851B3 File Offset: 0x001833B3
	public override AICoreActionEndStruct EndDebugShuttle()
	{
		if (this.Desition == DebugBotDesition.shuttleMove)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016D4 RID: 5844 RVA: 0x001851CC File Offset: 0x001833CC
	public override AICoreActionEndStruct EndDebugTaticalShuttle()
	{
		if (this.Desition == DebugBotDesition.debugTacticalMove)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016D5 RID: 5845 RVA: 0x001851E5 File Offset: 0x001833E5
	public override AICoreActionEndStruct EndDebugMeleeChange()
	{
		if (this.Desition == DebugBotDesition.botGetMelee)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016D6 RID: 5846 RVA: 0x001851FE File Offset: 0x001833FE
	public override AICoreActionEndStruct EndDebugRotateHead()
	{
		if (this.Desition == DebugBotDesition.rotateHead)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016D7 RID: 5847 RVA: 0x00185217 File Offset: 0x00183417
	public override AICoreActionEndStruct EndDebugRotate()
	{
		if (this.Desition == DebugBotDesition.rotate)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016D8 RID: 5848 RVA: 0x00185230 File Offset: 0x00183430
	public override AICoreActionEndStruct EndDebugRotateLay()
	{
		if (this.Desition == DebugBotDesition.rotateLay)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016D9 RID: 5849 RVA: 0x00185249 File Offset: 0x00183449
	public override AICoreActionEndStruct EndDebugRunToPoint()
	{
		if (this.Desition == DebugBotDesition.runToTarget)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016DA RID: 5850 RVA: 0x00185262 File Offset: 0x00183462
	public override AICoreActionEndStruct EndDebugRunToCloseCover()
	{
		if (this.Desition == DebugBotDesition.runToCloseCover)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016DB RID: 5851 RVA: 0x0018527B File Offset: 0x0018347B
	public override AICoreActionEndStruct EndDebugZigZagRunNode()
	{
		if (this.Desition == DebugBotDesition.debugZigZagRunNode)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016DC RID: 5852 RVA: 0x00185294 File Offset: 0x00183494
	public override AICoreActionEndStruct EndMedsNode()
	{
		if (this.Desition == DebugBotDesition.debugMeds)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016DD RID: 5853 RVA: 0x001852AD File Offset: 0x001834AD
	public override AICoreActionEndStruct EndDebugShoot()
	{
		if (this.Desition == DebugBotDesition.shoot)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016DE RID: 5854 RVA: 0x001852C5 File Offset: 0x001834C5
	public override AICoreActionEndStruct EndDebugStationary()
	{
		if (this.Desition != DebugBotDesition.useStationary)
		{
			if (this.Desition != DebugBotDesition.useStationaryInsta)
			{
				return this.AICoreActionEndStruct;
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060016DF RID: 5855 RVA: 0x001852EA File Offset: 0x001834EA
	public override AICoreActionEndStruct EndDebugWeaponChange()
	{
		if (this.Desition == DebugBotDesition.weaponChange)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060016E0 RID: 5856 RVA: 0x00185303 File Offset: 0x00183503
	public override AICoreActionEndStruct EndDebugTacticalMove()
	{
		if (this.Desition == DebugBotDesition.debugTacticalMove)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x04001099 RID: 4249
	public DebugBotDesition Desition;
}
