using System;
using EFT;

// Token: 0x02000308 RID: 776
public class GClass84 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060017B6 RID: 6070 RVA: 0x00185C5A File Offset: 0x00183E5A
	public GClass84(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060017B7 RID: 6071 RVA: 0x002CBB5C File Offset: 0x002C9D5C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		switch (this.BotOwner_0.BotRequestController.CurRequest.BotRequestType)
		{
		case BotRequestType.suppressionFire:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressFire, "suppressFir", null);
		case BotRequestType.followMe:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.followMeRequest, "flwMRF", null);
		case BotRequestType.attackClose:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "attackClose", null);
		case BotRequestType.hold:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "holdPositio", null);
		case BotRequestType.throwGrenade:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.throwGrenadeFromPlace, "throwGrenadeRequest", null);
		case BotRequestType.throwGrenadeFromPlace:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runAndThrowGrenadeFromPlace, "runAndThrowGrenadeFromPlace", null);
		case BotRequestType.hide:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hide", null);
		case BotRequestType.getInCover:
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "holdPositio", null);
			}
			if (!this.BotOwner_0.CanSprintPlayer)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "go", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run", null);
		case BotRequestType.wait:
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "holdPositio", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "Error", null);
	}

	// Token: 0x060017B8 RID: 6072 RVA: 0x002CBC7C File Offset: 0x002C9E7C
	public override string Name()
	{
		if (this.BotOwner_0.BotRequestController.CurRequest != null)
		{
			return "FiReq:" + this.BotOwner_0.BotRequestController.CurRequest.BotRequestType.ToString();
		}
		return "FightReqNull";
	}

	// Token: 0x060017B9 RID: 6073 RVA: 0x00185C64 File Offset: 0x00183E64
	public override bool ShallUseNow()
	{
		return this.method_13();
	}

	// Token: 0x060017BA RID: 6074 RVA: 0x002CBCCC File Offset: 0x002C9ECC
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		CustomNavigationPoint result;
		if (this.BotOwner_0.BotRequestController.CurRequest != null && this.BotOwner_0.BotRequestController.CurRequest.FindPoint(data, p, checkCurrent, out result))
		{
			return result;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x060017BB RID: 6075 RVA: 0x00185C6C File Offset: 0x00183E6C
	public override AICoreActionEndStruct EndSuppressFire()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.suppressionFire)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017BC RID: 6076 RVA: 0x002CBD14 File Offset: 0x002C9F14
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.wait)
		{
			return new AICoreActionEndStruct("wait", true);
		}
		BotRequest curRequest2 = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest2 != null && curRequest2.BotRequestType == BotRequestType.followMe)
		{
			return new AICoreActionEndStruct("followMe", true);
		}
		return base.EndGoToCoverPoint();
	}

	// Token: 0x060017BD RID: 6077 RVA: 0x00185C9C File Offset: 0x00183E9C
	public override AICoreActionEndStruct EndRunToStationary()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.wait)
		{
			return new AICoreActionEndStruct("wait", true);
		}
		return base.EndRunToStationary();
	}

	// Token: 0x060017BE RID: 6078 RVA: 0x00185CD2 File Offset: 0x00183ED2
	public override AICoreActionEndStruct EndDogFight()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017BF RID: 6079 RVA: 0x00185CDA File Offset: 0x00183EDA
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.wait)
		{
			return new AICoreActionEndStruct("wait", true);
		}
		return base.EndRunToEnemy();
	}

	// Token: 0x060017C0 RID: 6080 RVA: 0x00185D10 File Offset: 0x00183F10
	public override AICoreActionEndStruct EndSimplePatrol()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017C1 RID: 6081 RVA: 0x00185D18 File Offset: 0x00183F18
	public override AICoreActionEndStruct EndAlternativePatrol()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017C2 RID: 6082 RVA: 0x00185D20 File Offset: 0x00183F20
	public override AICoreActionEndStruct EndAttackMoving()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017C3 RID: 6083 RVA: 0x00185D28 File Offset: 0x00183F28
	public override AICoreActionEndStruct EndSuppressGrenade()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.throwGrenade)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017C4 RID: 6084 RVA: 0x002CBD84 File Offset: 0x002C9F84
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.BotRequestController.CurRequest == null)
		{
			return this.AICoreActionEndStruct;
		}
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.followMe)
		{
			return new AICoreActionEndStruct("followMe2", true);
		}
		return this.BotOwner_0.BotRequestController.CurRequest.EndHoldPosition();
	}

	// Token: 0x060017C5 RID: 6085 RVA: 0x00185D58 File Offset: 0x00183F58
	public override AICoreActionEndStruct EndGoToPoint()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.wait)
		{
			return new AICoreActionEndStruct("wait", true);
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017C6 RID: 6086 RVA: 0x002CBDEC File Offset: 0x002C9FEC
	public override AICoreActionEndStruct EndRunToCover()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.wait)
		{
			return new AICoreActionEndStruct("wait", true);
		}
		BotRequest curRequest2 = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest2 != null && curRequest2.BotRequestType == BotRequestType.followMe)
		{
			return new AICoreActionEndStruct("followMe3", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x060017C7 RID: 6087 RVA: 0x002CBE5C File Offset: 0x002CA05C
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.wait)
		{
			return new AICoreActionEndStruct("wait", true);
		}
		BotRequest curRequest2 = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest2 != null && curRequest2.BotRequestType == BotRequestType.attackClose)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017C8 RID: 6088 RVA: 0x00185D8E File Offset: 0x00183F8E
	public override AICoreActionEndStruct EndRunAndThrowGrenadeFromPlace()
	{
		if (this.BotOwner_0.BotRequestController.HaveActivatedRequests() && this.BotOwner_0.BotRequestController.CurRequest is GClass599)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017C9 RID: 6089 RVA: 0x00185DC6 File Offset: 0x00183FC6
	public override AICoreActionEndStruct EndThrowGrenadeFromPlace()
	{
		if (this.BotOwner_0.BotRequestController.HaveActivatedRequests() && this.BotOwner_0.BotRequestController.CurRequest is GClass599)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017CA RID: 6090 RVA: 0x00185DFE File Offset: 0x00183FFE
	public override AICoreActionEndStruct EndDoorOpenRequest()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.doorOpen)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017CB RID: 6091 RVA: 0x00185E2E File Offset: 0x0018402E
	public override AICoreActionEndStruct EndWarnPlayer()
	{
		if (this.BotOwner_0.WarnData.WarnPlayerRequest != null)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017CC RID: 6092 RVA: 0x00185E4F File Offset: 0x0018404F
	public override AICoreActionEndStruct EndFollowMeRequest()
	{
		BotRequest curRequest = this.BotOwner_0.BotRequestController.CurRequest;
		if (curRequest != null && curRequest.BotRequestType == BotRequestType.followMe)
		{
			return this.AICoreActionEndStruct_1;
		}
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060017CD RID: 6093 RVA: 0x002CBEC8 File Offset: 0x002CA0C8
	public bool method_13()
	{
		if (this.BotOwner_0.BotRequestController.CurRequest == null)
		{
			return false;
		}
		if (this.BotOwner_0.BotRequestController.CurRequest.RequestMode == EBotRequestMode.Peace)
		{
			return false;
		}
		if (this.BotOwner_0.BotRequestController.CurRequest.CanProceed())
		{
			return true;
		}
		if (this.BotOwner_0.BotRequestController.CurRequest.EndIfCantExecute)
		{
			this.BotOwner_0.BotRequestController.CurRequest.Dispose();
		}
		return false;
	}
}
